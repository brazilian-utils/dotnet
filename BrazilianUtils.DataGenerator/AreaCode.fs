/// DDD de cada município (Anatel).
module BrazilianUtils.DataGenerator.AreaCode

open System.IO
open System.Text.Json.Nodes
open System.Text.RegularExpressions
open Common

let private url = "https://www.anatel.gov.br/dadosabertos/paineis_de_dados/areastarifarias/pgcn.zip"
let private arquivo = "pgcn/Codigos_Nacionais.csv"

let private cabecalhoEsperado =
    [ "CO_MUNICIPIO"; "SG_UF"; "NO_UF"; "NO_MUNICIPIO"; "CN"; "DT_INICIO_VIGENCIA"; "DT_FIM_VIGENCIA"
      "DE_ALTERACAO_REGULAMENTAR"; "VIGENTE" ]

/// Lê `pgcn/Codigos_Nacionais.csv`. Os DDDs anteriores de um município continuam no
/// arquivo com `VIGENTE` igual a "Não" e ficam de fora.
let ler (csv: string) : JsonObject list =
    match lerCsv ';' csv with
    | cabecalho :: linhas when cabecalho = cabecalhoEsperado ->
        linhas
        |> List.filter (fun campos -> List.tryItem 8 campos = Some "Sim")
        |> List.map (fun campos ->
            let codigo, ddd = campos.[0], campos.[4]
            if not (Regex.IsMatch(codigo, @"\A[0-9]{7}\z") && Regex.IsMatch(ddd, @"\A[1-9]{2}\z")) then
                failwithf "Linha inesperada em %s: %s" arquivo (String.concat ";" campos)
            let item = criarItem [ "code", codigo ]
            item.Add("areaCode", JsonValue.Create(int ddd))
            item)
    | _ -> failwithf "O cabeçalho de %s mudou" arquivo

/// Os municípios precisam ser os mesmos de `municipalities.json`.
let montar (municipios: Set<string>) (csv: string) : Tabela =
    let itens = ler csv
    let codigos = itens |> List.map obterCodigo |> Set.ofList
    if codigos <> municipios then
        let diferenca = (Set.difference codigos municipios) + (Set.difference municipios codigos)
        failwithf "Municípios diferentes dos de municipalities.json: %s" (String.concat ", " (Seq.truncate 10 diferenca))
    { Arquivo = "municipality-area-codes.json"
      Fontes = [ url ]
      Nota = "DDD (Código Nacional) of every municipality, from the Codigos_Nacionais.csv published by Anatel, rows in force only."
      Minimo = 5500
      Extras = []
      Itens = itens }

let gerar () : Tabela =
    let municipios =
        lerItensAtuais pastaDeDados.Value "municipalities.json" |> List.map obterCodigo |> Set.ofList
    baixar url |> lerArquivoDoZip arquivo |> lerUtf8 |> montar municipios
