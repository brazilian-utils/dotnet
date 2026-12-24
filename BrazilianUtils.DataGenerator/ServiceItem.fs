/// Lista de serviços da Lei Complementar 116/2003, do Anexo B do Sistema
/// Nacional NFS-e.
module BrazilianUtils.DataGenerator.ServiceItem

open System
open System.Net
open System.Text.Json.Nodes
open System.Text.RegularExpressions
open Common

let private pagina = "https://www.gov.br/nfse/pt-br/biblioteca/documentacao-tecnica/documentacao-atual"
let private planilha = "LISTA.SERV.NAC."

let private cabecalhoEsperado =
    [ "CÓDIGO DE TRIBUTAÇÃO NACIONAL"; "ITEM"; "SUBITEM"; "DESDOBRO NACIONAL"; "DESCRIÇÃO" ]

/// O item 99 é um acréscimo da lista nacional: a lista da lei termina no 40.
let private ultimoItemDaLei = 40

/// Endereço do Anexo B. O nome do arquivo tem a versão e a data, então é lido
/// da página de documentação.
let lerEndereco (html: string) : string =
    let m = Regex.Match(html, @"href=""([^""]*anexo_b-nbs2-lista_servico_nacional[^""]*\.xlsx)""", RegexOptions.IgnoreCase)
    if not m.Success then failwith "A página da NFS-e não tem mais o link do Anexo B"
    Uri(Uri pagina, WebUtility.HtmlDecode m.Groups.[1].Value).AbsoluteUri

/// Lê os subitens da lei. A planilha tem também os itens (`SUBITEM` 0) e os
/// desdobramentos nacionais de cada subitem, que ficam de fora.
let ler (linhas: string list list) : JsonObject list =
    match linhas with
    | cabecalho :: linhas when cabecalho |> List.map normalizarEspacos = cabecalhoEsperado ->
        linhas
        |> List.choose (fun campos ->
            match campos with
            | _ :: item :: subitem :: desdobro :: descricao :: _ when
                Regex.IsMatch(item, @"\A[0-9]{1,2}\z")
                && Regex.IsMatch(subitem, @"\A[0-9]{1,2}\z")
                && int item <= ultimoItemDaLei
                && int subitem > 0
                && desdobro.Trim('0') = ""
                && desdobro <> ""
                && descricao.Trim() <> "" ->
                let codigo = item.PadLeft(2, '0') + subitem.PadLeft(2, '0')
                Some (criarItem [ "code", codigo; "description", normalizarEspacos descricao ])
            | _ -> None)
    | _ -> failwithf "O cabeçalho da planilha %s mudou" planilha

let montar (xlsx: byte[]) : Tabela =
    match Xlsx.ler xlsx |> List.tryFind (fun (nome, _) -> nome = planilha) with
    | None -> failwithf "O Anexo B não tem a planilha %s" planilha
    | Some (_, linhas) ->
        { Arquivo = "service-items.json"
          Fontes = [ pagina ]
          Nota =
            "Subitems in force of the service list annexed to the Lei Complementar 116/2003, from the ANEXO B workbook (LISTA.SERV.NAC.) of the Sistema Nacional NFS-e."
          Minimo = 190
          Extras = []
          Itens = manterUltimo (ler linhas) }

let gerar () : Tabela = baixar pagina |> lerUtf8 |> lerEndereco |> baixar |> montar
