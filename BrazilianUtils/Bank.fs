module BrazilianUtils.Bank

open System
open System.Text.Json
open Helpers

type BankInfo =
    { Code: string
      Ispb: string
      Name: string }

/// Participantes do STR (Sistema de Transferência de Reservas) com código
/// COMPE, publicados pelo Banco Central do Brasil, carregados uma única vez a
/// partir do recurso incorporado `banks.json`.
let private bancos =
    lazy (
        let json = lerRecursoEmbutido "banks.json"
        use documento = JsonDocument.Parse(json)
        [ for item in documento.RootElement.GetProperty("data").EnumerateArray() ->
              { Code = item.GetProperty("code").GetString()
                Ispb = item.GetProperty("ispb").GetString()
                Name = item.GetProperty("name").GetString() } ]
    )

let private paraTexto (value: obj) : string =
    match value with
    | :? string as s -> s.Trim()
    | :? int as i -> string i
    | :? int64 as i -> string i
    | _ -> ""

/// Índice numérico de um campo da lista. Quando o valor se repete, vale o
/// primeiro banco.
let private indexarPor (campo: BankInfo -> string) =
    lazy (
        let dicionario = System.Collections.Generic.Dictionary<int, BankInfo>()
        for banco in bancos.Value do
            dicionario.TryAdd(int (campo banco), banco) |> ignore
        dicionario
    )

/// Códigos COMPE da lista, com os 3 dígitos.
let internal codigosCompe = lazy (bancos.Value |> List.map (fun b -> b.Code) |> System.Collections.Generic.HashSet)

let private bancoPorCodigo = indexarPor (fun b -> b.Code)
let private bancoPorIspb = indexarPor (fun b -> b.Ispb)

let private procurar (indice: Lazy<System.Collections.Generic.Dictionary<int, BankInfo>>) (numero: int) =
    match indice.Value.TryGetValue(numero) with
    | true, banco -> Some banco
    | false, _ -> None

/// Consulta um banco pelo código COMPE (3 dígitos, aceita sem zeros à
/// esquerda ou como número).
let GetByCode (code: obj) : BankInfo option =
    let texto = paraTexto code
    match Int32.TryParse(texto) with
    | false, _ -> None
    | true, numero -> procurar bancoPorCodigo numero

/// Consulta um banco pelo ISPB (8 dígitos, com ou sem zeros à esquerda).
let GetByIspb (value: obj) : BankInfo option =
    let texto = paraTexto value
    match Int32.TryParse(texto) with
    | false, _ -> None
    | true, numero -> procurar bancoPorIspb numero

/// Retorna todos os bancos com código COMPE publicados pelo Banco Central.
let List () : BankInfo list = bancos.Value
