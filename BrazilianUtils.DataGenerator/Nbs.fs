/// NBS 2.0, a Nomenclatura Brasileira de Serviços (MDIC).
module BrazilianUtils.DataGenerator.Nbs

open System.Text.Json.Nodes
open System.Text.RegularExpressions
open Common

let private url = "https://www.gov.br/mdic/pt-br/images/REPOSITORIO/scs/decos/NBS/NBSa_2-0.csv"

/// Lê os códigos completos, de 9 dígitos. Os títulos de capítulo, posição e
/// subposição não classificam nada sozinhos e ficam de fora.
let ler (csv: string) : JsonObject list =
    match lerCsv ';' csv with
    | cabecalho :: linhas when (String.concat ";" cabecalho).Trim() = "NBS 2.0;DESCRIÇÃO" ->
        linhas
        |> List.choose (fun campos ->
            match campos with
            | codigo :: descricao when Regex.IsMatch(codigo.Trim(), @"\A[0-9]\.[0-9]{4}\.[0-9]{2}\.[0-9]{2}\z") ->
                match normalizarEspacos (String.concat ";" descricao) with
                | "" -> None
                | texto -> Some (criarItem [ "code", codigo.Trim().Replace(".", ""); "description", texto ])
            | _ -> None)
    | _ -> failwith "O cabeçalho da tabela NBS mudou"

let montar (csv: string) : Tabela =
    { Arquivo = "nbs.json"
      Fontes = [ url ]
      Nota = "NBS 2.0, complete 9-digit codes only."
      Minimo = 900
      Extras = []
      Itens = manterUltimo (ler csv) }

let gerar () : Tabela = baixar url |> lerLatin1 |> montar
