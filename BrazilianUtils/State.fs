module BrazilianUtils.State

open System
open System.Text.RegularExpressions

/// Uma das cinco Grandes Regiões do IBGE.
type RegionInfo =
    { Code: string
      Name: string
      IbgeCode: int }

type StateInfo =
    { Code: string
      Name: string
      RegionCode: string
      RegionName: string
      IbgeCode: int
      Timezone: string }

/// As 27 unidades federativas brasileiras, na ordem alfabética pelo nome.
let private estados : StateInfo list =
    [ { Code = "AC"; Name = "Acre"; RegionCode = "N"; RegionName = "Norte"; IbgeCode = 12; Timezone = "America/Rio_Branco" }
      { Code = "AL"; Name = "Alagoas"; RegionCode = "NE"; RegionName = "Nordeste"; IbgeCode = 27; Timezone = "America/Maceio" }
      { Code = "AP"; Name = "Amapá"; RegionCode = "N"; RegionName = "Norte"; IbgeCode = 16; Timezone = "America/Belem" }
      { Code = "AM"; Name = "Amazonas"; RegionCode = "N"; RegionName = "Norte"; IbgeCode = 13; Timezone = "America/Manaus" }
      { Code = "BA"; Name = "Bahia"; RegionCode = "NE"; RegionName = "Nordeste"; IbgeCode = 29; Timezone = "America/Bahia" }
      { Code = "CE"; Name = "Ceará"; RegionCode = "NE"; RegionName = "Nordeste"; IbgeCode = 23; Timezone = "America/Fortaleza" }
      { Code = "DF"; Name = "Distrito Federal"; RegionCode = "CO"; RegionName = "Centro-Oeste"; IbgeCode = 53; Timezone = "America/Sao_Paulo" }
      { Code = "ES"; Name = "Espírito Santo"; RegionCode = "SE"; RegionName = "Sudeste"; IbgeCode = 32; Timezone = "America/Sao_Paulo" }
      { Code = "GO"; Name = "Goiás"; RegionCode = "CO"; RegionName = "Centro-Oeste"; IbgeCode = 52; Timezone = "America/Sao_Paulo" }
      { Code = "MA"; Name = "Maranhão"; RegionCode = "NE"; RegionName = "Nordeste"; IbgeCode = 21; Timezone = "America/Fortaleza" }
      { Code = "MT"; Name = "Mato Grosso"; RegionCode = "CO"; RegionName = "Centro-Oeste"; IbgeCode = 51; Timezone = "America/Cuiaba" }
      { Code = "MS"; Name = "Mato Grosso do Sul"; RegionCode = "CO"; RegionName = "Centro-Oeste"; IbgeCode = 50; Timezone = "America/Campo_Grande" }
      { Code = "MG"; Name = "Minas Gerais"; RegionCode = "SE"; RegionName = "Sudeste"; IbgeCode = 31; Timezone = "America/Sao_Paulo" }
      { Code = "PA"; Name = "Pará"; RegionCode = "N"; RegionName = "Norte"; IbgeCode = 15; Timezone = "America/Belem" }
      { Code = "PB"; Name = "Paraíba"; RegionCode = "NE"; RegionName = "Nordeste"; IbgeCode = 25; Timezone = "America/Fortaleza" }
      { Code = "PR"; Name = "Paraná"; RegionCode = "S"; RegionName = "Sul"; IbgeCode = 41; Timezone = "America/Sao_Paulo" }
      { Code = "PE"; Name = "Pernambuco"; RegionCode = "NE"; RegionName = "Nordeste"; IbgeCode = 26; Timezone = "America/Recife" }
      { Code = "PI"; Name = "Piauí"; RegionCode = "NE"; RegionName = "Nordeste"; IbgeCode = 22; Timezone = "America/Fortaleza" }
      { Code = "RJ"; Name = "Rio de Janeiro"; RegionCode = "SE"; RegionName = "Sudeste"; IbgeCode = 33; Timezone = "America/Sao_Paulo" }
      { Code = "RN"; Name = "Rio Grande do Norte"; RegionCode = "NE"; RegionName = "Nordeste"; IbgeCode = 24; Timezone = "America/Fortaleza" }
      { Code = "RS"; Name = "Rio Grande do Sul"; RegionCode = "S"; RegionName = "Sul"; IbgeCode = 43; Timezone = "America/Sao_Paulo" }
      { Code = "RO"; Name = "Rondônia"; RegionCode = "N"; RegionName = "Norte"; IbgeCode = 11; Timezone = "America/Porto_Velho" }
      { Code = "RR"; Name = "Roraima"; RegionCode = "N"; RegionName = "Norte"; IbgeCode = 14; Timezone = "America/Boa_Vista" }
      { Code = "SC"; Name = "Santa Catarina"; RegionCode = "S"; RegionName = "Sul"; IbgeCode = 42; Timezone = "America/Sao_Paulo" }
      { Code = "SP"; Name = "São Paulo"; RegionCode = "SE"; RegionName = "Sudeste"; IbgeCode = 35; Timezone = "America/Sao_Paulo" }
      { Code = "SE"; Name = "Sergipe"; RegionCode = "NE"; RegionName = "Nordeste"; IbgeCode = 28; Timezone = "America/Maceio" }
      { Code = "TO"; Name = "Tocantins"; RegionCode = "N"; RegionName = "Norte"; IbgeCode = 17; Timezone = "America/Araguaina" } ]

