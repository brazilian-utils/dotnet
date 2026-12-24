module BrazilianUtils.Helpers

open System

let internal isNotRepdigit (value : int list) =
    value
    |> Seq.forall (fun elem -> elem = value.[0])
    |> not

let internal charToInt (c : char) =
    int c - int '0'

let internal hasValue value =
    Seq.length value <> 0

let internal calculateModulus11 weights (value : int list) =
    weights
    |> List.mapi (fun i weight -> value.[i] * weight)
    |> List.sum
    |> (fun x -> x % 11)

let internal generateRandomNumbers count =
    let rnd = System.Random()
    List.init count (fun _ -> rnd.Next(0, 10))

let internal hasLength length value =
    List.length value = length

let OnlyNumbers value =
    value
    |> String.filter Char.IsDigit

let internal stringToIntList value =
    value
    |> OnlyNumbers
    |> Seq.map charToInt
    |> Seq.toList

/// Lê o conteúdo textual de um recurso incorporado (embedded resource) pelo
/// seu nome lógico (`LogicalName` no .fsproj).
let internal lerRecursoEmbutido (nomeLogico: string) : string =
    let assembly = System.Reflection.Assembly.GetExecutingAssembly()
    use stream = assembly.GetManifestResourceStream(nomeLogico)
    if isNull stream then
        failwithf "Recurso incorporado não encontrado: %s" nomeLogico
    use leitor = new System.IO.StreamReader(stream)
    leitor.ReadToEnd()

/// Lê um código fiscal (string ou número) como texto. Um número só é aceito
/// quando é inteiro, não negativo e no máximo 2^53 - 1; o resto vira "".
let internal lerCodigo (value: obj) : string =
    match value with
    | :? string as s -> s
    | :? int as i when i >= 0 -> string i
    | :? int64 as i when i >= 0L && i <= 9007199254740991L -> string i
    | _ -> ""

/// Mantém apenas os dígitos de um código, limitado a `tamanho` dígitos.
let internal digitosDoCodigo (tamanho: int) (value: obj) : string =
    let digitos = lerCodigo value |> String.filter Char.IsAsciiDigit
    if digitos.Length > tamanho then digitos.Substring(0, tamanho) else digitos

/// Lê como número os dígitos de um código usado em consulta. O resto do texto é
/// ignorado. Devolve None quando não há dígitos ou eles passam de `int`.
///
/// Examples:
///     lerNumeroParaConsulta "DDD 11" = Some 11
let internal lerNumeroParaConsulta (value: obj) : int option =
    match Int32.TryParse(lerCodigo value |> String.filter Char.IsAsciiDigit) with
    | true, numero -> Some numero
    | false, _ -> None

/// Interpreta um código para consulta: dígitos nus são preenchidos com zeros
/// à esquerda até `tamanho`; um valor com máscara é lido como está escrito.
/// Devolve só os dígitos, ou None quando o valor não segue `padrao`.
let internal lerCodigoParaConsulta (tamanho: int) (padrao: string) (value: obj) : string option =
    let texto = (lerCodigo value).Trim()
    let completo =
        if texto <> "" && texto |> Seq.forall Char.IsAsciiDigit then texto.PadLeft(tamanho, '0') else texto
    if System.Text.RegularExpressions.Regex.IsMatch(completo, padrao) then
        Some (completo |> String.filter Char.IsAsciiDigit)
    else
        None

/// Siglas das 27 unidades da federação.
let internal siglasDosEstados =
    set [ "AC"; "AL"; "AP"; "AM"; "BA"; "CE"; "DF"; "ES"; "GO"; "MA"; "MT"; "MS"; "MG"; "PA"; "PB"; "PR"; "PE"
          "PI"; "RJ"; "RN"; "RS"; "RO"; "RR"; "SC"; "SP"; "SE"; "TO" ]

/// Separadores que as máscaras aceitam entre os grupos, em qualquer quantidade.
let internal separadores = @"[\s.\-/]*"

/// Monta a expressão que aceita grupos de dígitos escritos juntos ou
/// separados por espaço, `.`, `-` ou `/`.
///
/// Examples:
///     formatoDeDigitos [ 3; 3; 3; 2 ] aceita "12345678909" e "123.456.789-09"
let internal formatoDeDigitos (grupos: int list) =
    let corpo = grupos |> List.map (sprintf "[0-9]{%d}") |> String.concat separadores
    System.Text.RegularExpressions.Regex($@"\A{corpo}\z")

/// Remove os separadores das máscaras: espaço, `.`, `-` e `/`.
let internal removerSeparadores (texto: string) : string =
    texto |> String.filter (fun c -> not (Char.IsWhiteSpace c || c = '.' || c = '-' || c = '/'))

/// Mantém apenas os dígitos de 0 a 9.
let internal apenasDigitos (texto: string) : string =
    texto |> String.filter Char.IsAsciiDigit

/// Mantém apenas letras sem acento e dígitos, em maiúsculas.
let internal apenasAlfanumericos (texto: string) : string =
    (texto |> String.filter Char.IsAsciiLetterOrDigit).ToUpperInvariant()

let internal cortar (tamanho: int) (texto: string) : string =
    if texto.Length > tamanho then texto.Substring(0, tamanho) else texto

/// Sorteia `quantidade` dígitos.
let internal sortearDigitos (quantidade: int) : string =
    String.init quantidade (fun _ -> string (Random.Shared.Next 10))

/// Aplica uma máscara a um valor já limpo, até onde os caracteres alcançarem:
/// cada `0` copia um caractere e cada `*` esconde um. Um separador só é escrito
/// quando há caractere depois dele, e os que sobram são descartados.
/// `preencher` completa com zeros à esquerda.
let internal aplicarMascara (mascara: string) (preencher: bool option) (valor: string) : string =
    if valor = "" then
        ""
    else
        let tamanho = mascara |> Seq.filter (fun c -> c = '0' || c = '*') |> Seq.length
        let completo = if preencher = Some true then valor.PadLeft(tamanho, '0') else valor
        let sb = System.Text.StringBuilder()
        let mutable indice = 0
        for c in mascara do
            if indice < completo.Length then
                if c = '0' || c = '*' then
                    sb.Append(if c = '*' then c else completo.[indice]) |> ignore
                    indice <- indice + 1
                else
                    sb.Append(c) |> ignore
        sb.ToString()

/// Aplica uma máscara aos dígitos de um código. `preencher` completa com zeros
/// à esquerda.
let internal formatarCodigo (mascara: string) (preencher: bool option) (value: obj) : string =
    lerCodigo value |> apenasDigitos |> aplicarMascara mascara preencher

/// Carrega uma tabela oficial (`data` do recurso incorporado) uma única vez,
/// indexada pelo código.
let internal carregarTabela (nomeLogico: string) (lerItem: System.Text.Json.JsonElement -> 'a) =
    lazy (
        use documento = System.Text.Json.JsonDocument.Parse(lerRecursoEmbutido nomeLogico)
        let dicionario = System.Collections.Generic.Dictionary<string, 'a>()
        for item in documento.RootElement.GetProperty("data").EnumerateArray() do
            dicionario.[item.GetProperty("code").GetString()] <- lerItem item
        dicionario
    )
