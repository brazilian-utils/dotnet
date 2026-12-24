/// Funções comuns aos geradores das tabelas de `BrazilianUtils/Data`.
module BrazilianUtils.DataGenerator.Common

open System
open System.IO
open System.IO.Compression
open System.Net.Http
open System.Security.Cryptography.X509Certificates
open System.Text
open System.Text.Encodings.Web
open System.Text.Json
open System.Text.Json.Nodes
open System.Text.RegularExpressions
open System.Threading

/// Uma tabela pronta para gravar em `BrazilianUtils/Data`.
type Tabela =
    { Arquivo: string
      Fontes: string list
      Nota: string
      /// Menor número de itens de uma tabela completa. Abaixo disso, o formato
      /// da fonte provavelmente mudou.
      Minimo: int
      /// Propriedades do arquivo além das comuns a toda tabela.
      Extras: (string * JsonNode) list
      Itens: JsonObject list }

let private tentativas = 3

/// Baixa um arquivo, com novas tentativas em falha de rede ou erro 429/5xx. Os
/// certificados completam a cadeia de um servidor que não a envia inteira; eles
/// não passam a ser confiáveis por si.
let baixarComCertificados (certificados: X509Certificate2 list) (cabecalhos: (string * string) list) (url: string) : byte[] =
    use conexao = new SocketsHttpHandler()
    if not certificados.IsEmpty then
        let politica = X509ChainPolicy(RevocationMode = X509RevocationMode.NoCheck)
        politica.ExtraStore.AddRange(Array.ofList certificados)
        conexao.SslOptions.CertificateChainPolicy <- politica
    use cliente = new HttpClient(conexao, Timeout = TimeSpan.FromMinutes 2.0)
    for nome, valor in cabecalhos do
        cliente.DefaultRequestHeaders.TryAddWithoutValidation(nome, valor) |> ignore

    let rec tentar tentativa =
        let resultado =
            try
                use resposta = cliente.GetAsync(url).GetAwaiter().GetResult()
                let status = int resposta.StatusCode
                if resposta.IsSuccessStatusCode then
                    Ok (resposta.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult())
                else
                    Error (sprintf "%s respondeu com o status %d" url status, status = 429 || status >= 500)
            with
            | :? HttpRequestException as ex -> Error (sprintf "%s: %s" url ex.Message, true)
            | :? OperationCanceledException -> Error (sprintf "%s: tempo esgotado" url, true)
        match resultado with
        | Ok conteudo -> conteudo
        | Error (_, true) when tentativa < tentativas ->
            Thread.Sleep(1000 * tentativa)
            tentar (tentativa + 1)
        | Error (mensagem, _) -> failwith mensagem

    tentar 1

let baixar (url: string) : byte[] = baixarComCertificados [] [] url

/// Decodifica um texto em UTF-8, sem a marca de ordem de bytes.
let lerUtf8 (conteudo: byte[]) : string = (Encoding.UTF8.GetString conteudo).TrimStart('\uFEFF')

/// Decodifica um texto em ISO-8859-1.
let lerLatin1 (conteudo: byte[]) : string = Encoding.Latin1.GetString conteudo

let existeNoZip (nome: string) (zip: byte[]) : bool =
    use arquivo = new ZipArchive(new MemoryStream(zip), ZipArchiveMode.Read)
    not (isNull (arquivo.GetEntry nome))

/// Conteúdo de um arquivo de dentro de um zip.
let lerArquivoDoZip (nome: string) (zip: byte[]) : byte[] =
    use arquivo = new ZipArchive(new MemoryStream(zip), ZipArchiveMode.Read)
    match arquivo.GetEntry nome with
    | null -> failwithf "O zip não tem o arquivo %s" nome
    | entrada ->
        use origem = entrada.Open()
        use destino = new MemoryStream()
        origem.CopyTo destino
        destino.ToArray()

let normalizarEspacos (texto: string) : string = Regex.Replace(texto, @"\s+", " ").Trim()

/// Lê um CSV (RFC 4180): um campo entre aspas pode ter o separador, quebras de
/// linha e aspas dobradas. Linhas vazias são ignoradas.
let lerCsv (separador: char) (texto: string) : string list list =
    let linhas = ResizeArray<string list>()
    let campos = ResizeArray<string>()
    let campo = StringBuilder()
    let mutable entreAspas = false
    let mutable i = 0

    let fecharCampo () =
        campos.Add(campo.ToString())
        campo.Clear() |> ignore

    let fecharLinha () =
        fecharCampo ()
        if campos.Count > 1 || campos.[0].Trim() <> "" then linhas.Add(List.ofSeq campos)
        campos.Clear()

    while i < texto.Length do
        let c = texto.[i]
        if entreAspas then
            if c = '"' && i + 1 < texto.Length && texto.[i + 1] = '"' then
                campo.Append('"') |> ignore
                i <- i + 1
            elif c = '"' then
                entreAspas <- false
            else
                campo.Append(c) |> ignore
        elif c = '"' && campo.Length = 0 then
            entreAspas <- true
        elif c = separador then
            fecharCampo ()
        elif c = '\n' then
            fecharLinha ()
        elif c <> '\r' then
            campo.Append(c) |> ignore
        i <- i + 1

    if entreAspas then failwith "O CSV termina dentro de um campo entre aspas"
    fecharLinha ()
    List.ofSeq linhas