let private normalizarNome (nome: string) : string =
    if isNull nome then
        ""
    else
        nome
        |> Text.RemoveAccents
        |> fun s -> Regex.Replace(s.Trim(), @"\s+", " ")
        |> fun s -> s.ToUpperInvariant()

/// Retorna o estado cujo código IBGE de 2 dígitos (cUF) corresponde ao valor
/// informado, ou None quando nenhum corresponder.
let GetByIbgeCode (code: obj) : StateInfo option =
    let codigo =
        match code with
        | :? string as s ->
            match Int32.TryParse(s.Trim()) with
            | true, n -> Some n
            | false, _ -> None
        | :? int as i -> Some i
        | _ -> None
    match codigo with
    | None -> None
    | Some n -> estados |> List.tryFind (fun e -> e.IbgeCode = n)

/// Retorna a sigla de um estado a partir do nome completo, ignorando
/// acentos, maiúsculas/minúsculas e espaços nas pontas.
let GetCodeByName (name: string) : string option =
    if String.IsNullOrWhiteSpace name then
        None
    else
        let alvo = normalizarNome name
        estados
        |> List.tryFind (fun e -> normalizarNome e.Name = alvo)
        |> Option.map (fun e -> e.Code)

/// Retorna o nome completo de um estado a partir da sigla, ignorando
/// maiúsculas/minúsculas e espaços nas pontas.
let GetNameByCode (code: string) : string option =
    if String.IsNullOrWhiteSpace code then
        None
    else
        let alvo = code.Trim().ToUpperInvariant()
        estados
        |> List.tryFind (fun e -> e.Code = alvo)
        |> Option.map (fun e -> e.Name)

/// Retorna o fuso horário IANA (tzdata) da capital de um estado, a partir da
/// sigla, ignorando maiúsculas/minúsculas e espaços nas pontas.
let GetTimezone (stateCode: string) : string option =
    if String.IsNullOrWhiteSpace stateCode then
        None
    else
        let alvo = stateCode.Trim().ToUpperInvariant()
        estados
        |> List.tryFind (fun e -> e.Code = alvo)
        |> Option.map (fun e -> e.Timezone)

/// As cinco Grandes Regiões, na ordem do identificador do IBGE.
let private regioes : RegionInfo list =
    [ { Code = "N"; Name = "Norte"; IbgeCode = 1 }
      { Code = "NE"; Name = "Nordeste"; IbgeCode = 2 }
      { Code = "SE"; Name = "Sudeste"; IbgeCode = 3 }
      { Code = "S"; Name = "Sul"; IbgeCode = 4 }
      { Code = "CO"; Name = "Centro-Oeste"; IbgeCode = 5 } ]

/// Código IBGE da capital de cada estado.
let private capitais =
    [ "AC", "1200401" // Rio Branco
      "AL", "2704302" // Maceió
      "AM", "1302603" // Manaus
      "AP", "1600303" // Macapá
      "BA", "2927408" // Salvador
      "CE", "2304400" // Fortaleza
      "DF", "5300108" // Brasília
      "ES", "3205309" // Vitória
      "GO", "5208707" // Goiânia
      "MA", "2111300" // São Luís
      "MG", "3106200" // Belo Horizonte
      "MS", "5002704" // Campo Grande
      "MT", "5103403" // Cuiabá
      "PA", "1501402" // Belém
      "PB", "2507507" // João Pessoa
      "PE", "2611606" // Recife
      "PI", "2211001" // Teresina
      "PR", "4106902" // Curitiba
      "RJ", "3304557" // Rio de Janeiro
      "RN", "2408102" // Natal
      "RO", "1100205" // Porto Velho
      "RR", "1400100" // Boa Vista
      "RS", "4314902" // Porto Alegre
      "SC", "4205407" // Florianópolis
      "SE", "2800308" // Aracaju
      "SP", "3550308" // São Paulo
      "TO", "1721000" ] // Palmas
    |> Map.ofList

/// Retorna a capital de um estado (o município, com seu código IBGE) a partir
/// da sigla, ignorando maiúsculas/minúsculas e espaços nas pontas.
///
/// Examples:
///     GetCapital "SP" = Some { Code = "3550308"; Name = "São Paulo"; StateCode = "SP" }
let GetCapital (stateCode: string) : Municipality.MunicipalityInfo option =
    if String.IsNullOrWhiteSpace stateCode then
        None
    else
        capitais
        |> Map.tryFind (stateCode.Trim().ToUpperInvariant())
        |> Option.bind (fun codigo -> Municipality.GetByCode codigo)

/// Retorna as cinco regiões brasileiras (Grandes Regiões do IBGE), na ordem do
/// identificador do IBGE: Norte, Nordeste, Sudeste, Sul e Centro-Oeste.
let GetRegions () : RegionInfo list = regioes

/// Retorna os estados de uma região (`N`, `NE`, `SE`, `S` ou `CO`), ordenados
/// pelo nome, ignorando maiúsculas/minúsculas e espaços nas pontas. Uma região
/// desconhecida devolve uma lista vazia.
///
/// Examples:
///     ListByRegion "S" = [ Paraná; Rio Grande do Sul; Santa Catarina ]
let ListByRegion (regionCode: string) : StateInfo list =
    if String.IsNullOrWhiteSpace regionCode then
        []
    else
        let alvo = regionCode.Trim().ToUpperInvariant()
        estados |> List.filter (fun e -> e.RegionCode = alvo)

/// Retorna as 27 unidades federativas brasileiras, ordenadas pelo nome.
let List () : StateInfo list = estados
