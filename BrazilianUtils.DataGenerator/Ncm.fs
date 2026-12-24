/// Códigos NCM de 8 dígitos em vigor (Portal Único Siscomex).
module BrazilianUtils.DataGenerator.Ncm

open System
open System.Globalization
open System.Text.Json
open System.Text.Json.Nodes
open System.Text.RegularExpressions
open Common

let private url =
    "https://portalunico.siscomex.gov.br/classif/api/publico/nomenclatura/download/json?perfil=PUBLICO"

let private lerData (texto: string) : DateOnly =
    match DateOnly.TryParseExact(texto, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None) with
    | true, data -> data
    | false, _ -> failwithf "Data inesperada na tabela NCM: %s" texto

/// A descrição vem com marcação HTML e com os travessões que marcam o nível
/// ("-- Outros").
let private limparDescricao (texto: string) : string =
    let semMarcacao = Net.WebUtility.HtmlDecode(Regex.Replace(texto, "<[^>]+>", ""))
    Regex.Replace(normalizarEspacos semMarcacao, @"\A(?:-+ ?)+", "")

/// Lê as `Nomenclaturas` de 8 dígitos cuja vigência inclui a data.
let ler (hoje: DateOnly) (json: string) : JsonObject list =
    use documento = JsonDocument.Parse json
    [ for item in documento.RootElement.GetProperty("Nomenclaturas").EnumerateArray() do
          let campo (nome: string) = item.GetProperty(nome).GetString()
          let codigo = campo "Codigo"
          if Regex.IsMatch(codigo, @"\A[0-9]{4}\.[0-9]{2}\.[0-9]{2}\z")
             && lerData (campo "Data_Inicio") <= hoje
             && hoje <= lerData (campo "Data_Fim") then
              criarItem [ "code", codigo.Replace(".", ""); "description", limparDescricao (campo "Descricao") ] ]

let montar (hoje: DateOnly) (atuais: JsonObject list) (json: string) : Tabela =
    let daFonte = manterUltimo (ler hoje json)
    if daFonte.Length < 10000 then failwithf "A tabela NCM tem só %d códigos em vigor" daFonte.Length
    // Um código que está na tabela sem descrição recebe a da fonte.
    let codigosDaFonte = daFonte |> List.map obterCodigo |> Set.ofList
    let completos =
        atuais
        |> List.filter (fun item -> item.ContainsKey "description" || not (codigosDaFonte.Contains(obterCodigo item)))
    { Arquivo = "ncm.json"
      Fontes =
        [ url
          "https://tabelasfiscais.com.br/public/downloads/ncm.json - a mirror of the same table: the codes and descriptions that were already here." ]
      Nota =
        "Every 8-digit NCM code in force when it was added. Only codes are added: a code that is no longer in force stays, and existing descriptions are not changed."
      Minimo = 10000
      Extras = []
      Itens = acrescentar completos daFonte }

let gerar () : Tabela =
    let hoje = DateOnly.FromDateTime DateTime.UtcNow
    baixar url |> lerUtf8 |> montar hoje (lerItensAtuais pastaDeDados.Value "ncm.json")
