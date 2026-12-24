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

/// Índice de um campo da lista. Quando o valor se repete, vale o primeiro banco.
let private indexarPor (campo: BankInfo -> string) =
    lazy (
        let dicionario = System.Collections.Generic.Dictionary<string, BankInfo>()
        for banco in bancos.Value do
            dicionario.TryAdd(campo banco, banco) |> ignore
        dicionario
    )

/// Códigos COMPE da lista, com os 3 dígitos.
let internal codigosCompe = lazy (bancos.Value |> List.map (fun b -> b.Code) |> System.Collections.Generic.HashSet)

let private bancoPorCodigo = indexarPor (fun b -> b.Code)
let private bancoPorIspb = indexarPor (fun b -> b.Ispb)

let private procurar (indice: Lazy<System.Collections.Generic.Dictionary<string, BankInfo>>) (tamanho: int) (codigo: string) =
    match indice.Value.TryGetValue(codigo.PadLeft(tamanho, '0')) with
    | true, banco when codigo <> "" -> Some banco
    | _ -> None

/// Consulta um banco pelo código COMPE, com ou sem os zeros à esquerda. De uma
/// string são lidos apenas os dígitos, no máximo 3.
let GetByCode (code: obj) : BankInfo option = lerCodigo code |> apenasDigitos |> procurar bancoPorCodigo 3

/// Consulta um banco pelo ISPB (8 caracteres), com ou sem os zeros à esquerda e a
/// formatação. O ISPB pode ter letras, como o CNPJ alfanumérico.
let GetByIspb (value: obj) : BankInfo option = lerCodigo value |> apenasAlfanumericos |> procurar bancoPorIspb 8

/// Retorna todos os bancos com código COMPE publicados pelo Banco Central.
let List () : BankInfo list = bancos.Value
