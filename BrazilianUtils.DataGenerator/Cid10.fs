/// CID-10 em português (DATASUS).
module BrazilianUtils.DataGenerator.Cid10

open System
open System.Security.Cryptography
open System.Text.Json.Nodes
open System.Text.RegularExpressions
open Common

/// O DATASUS só atende este endereço por HTTP, sem TLS, então o conteúdo
/// precisa ter o SHA-256 revisado.
let private url = "http://www2.datasus.gov.br/cid10/V2008/downloads/CID10CSV.zip"

let private sha256 = "84f23809275575f751255048064bbb244b0de33fd5987ab98df0f98e5f5d2c95"

/// Códigos abertos pela OMS depois da V2008, entre eles os da covid-19, como
/// estão na tabela `CID10.DBF` do SIM (Sistema de Informações sobre Mortalidade).
let private acrescimosDoSim =
    [ "U07", "Uso emergencial do U07"
      "U070", "Doença por cigarro eletrônico"
      "U071", "Infecção pelo novo Coronavírus (COVID-19)"
      "U072", "COVID-19, vírus não identificado" ]

/// Lê o código e a coluna `DESCRICAO` de um dos CSVs. Eles não usam aspas para
/// delimitar campos: uma aspa em uma descrição faz parte do texto.
let ler (colunaDoCodigo: string) (csv: string) : (string * string) list =
    match csv.Split('\n') |> Array.map (fun linha -> linha.TrimEnd('\r').Split(';')) |> List.ofArray with
    | cabecalho :: linhas when Array.contains colunaDoCodigo cabecalho && Array.contains "DESCRICAO" cabecalho ->
        let codigo = Array.IndexOf(cabecalho, colunaDoCodigo)
        let descricao = Array.IndexOf(cabecalho, "DESCRICAO")
        linhas
        |> List.choose (fun campos ->
            let obter indice = campos |> Array.tryItem indice |> Option.defaultValue "" |> fun texto -> texto.Trim()
            if Regex.IsMatch(obter codigo, @"\A[A-Z][0-9]{2}[0-9]?\z") && obter descricao <> "" then
                Some (obter codigo, obter descricao)
            else
                None)
    | _ -> failwithf "O cabeçalho do CSV da CID-10 não tem as colunas %s e DESCRICAO" colunaDoCodigo

let montar (categorias: string) (subcategorias: string) : Tabela =
    let criarItens = List.map (fun (codigo, descricao) -> criarItem [ "code", codigo; "description", descricao ])
    // Uma categoria sem subcategoria está nos dois arquivos.
    let itens = criarItens (ler "CAT" categorias @ ler "SUBCAT" subcategorias) |> manterUltimo
    { Arquivo = "cid10.json"
      Fontes = [ url; "ftp://ftp.datasus.gov.br/dissemin/publicos/SIM/CID10/TABELAS/CID10.DBF (U07 codes)" ]
      Nota = "CID-10 V2008, 3-character categories and 4-character subcategories, as published by DATASUS."
      Minimo = 14000
      Extras = []
      Itens = itens @ criarItens acrescimosDoSim }

let gerar () : Tabela =
    let zip = baixar url
    let resumo = Convert.ToHexString(SHA256.HashData zip).ToLowerInvariant()
    if resumo <> sha256 then failwithf "CID10CSV.zip tem o SHA-256 %s, que não foi revisado" resumo
    let lerCsvDoZip nome = lerArquivoDoZip nome zip |> lerLatin1
    montar (lerCsvDoZip "CID-10-CATEGORIAS.CSV") (lerCsvDoZip "CID-10-SUBCATEGORIAS.CSV")