/// Monta um item da tabela com as propriedades na ordem dada.
let criarItem (campos: (string * string) list) : JsonObject =
    let item = JsonObject()
    for nome, valor in campos do
        item.Add(nome, JsonValue.Create valor)
    item

/// O código de um item é a primeira propriedade dele.
let obterCodigo (item: JsonObject) : string = (Seq.head item).Value.GetValue<string>()

/// Quando a fonte repete um código, vale a última linha dele.
let manterUltimo (itens: JsonObject list) : JsonObject list =
    itens |> List.rev |> List.distinctBy obterCodigo |> List.rev

/// Pasta das tabelas, a partir da raiz do repositório.
let pastaDeDados : Lazy<string> =
    lazy (
        let rec procurar (pasta: DirectoryInfo) =
            if isNull pasta then
                failwith "Execute o gerador dentro do repositório"
            elif File.Exists(Path.Combine(pasta.FullName, "BrazilianUtils.sln")) then
                Path.Combine(pasta.FullName, "BrazilianUtils", "Data")
            else
                procurar pasta.Parent
        procurar (DirectoryInfo(Directory.GetCurrentDirectory()))
    )

/// Itens que o arquivo tem hoje; vazio quando ele ainda não existe.
let lerItensAtuais (pasta: string) (arquivo: string) : JsonObject list =
    let caminho = Path.Combine(pasta, arquivo)
    if File.Exists caminho then
        JsonNode.Parse(File.ReadAllText caminho).["data"].AsArray()
        |> Seq.map (fun item -> item.DeepClone().AsObject())
        |> List.ofSeq
    else
        []

/// Acrescenta à tabela atual os códigos novos da fonte. Um código que saiu da
/// fonte continua na tabela e os que já existiam não mudam, para não alterar o
/// resultado de quem já usa a biblioteca.
let acrescentar (atuais: JsonObject list) (daFonte: JsonObject list) : JsonObject list =
    let existentes = atuais |> List.map obterCodigo |> Set.ofList
    atuais @ (daFonte |> List.filter (fun item -> not (existentes.Contains(obterCodigo item))))

let private opcoes =
    JsonSerializerOptions(Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, WriteIndented = false)

let private validar (tabela: Tabela) : unit =
    let codigos = tabela.Itens |> List.map obterCodigo
    if codigos.Length < tabela.Minimo then
        failwithf "%s teria %d itens; uma tabela completa tem pelo menos %d" tabela.Arquivo codigos.Length tabela.Minimo
    match codigos |> List.countBy id |> List.tryFind (fun (_, vezes) -> vezes > 1) with
    | Some (codigo, _) -> failwithf "%s teria o código %s repetido" tabela.Arquivo codigo
    | None -> ()

/// Conteúdo do arquivo de uma tabela, com os itens em ordem de código.
let serializar (data: DateOnly) (tabela: Tabela) : string =
    validar tabela
    let raiz = JsonObject()
    let fontes : JsonNode =
        match tabela.Fontes with
        | [ fonte ] -> JsonValue.Create fonte
        | fontes -> JsonArray(fontes |> List.map (fun f -> JsonValue.Create f :> JsonNode) |> Array.ofList)
    raiz.Add("source", fontes)
    raiz.Add("fetchedAt", JsonValue.Create(data.ToString("yyyy-MM-dd")))
    raiz.Add("coverage", JsonValue.Create "full")
    raiz.Add("note", JsonValue.Create tabela.Nota)
    for nome, valor in tabela.Extras do
        raiz.Add(nome, valor.DeepClone())
    raiz.Add("count", JsonValue.Create tabela.Itens.Length)
    let itens =
        tabela.Itens
        |> List.sortWith (fun a b -> String.CompareOrdinal(obterCodigo a, obterCodigo b))
        |> List.map (fun item -> item.DeepClone())
    raiz.Add("data", JsonArray(Array.ofList itens))
    raiz.ToJsonString opcoes

/// O conteúdo sem o que não é dado: a data de geração, as fontes e a nota.
let private somenteDados (json: string) : string =
    let raiz = JsonNode.Parse(json).AsObject()
    for nome in [ "source"; "fetchedAt"; "note" ] do
        raiz.Remove nome |> ignore
    raiz.ToJsonString opcoes

/// Grava a tabela e devolve um resumo do que mudou. Quando os dados são os
/// mesmos, o arquivo não é tocado: rodar de novo não gera diferença.
let gravar (pasta: string) (data: DateOnly) (tabela: Tabela) : string =
    let caminho = Path.Combine(pasta, tabela.Arquivo)
    let novo = serializar data tabela
    if File.Exists caminho && somenteDados (File.ReadAllText caminho) = somenteDados novo then
        sprintf "%s: sem mudança (%d itens)" tabela.Arquivo tabela.Itens.Length
    else
        let antes = lerItensAtuais pasta tabela.Arquivo |> List.map obterCodigo |> Set.ofList
        let depois = tabela.Itens |> List.map obterCodigo |> Set.ofList
        let temporario = caminho + ".tmp"
        File.WriteAllText(temporario, novo)
        File.Move(temporario, caminho, true)
        sprintf
            "%s: %d itens (%d novos, %d removidos)"
            tabela.Arquivo
            depois.Count
            (Set.difference depois antes).Count
            (Set.difference antes depois).Count
