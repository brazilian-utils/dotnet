/// Leitura das planilhas `.xlsx` publicadas pelo governo.
module BrazilianUtils.DataGenerator.Xlsx

open System
open System.Text.RegularExpressions
open System.Xml.Linq
open Common

let private nsPlanilha = XNamespace.Get "http://schemas.openxmlformats.org/spreadsheetml/2006/main"
let private nsRelacao = XNamespace.Get "http://schemas.openxmlformats.org/officeDocument/2006/relationships"

let private lerXml (zip: byte[]) (caminho: string) : XElement =
    (lerArquivoDoZip caminho zip |> lerUtf8 |> XDocument.Parse).Root

let private atributo (nome: XName) (elemento: XElement) : string =
    match elemento.Attribute nome with
    | null -> ""
    | valor -> valor.Value

let private filhos (nome: string) (elemento: XElement) = elemento.Elements(nsPlanilha + nome) |> List.ofSeq

/// Texto de um elemento, com os trechos de formatação juntos. A leitura
/// fonética (`rPh`) fica de fora.
let private lerTexto (elemento: XElement) : string =
    elemento.Descendants(nsPlanilha + "t")
    |> Seq.filter (fun t -> t.Ancestors(nsPlanilha + "rPh") |> Seq.isEmpty)
    |> Seq.map (fun t -> t.Value)
    |> String.concat ""

/// Índice da coluna de uma referência: A1 é 0, AA1 é 26.
let private lerColuna (referencia: string) : int =
    let letras = Regex.Match(referencia, @"\A[A-Z]{1,3}").Value
    if letras = "" then failwithf "Referência de célula inesperada: %s" referencia
    (letras |> Seq.fold (fun total letra -> total * 26 + int letra - int 'A' + 1) 0) - 1

let private lerCelula (textos: string[]) (celula: XElement) : string =
    let valor = filhos "v" celula |> List.tryHead |> Option.map (fun v -> v.Value) |> Option.defaultValue ""
    match atributo (XName.Get "t") celula with
    | "inlineStr" -> lerTexto celula
    | "s" when valor <> "" -> textos.[int valor]
    | _ -> valor

let private lerLinha (textos: string[]) (linha: XElement) : string list =
    let celulas =
        filhos "c" linha |> List.map (fun c -> lerColuna (atributo (XName.Get "r") c), lerCelula textos c)
    if celulas.IsEmpty then
        []
    else
        let porColuna = Map.ofList celulas
        [ for coluna in 0 .. (celulas |> List.map fst |> List.max) ->
              porColuna |> Map.tryFind coluna |> Option.defaultValue "" ]

/// Linhas de uma planilha na posição em que aparecem. Uma linha que o arquivo
/// não tem é lida como uma linha vazia.
let private lerLinhas (textos: string[]) (planilha: XElement) : string list list =
    let linhas =
        planilha
        |> filhos "sheetData"
        |> List.collect (filhos "row")
        |> List.map (fun linha -> int (atributo (XName.Get "r") linha), lerLinha textos linha)
    if linhas.IsEmpty then
        []
    else
        let porNumero = Map.ofList linhas
        [ for numero in 1 .. (linhas |> List.map fst |> List.max) ->
              porNumero |> Map.tryFind numero |> Option.defaultValue [] ]

/// Lê todas as planilhas de um arquivo: o nome e as linhas de cada uma. Uma
/// célula vazia é lida como "".
let ler (zip: byte[]) : (string * string list list) list =
    let alvos =
        (lerXml zip "xl/_rels/workbook.xml.rels").Elements()
        |> Seq.map (fun r -> atributo (XName.Get "Id") r, atributo (XName.Get "Target") r)
        |> Map.ofSeq
    let textos =
        // Uma pasta de trabalho só com textos nas próprias células não tem este arquivo.
        if existeNoZip "xl/sharedStrings.xml" zip then
            lerXml zip "xl/sharedStrings.xml" |> filhos "si" |> List.map lerTexto |> Array.ofList
        else
            [||]
    lerXml zip "xl/workbook.xml"
    |> filhos "sheets"
    |> List.collect (filhos "sheet")
    |> List.map (fun planilha ->
        let alvo = alvos.[atributo (nsRelacao + "id") planilha]
        let caminho = Uri.UnescapeDataString(Uri(Uri "file:///xl/", alvo).AbsolutePath).TrimStart('/')
        atributo (XName.Get "name") planilha, lerLinhas textos (lerXml zip caminho))
