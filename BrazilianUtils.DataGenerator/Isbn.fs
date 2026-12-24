/// Faixas do ISBN-13 (Agência Internacional do ISBN).
module BrazilianUtils.DataGenerator.Isbn

open System.Text.Json.Nodes
open System.Text.RegularExpressions
open System.Xml.Linq
open Common

let private url = "https://www.isbn-international.org/export_rangemessage.xml"

let private ultimoValor = 9999999

let private obterTexto (nome: string) (elemento: XElement) : string =
    match elemento.Element(XName.Get nome) with
    | null -> failwithf "O RangeMessage não tem <%s> onde deveria" nome
    | filho -> filho.Value.Trim()

/// Uma regra é o fim da faixa sem os 9 finais, seguido do tamanho do elemento
/// em um dígito: até 1999999, com tamanho 2, é "12".
let private escreverRegra (fim: int) (tamanho: string) : string = fim.ToString("D7").TrimEnd('9') + tamanho

/// Escreve as regras em sequência: cada faixa começa onde a anterior termina, e
/// um intervalo que a agência não cita vira uma faixa não atribuída (tamanho 0).
let private escreverRegras (elemento: XElement) : string =
    let regras = ResizeArray<string>()
    let mutable proximo = 0
    for regra in elemento.Descendants(XName.Get "Rule") do
        let faixa = Regex.Match(obterTexto "Range" regra, @"\A([0-9]{7})-([0-9]{7})\z")
        let tamanho = obterTexto "Length" regra
        if not (faixa.Success && Regex.IsMatch(tamanho, @"\A[0-9]\z")) then failwithf "Regra inesperada: %O" regra
        let inicio, fim = int faixa.Groups.[1].Value, int faixa.Groups.[2].Value
        if inicio < proximo || fim < inicio then failwithf "Faixas sobrepostas em %s" (obterTexto "Prefix" elemento)
        if inicio > proximo then regras.Add(escreverRegra (inicio - 1) "0")
        regras.Add(escreverRegra fim tamanho)
        proximo <- fim + 1
    if proximo <= ultimoValor then regras.Add(escreverRegra ultimoValor "0")
    String.concat "," regras

let montar (xml: string) : Tabela =
    let raiz = (XDocument.Parse xml).Root
    let prefixos = JsonObject()
    for elemento in raiz.Descendants(XName.Get "EAN.UCC") do
        prefixos.Add(obterTexto "Prefix" elemento, JsonValue.Create(escreverRegras elemento))
    if prefixos.Count = 0 then failwith "O RangeMessage não tem os prefixos GS1"
    { Arquivo = "isbn-ranges.json"
      Fontes = [ url ]
      Nota =
        sprintf
            "RangeMessage of the International ISBN Agency of %s. Each rule list covers the 7 digits after the part already read: every item is the last value of a range without its trailing 9s, followed by the element length in one digit (0 = range not assigned)."
            (obterTexto "MessageDate" raiz)
      Minimo = 250
      Extras = [ "prefixes", prefixos ]
      Itens =
        [ for grupo in raiz.Descendants(XName.Get "Group") ->
              criarItem
                  [ "group", obterTexto "Prefix" grupo
                    "agency", obterTexto "Agency" grupo
                    "rules", escreverRegras grupo ] ] }

let gerar () : Tabela = baixar url |> lerUtf8 |> montar
