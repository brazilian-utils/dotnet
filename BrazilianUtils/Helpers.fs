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

/// Aplica uma máscara (cada `0` é um dígito) até onde os dígitos alcançarem:
/// um separador só é escrito quando há dígito depois dele, e os dígitos que
/// sobram são descartados. `preencher` completa com zeros à esquerda.
let internal formatarCodigo (mascara: string) (preencher: bool option) (value: obj) : string =
    let tamanho = mascara |> Seq.filter ((=) '0') |> Seq.length
    let digitos = digitosDoCodigo tamanho value
    if digitos = "" then
        ""
    else
        let codigo = if preencher = Some true then digitos.PadLeft(tamanho, '0') else digitos
        let sb = System.Text.StringBuilder()
        let mutable indice = 0
        for c in mascara do
            if indice < codigo.Length then
                if c = '0' then
                    sb.Append(codigo.[indice]) |> ignore
                    indice <- indice + 1
                else
                    sb.Append(c) |> ignore
        sb.ToString()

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
