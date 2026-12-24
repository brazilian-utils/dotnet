/// CST e cClassTrib do IBS e da CBS (Portal Nacional da NF-e).
module BrazilianUtils.DataGenerator.ClassTrib

open System
open System.Globalization
open System.IO
open System.Net
open System.Security.Cryptography.X509Certificates
open System.Text.RegularExpressions
open Common

let private portal = "https://www.nfe.fazenda.gov.br/portal/"

/// "Documentos" > "Diversos", com todas as versões da tabela.
let private listagem = portal + "listaConteudo.aspx?tipoConteudo=/NJarYc9nus="

/// Sem este cookie o portal responde com um redirecionamento.
let private cabecalhos = [ "Cookie", "AspxAutoDetectCookieSupport=1" ]

/// O certificado do portal é emitido sob a raiz "ISRG Root YR", que os sistemas
/// ainda não trazem, e o portal não envia a cópia assinada pela "ISRG Root X1",
/// que eles já aceitam. A cópia só completa a cadeia: a raiz continua tendo que
/// ser uma das confiáveis do sistema.
/// https://letsencrypt.org/certificates/
let private certificados =
    lazy ([ new X509Certificate2(Path.Combine(AppContext.BaseDirectory, "Sources", "isrg-root-yr-by-x1.pem")) ])

let private baixarDoPortal (url: string) : byte[] = baixarComCertificados certificados.Value cabecalhos url

/// Endereço e título da versão mais recente da tabela.
let lerVersaoMaisRecente (html: string) : string * string =
    let padraoDoTitulo =
        @"Tabela de (?:Código de )?Classificação Tributária do IBS.*Publicada em ([0-9]{2})/([0-9]{2})/([0-9]{4})"
    let versoes =
        [ for m in
              Regex.Matches(
                  html,
                  @"<a[^>]*href=""(exibirArquivo\.aspx\?conteudo=[^""]*)""[^>]*>(.*?)</a>",
                  RegexOptions.Singleline
              ) do
              let titulo = normalizarEspacos (WebUtility.HtmlDecode(Regex.Replace(m.Groups.[2].Value, "<[^>]+>", " ")))
              let data = Regex.Match(titulo, padraoDoTitulo)
              if data.Success then
                  let endereco = portal + (WebUtility.HtmlDecode m.Groups.[1].Value).Replace(" ", "+")
                  data.Groups.[3].Value + data.Groups.[2].Value + data.Groups.[1].Value, (endereco, titulo) ]
    if versoes.IsEmpty then failwith "O portal da NF-e não lista mais a tabela do IBS e da CBS"
    versoes |> List.maxBy fst |> snd

/// Linhas de uma planilha, cada uma indexada pelo texto do cabeçalho.
let private indexar (linhas: string list list) : Map<string, string> list =
    match linhas |> List.map (List.map normalizarEspacos) with
    | [] -> []
    | cabecalho :: linhas ->
        linhas
        |> List.map (fun celulas ->
            List.zip (List.truncate celulas.Length cabecalho) (List.truncate cabecalho.Length celulas)
            |> List.filter (fun (coluna, valor) -> coluna <> "" && valor <> "")
            |> Map.ofList)

/// Data de uma célula do Excel: dias desde 30/12/1899.
let private lerDataDoExcel (texto: string) : DateOnly =
    match Double.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture) with
    | true, dias -> DateOnly(1899, 12, 30).AddDays(int dias)
    | false, _ -> failwithf "Data inesperada na tabela do IBS e da CBS: %s" texto

/// Uma classificação excluída continua na tabela, com o fim da vigência.
let private estaEmVigor (hoje: DateOnly) (linha: Map<string, string>) : bool =
    let comparar coluna valida =
        linha |> Map.tryFind coluna |> Option.forall (fun texto -> valida (lerDataDoExcel texto))
    comparar "dIniVig" (fun inicio -> inicio <= hoje) && comparar "dFimVig" (fun fim -> hoje <= fim)

/// Lê o CST e o cClassTrib de todas as planilhas do arquivo.
let ler (hoje: DateOnly) (xlsx: byte[]) =
    let linhas = Xlsx.ler xlsx |> List.collect (snd >> indexar)
    let obter coluna (linha: Map<string, string>) =
        match Map.tryFind coluna linha with
        | Some valor -> valor
        | None -> failwithf "Uma linha da tabela do IBS e da CBS está sem a coluna %s" coluna

    // A planilha do cClassTrib repete o CST com uma descrição mais específica.
    let csts =
        linhas
        |> List.filter (fun linha ->
            linha.ContainsKey "CST-IBS/CBS"
            && linha.ContainsKey "Descrição CST-IBS/CBS"
            && not (linha.ContainsKey "cClassTrib"))
        |> List.map (fun linha ->
            let codigo = obter "CST-IBS/CBS" linha
            if not (Regex.IsMatch(codigo, @"\A[0-9]{3}\z")) then failwithf "CST inesperado: %s" codigo
            criarItem [ "code", codigo; "description", obter "Descrição CST-IBS/CBS" linha ])
    let codigosDeCst = csts |> List.map obterCodigo |> Set.ofList

    let classificacoes =
        linhas
        |> List.filter (fun linha -> linha.ContainsKey "cClassTrib" && estaEmVigor hoje linha)
        |> List.map (fun linha ->
            let codigo = obter "cClassTrib" linha
            let cst = obter "CST-IBS/CBS" linha
            if not (Regex.IsMatch(codigo, @"\A[0-9]{6}\z") && codigo.StartsWith cst && codigosDeCst.Contains cst) then
                failwithf "cClassTrib inesperado: %s, do CST %s" codigo cst
            criarItem
                [ "code", codigo
                  "name", obter "Nome cClassTrib" linha
                  "description", obter "Descrição cClassTrib" linha ])
    csts, classificacoes

let montar (hoje: DateOnly) (endereco: string, titulo: string) (xlsx: byte[]) : Tabela list =
    let csts, classificacoes = ler hoje xlsx
    let tabela arquivo minimo itens =
        { Arquivo = arquivo
          Fontes = [ endereco ]
          Nota = titulo
          Minimo = minimo
          Extras = []
          Itens = manterUltimo itens }
    [ tabela "cst-ibs-cbs.json" 15 csts; tabela "class-trib.json" 150 classificacoes ]

let gerar () : Tabela list =
    let versao = baixarDoPortal listagem |> lerUtf8 |> lerVersaoMaisRecente
    baixarDoPortal (fst versao) |> montar (DateOnly.FromDateTime DateTime.UtcNow) versao
