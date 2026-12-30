/// Tabela CEST, do Convênio ICMS 142/18 (CONFAZ).
module BrazilianUtils.DataGenerator.Cest

open System
open System.Net
open System.Text.Json.Nodes
open System.Text.RegularExpressions
open Common

let private url = "https://www.confaz.fazenda.gov.br/legislacao/convenios/2018/CV142_18"

let private umaLinha = RegexOptions.Singleline

let private lerTextoHtml (html: string) : string =
    let semComentarios = Regex.Replace(html, "<!--.*?-->", "", umaLinha)
    normalizarEspacos (WebUtility.HtmlDecode(Regex.Replace(semComentarios, "<[^>]+>", "")))

/// Separa o texto consolidado nos anexos, pelo número romano de cada um.
let private separarAnexos (html: string) : (string * string) list =
    let titulos =
        Regex.Matches(html, @"<p class=""A6-1Subtitulo""[^>]*>\s*ANEXO ([IVX]+)\s*</p>") |> List.ofSeq
    let fins = (titulos |> List.map (fun t -> t.Index) |> List.skip (min 1 titulos.Length)) @ [ html.Length ]
    List.zip titulos (List.truncate titulos.Length fins)
    |> List.map (fun (titulo, fim) -> titulo.Groups.[1].Value, html.Substring(titulo.Index, fim - titulo.Index))

/// Linhas em vigor de um anexo que têm o código na coluna dada. O CONFAZ mantém
/// as redações anteriores junto da atual, marcadas pela classe "verde" ou por
/// uma linha de nota ("Redação anterior...") logo acima.
let private lerLinhasEmVigor (colunaDoCodigo: int) (padraoDoCodigo: string) (html: string) : string list list =
    let folder (linhas, proximaSuperada) (linha: Match) =
        let conteudo = linha.Groups.[1].Value
        let celulas =
            Regex.Matches(conteudo, "<td[^>]*>(.*?)</td>", umaLinha)
            |> Seq.map (fun celula -> lerTextoHtml celula.Groups.[1].Value)
            |> List.ofSeq
        let temCodigo =
            celulas |> List.tryItem colunaDoCodigo |> Option.exists (fun c -> Regex.IsMatch(c, padraoDoCodigo))
        if temCodigo then
            let superada = proximaSuperada || Regex.IsMatch(conteudo, @"class=""[^""]*verde[^""]*""")
            (if superada then linhas else celulas :: linhas), false
        else
            let ehNota = Regex.IsMatch(conteudo, @"class=""[^""]*Remiss[^""]*""")
            let superada =
                celulas |> List.tryHead |> Option.exists (fun c -> Regex.IsMatch(c, @"\ARedação (?:anterior|original)"))
            linhas, ehNota && superada
    Regex.Matches(html, "<tr[^>]*>(.*?)</tr>", umaLinha) |> Seq.fold folder ([], false) |> fst |> List.rev

/// Falha quando um anexo já traz uma redação que ainda não vale: é preciso ver
/// qual está em vigor antes de gerar a tabela.
let private conferirVigencias (hoje: DateOnly) (html: string) : unit =
    let padrao = @"efeitos(?: a partir)?(?: de)? (1[º°o]|[0-9]{2})\.([0-9]{2})\.([0-9]{2})\b"
    for m in Regex.Matches(lerTextoHtml html, padrao) do
        let dia = int (m.Groups.[1].Value.TrimEnd('º', '°', 'o'))
        let inicio = DateOnly(2000 + int m.Groups.[3].Value, int m.Groups.[2].Value, 1).AddDays(dia - 1)
        if inicio > hoje then failwithf "O CEST tem uma redação que só vale a partir de %O" inicio

let private numerosDosAnexos =
    [ "II"; "III"; "IV"; "V"; "VI"; "VII"; "VIII"; "IX"; "X"; "XI"; "XII"; "XIII"; "XIV"; "XV"; "XVI"; "XVII"
      "XVIII"; "XIX"; "XX"; "XXI"; "XXII"; "XXIII"; "XXIV"; "XXV"; "XXVI" ]

/// Lê os segmentos do Anexo I e as mercadorias em vigor dos Anexos II a XXVI.
let ler (hoje: DateOnly) (html: string) : JsonObject list =
    let anexos = separarAnexos html |> Map.ofList
    let obterAnexo numero =
        match Map.tryFind numero anexos with
        | Some anexo ->
            conferirVigencias hoje anexo
            anexo
        | None -> failwithf "O texto do convênio não tem o Anexo %s" numero

    // ITEM | NOME DO SEGMENTO | CÓDIGO DO SEGMENTO
    let segmentos =
        obterAnexo "I"
        |> lerLinhasEmVigor 2 @"\A[0-9]{2}\z"
        |> List.filter (fun celulas -> celulas.Length = 3)
        |> List.map (fun celulas -> celulas.[2], celulas.[1])
    if (segmentos |> List.distinctBy fst).Length <> segmentos.Length then
        failwith "O Anexo I repete um segmento em vigor"
    let segmentos = Map.ofList segmentos

    // ITEM | CEST | NCM/SH | DESCRIÇÃO
    [ for numero in numerosDosAnexos do
          let linhas =
              obterAnexo numero
              |> lerLinhasEmVigor 1 @"\A[0-9]{2}\.[0-9]{3}\.[0-9]{2}\z"
              |> List.filter (fun celulas ->
                  celulas.Length >= 4 && not (celulas.[3].StartsWith("REVOGADO", StringComparison.OrdinalIgnoreCase)))
          if (linhas |> List.distinctBy (fun celulas -> celulas.[1].Substring(0, 2))).Length > 1 then
              failwithf "O Anexo %s mistura segmentos" numero
          for celulas in linhas do
              let codigo = celulas.[1].Replace(".", "")
              let descricao = celulas.[3].TrimEnd('.', ';', ' ')
              match Map.tryFind (codigo.Substring(0, 2)) segmentos with
              | Some segmento when descricao <> "" ->
                  criarItem [ "code", codigo; "description", descricao; "segment", segmento ]
              | _ -> failwithf "O CEST %s está sem descrição ou sem segmento" celulas.[1] ]

let montar (hoje: DateOnly) (html: string) : Tabela =
    { Arquivo = "cest.json"
      Fontes = [ url ]
      Nota =
        "Anexos II a XXVI do Convênio ICMS 142/18, consolidated text in force. The segment is the name Anexo I gives the first two digits."
      Minimo = 1000
      Extras = []
      Itens = ler hoje html }

let gerar () : Tabela = baixar url |> lerUtf8 |> montar (DateOnly.FromDateTime DateTime.UtcNow)
