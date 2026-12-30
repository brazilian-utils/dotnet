module BrazilianUtils.State

open System
open System.Text.RegularExpressions
open Helpers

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
      IbgeCode: int }

/// As 27 unidades federativas brasileiras, na ordem alfabética pelo nome.
let private estados : StateInfo list =
    [ { Code = "AC"; Name = "Acre"; RegionCode = "N"; RegionName = "Norte"; IbgeCode = 12 }
      { Code = "AL"; Name = "Alagoas"; RegionCode = "NE"; RegionName = "Nordeste"; IbgeCode = 27 }
      { Code = "AP"; Name = "Amapá"; RegionCode = "N"; RegionName = "Norte"; IbgeCode = 16 }
      { Code = "AM"; Name = "Amazonas"; RegionCode = "N"; RegionName = "Norte"; IbgeCode = 13 }
      { Code = "BA"; Name = "Bahia"; RegionCode = "NE"; RegionName = "Nordeste"; IbgeCode = 29 }
      { Code = "CE"; Name = "Ceará"; RegionCode = "NE"; RegionName = "Nordeste"; IbgeCode = 23 }
      { Code = "DF"; Name = "Distrito Federal"; RegionCode = "CO"; RegionName = "Centro-Oeste"; IbgeCode = 53 }
      { Code = "ES"; Name = "Espírito Santo"; RegionCode = "SE"; RegionName = "Sudeste"; IbgeCode = 32 }
      { Code = "GO"; Name = "Goiás"; RegionCode = "CO"; RegionName = "Centro-Oeste"; IbgeCode = 52 }
      { Code = "MA"; Name = "Maranhão"; RegionCode = "NE"; RegionName = "Nordeste"; IbgeCode = 21 }
      { Code = "MT"; Name = "Mato Grosso"; RegionCode = "CO"; RegionName = "Centro-Oeste"; IbgeCode = 51 }
      { Code = "MS"; Name = "Mato Grosso do Sul"; RegionCode = "CO"; RegionName = "Centro-Oeste"; IbgeCode = 50 }
      { Code = "MG"; Name = "Minas Gerais"; RegionCode = "SE"; RegionName = "Sudeste"; IbgeCode = 31 }
      { Code = "PA"; Name = "Pará"; RegionCode = "N"; RegionName = "Norte"; IbgeCode = 15 }
      { Code = "PB"; Name = "Paraíba"; RegionCode = "NE"; RegionName = "Nordeste"; IbgeCode = 25 }
      { Code = "PR"; Name = "Paraná"; RegionCode = "S"; RegionName = "Sul"; IbgeCode = 41 }
      { Code = "PE"; Name = "Pernambuco"; RegionCode = "NE"; RegionName = "Nordeste"; IbgeCode = 26 }
      { Code = "PI"; Name = "Piauí"; RegionCode = "NE"; RegionName = "Nordeste"; IbgeCode = 22 }
      { Code = "RJ"; Name = "Rio de Janeiro"; RegionCode = "SE"; RegionName = "Sudeste"; IbgeCode = 33 }
      { Code = "RN"; Name = "Rio Grande do Norte"; RegionCode = "NE"; RegionName = "Nordeste"; IbgeCode = 24 }
      { Code = "RS"; Name = "Rio Grande do Sul"; RegionCode = "S"; RegionName = "Sul"; IbgeCode = 43 }
      { Code = "RO"; Name = "Rondônia"; RegionCode = "N"; RegionName = "Norte"; IbgeCode = 11 }
      { Code = "RR"; Name = "Roraima"; RegionCode = "N"; RegionName = "Norte"; IbgeCode = 14 }
      { Code = "SC"; Name = "Santa Catarina"; RegionCode = "S"; RegionName = "Sul"; IbgeCode = 42 }
      { Code = "SP"; Name = "São Paulo"; RegionCode = "SE"; RegionName = "Sudeste"; IbgeCode = 35 }
      { Code = "SE"; Name = "Sergipe"; RegionCode = "NE"; RegionName = "Nordeste"; IbgeCode = 28 }
      { Code = "TO"; Name = "Tocantins"; RegionCode = "N"; RegionName = "Norte"; IbgeCode = 17 } ]

let private normalizarNome (nome: string) : string =
    if isNull nome then
        ""
    else
        nome
        |> Text.RemoveAccents
        |> fun s -> Regex.Replace(s.Trim(), @"\s+", " ")
        |> fun s -> s.ToUpperInvariant()

/// Retorna o estado cujo código IBGE de 2 dígitos (cUF) corresponde ao valor
/// informado, ou None quando nenhum corresponder. De uma string são lidos
/// apenas os dígitos.
///
/// Examples:
///     (GetByIbgeCode "35").Value.Code = "SP"
let GetByIbgeCode (code: obj) : StateInfo option =
    lerNumeroParaConsulta code
    |> Option.bind (fun codigo -> estados |> List.tryFind (fun e -> e.IbgeCode = codigo))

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

/// Fuso horário da capital de cada estado, no banco de dados IANA (tzdata).
let private fusosHorarios =
    [ "AC", "America/Rio_Branco"
      "AL", "America/Maceio"
      "AP", "America/Belem"
      "AM", "America/Manaus"
      "BA", "America/Bahia"
      "CE", "America/Fortaleza"
      "DF", "America/Sao_Paulo"
      "ES", "America/Sao_Paulo"
      "GO", "America/Sao_Paulo"
      "MA", "America/Fortaleza"
      "MT", "America/Cuiaba"
      "MS", "America/Campo_Grande"
      "MG", "America/Sao_Paulo"
      "PA", "America/Belem"
      "PB", "America/Fortaleza"
      "PR", "America/Sao_Paulo"
      "PE", "America/Recife"
      "PI", "America/Fortaleza"
      "RJ", "America/Sao_Paulo"
      "RN", "America/Fortaleza"
      "RS", "America/Sao_Paulo"
      "RO", "America/Porto_Velho"
      "RR", "America/Boa_Vista"
      "SC", "America/Sao_Paulo"
      "SP", "America/Sao_Paulo"
      "SE", "America/Maceio"
      "TO", "America/Araguaina" ]
    |> Map.ofList

/// Retorna o fuso horário IANA (tzdata) da capital de um estado, a partir da
/// sigla, ignorando maiúsculas/minúsculas e espaços nas pontas.
let GetTimezone (stateCode: string) : string option =
    if isNull stateCode then None else Map.tryFind (stateCode.Trim().ToUpperInvariant()) fusosHorarios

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
