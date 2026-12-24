/// Bancos com código COMPE, dos participantes do STR (Banco Central).
module BrazilianUtils.DataGenerator.Bank

open System.Text.RegularExpressions
open Common

let private url = "https://www.bcb.gov.br/content/estabilidadefinanceira/str1/ParticipantesSTR.csv"

/// Lê `ParticipantesSTR.csv`: ISPB, nome reduzido, código COMPE, participação
/// na Compe, acesso principal e nome por extenso. Um participante sem código
/// COMPE ("n/a") fica de fora.
let ler (csv: string) =
    match lerCsv ',' csv with
    | cabecalho :: linhas when cabecalho.Length >= 6 && cabecalho.[0].Trim() = "ISPB" ->
        linhas
        |> List.choose (fun campos ->
            match campos with
            | ispb :: _ :: codigo :: _ :: _ :: nome :: _ when
                Regex.IsMatch(codigo.Trim(), @"\A[0-9]{1,3}\z") && int codigo > 0 && nome.Trim() <> "" ->
                if not (Regex.IsMatch(ispb, @"\A[0-9]{8}\z")) then failwithf "ISPB inesperado: %s" ispb
                Some (criarItem [ "code", codigo.Trim().PadLeft(3, '0'); "ispb", ispb; "name", nome.Trim() ])
            | _ -> None)
    | _ -> failwith "O cabeçalho de ParticipantesSTR.csv mudou"

let montar (csv: string) : Tabela =
    { Arquivo = "banks.json"
      Fontes = [ url ]
      Nota = "Every STR participant that has a compensation code (COMPE), as published by Banco Central do Brasil."
      Minimo = 400
      Extras = []
      Itens = manterUltimo (ler csv) }

let gerar () : Tabela = baixar url |> lerUtf8 |> montar
