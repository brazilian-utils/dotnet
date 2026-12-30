module BrazilianUtils.Municipality

open System
open System.Text.Json
open System.Text.RegularExpressions
open Helpers

type MunicipalityInfo =
    { Code: string
      Name: string
      StateCode: string }

let private tamanho = 7

/// Todos os municípios brasileiros publicados pelo IBGE, carregados uma
/// única vez a partir do recurso incorporado `municipalities.json`.
let private todos : Lazy<MunicipalityInfo list> =
    lazy (
        let json = lerRecursoEmbutido "municipalities.json"
        use documento = JsonDocument.Parse(json)
        [ for item in documento.RootElement.GetProperty("data").EnumerateArray() ->
            { Code = item.GetProperty("code").GetString()
              Name = item.GetProperty("name").GetString()
              StateCode = item.GetProperty("stateCode").GetString() } ]
    )

/// Ordem alfabética em português. O modo invariante de globalização, o padrão das
/// imagens Alpine do .NET, não tem a cultura pt-BR: nele, os acentos são ignorados.
let private compararNomes : string -> string -> int =
    try
        let comparador = StringComparer.Create(Globalization.CultureInfo("pt-BR"), true)
        fun a b -> comparador.Compare(a, b)
    with :? Globalization.CultureNotFoundException ->
        fun a b -> StringComparer.OrdinalIgnoreCase.Compare(Text.RemoveAccents a, Text.RemoveAccents b)

/// Consulta um município pelo seu código IBGE de 7 dígitos.
let GetByCode (code: obj) : MunicipalityInfo option =
    let texto =
        match code with
        | :? string as s -> OnlyNumbers s
        | :? int as i -> string i
        | :? int64 as i -> string i
        | _ -> ""
    if texto.Length <> tamanho then
        None
    else
        todos.Value |> List.tryFind (fun m -> m.Code = texto)

/// Normaliza um nome para comparação: sem acentos, sem espaços repetidos ou
/// nas pontas e em maiúsculas ("ß" vira "SS", como na regra Unicode). Os
/// apóstrofos ’ e ‘ e os acentos soltos ´ e ` são lidos como '.
let private normalizarNome (nome: string) : string =
    if isNull nome then
        ""
    else
        let nome = Regex.Replace(Text.RemoveAccents nome, "[’‘´`]", "'")
        Regex.Replace(nome.Trim(), @"\s+", " ").Replace("ß", "SS").ToUpperInvariant()

/// Índice (sigla do estado, nome normalizado) -> código IBGE.
let private codigoPorNome : Lazy<System.Collections.Generic.Dictionary<struct (string * string), string>> =
    lazy (
        let dicionario = System.Collections.Generic.Dictionary<struct (string * string), string>()
        for m in todos.Value do
            dicionario.TryAdd(struct (m.StateCode, normalizarNome m.Name), m.Code) |> ignore
        dicionario
    )

/// Retorna o código IBGE de 7 dígitos de um município a partir do nome e da
/// sigla do estado, ou None quando não houver o município no estado. Acentos,
/// maiúsculas/minúsculas e espaços repetidos ou nas pontas são ignorados, e o
/// apóstrofo pode ser ', ’, ‘, ´ ou `.
///
/// Examples:
///     GetCodeByName "São Paulo" "SP" = Some "3550308"
///     GetCodeByName "conceicao do coite" "ba" = Some "2908408"
///     GetCodeByName "São Paulo" "RJ" = None
let GetCodeByName (municipalityName: string) (stateCode: string) : string option =
    if String.IsNullOrWhiteSpace municipalityName || String.IsNullOrWhiteSpace stateCode then
        None
    else
        let chave = struct (stateCode.Trim().ToUpperInvariant(), normalizarNome municipalityName)
        match codigoPorNome.Value.TryGetValue(chave) with
        | true, codigo -> Some codigo
        | false, _ -> None

/// Retorna os municípios atendidos por um DDD: primeiro os do estado-sede do
/// DDD, depois os dos demais estados, cada grupo ordenado pelo nome. De uma
/// string são lidos apenas os dígitos; um DDD fora de uso devolve uma lista
/// vazia.
///
/// Examples:
///     ListByAreaCode "(61)" = [ Brasília (DF); Águas Lindas de Goiás (GO); ... ]
let ListByAreaCode (areaCode: obj) : MunicipalityInfo list =
    let ddd =
        match areaCode with
        | :? string as s -> OnlyNumbers s
        | :? int as i -> string i
        | :? int64 as i -> string i
        | _ -> ""
    match AreaCode.GetInfo ddd with
    | None -> []
    | Some info ->
        let municipios =
            todos.Value |> List.filter (fun m -> AreaCode.dddPorMunicipio.Value.[m.Code] = info.AreaCode)
        info.StateCodes
        |> List.collect (fun uf ->
            municipios
            |> List.filter (fun m -> m.StateCode = uf)
            |> List.sortWith (fun a b -> compararNomes a.Name b.Name))

/// Retorna os municípios brasileiros publicados pelo IBGE, ordenados pelo
/// nome: todos, ou apenas os de um estado (comparação sensível a maiúsculas,
/// como no contrato).
let List (stateCode: string option) : MunicipalityInfo list =
    let filtrados =
        match stateCode with
        | None -> todos.Value
        | Some uf when uf = "" -> []
        | Some uf -> todos.Value |> List.filter (fun m -> m.StateCode = uf)
    filtrados |> List.sortWith (fun a b -> compararNomes a.Name b.Name)
