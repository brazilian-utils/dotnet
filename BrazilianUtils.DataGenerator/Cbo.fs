/// Ocupações da CBO 2002 (Ministério do Trabalho e Emprego).
module BrazilianUtils.DataGenerator.Cbo

open System
open System.IO
open System.Security.Cryptography
open System.Text.RegularExpressions
open Common

/// "CBO2002 - Ocupacao.csv" do arquivo "Estrutura CBO (CSV)", de 10/07/2026. O
/// site só o entrega depois de um reCAPTCHA, então o arquivo fica no
/// repositório: uma versão nova é baixada à mão, revisada, e o SHA-256 dela
/// entra em `sha256`.
let private arquivo = "cbo2002-ocupacao.csv"

let private sha256 = "ad775f2f0b662cf1b702a9c610ed168a8dbf3a407fc67c81cc3b012e447f9893"

/// Lê as linhas `CODIGO;TITULO`.
let ler (csv: string) =
    match csv.Split('\n') |> Array.map (fun linha -> linha.Trim()) |> List.ofArray with
    | "CODIGO;TITULO" :: linhas ->
        linhas
        |> List.choose (fun linha ->
            let m = Regex.Match(linha, @"\A([0-9]{6})\s*;(.+)\z")
            if m.Success then
                Some (criarItem [ "code", m.Groups.[1].Value; "description", m.Groups.[2].Value.Trim() ])
            elif linha = "" then
                None
            else
                failwithf "Linha inesperada na tabela da CBO: %s" linha)
    | _ -> failwith "O cabeçalho da tabela da CBO mudou"

let montar (atuais: System.Text.Json.Nodes.JsonObject list) (csv: string) : Tabela =
    let daFonte = ler csv
    if daFonte.Length < 2600 then failwithf "A tabela da CBO tem só %d ocupações" daFonte.Length
    { Arquivo = "cbo.json"
      Fontes =
        [ "https://cbo.mte.gov.br/cbosite/pages/downloads.jsf (Estrutura CBO, CBO2002 - Ocupacao.csv dated 10/07/2026)"
          "https://github.com/datasets-br/cbo (data/lista_canonicos.csv) - a text extraction of the official CBO2002_LISTA.pdf, published by the Ministério do Trabalho e Emprego: the codes and titles that were already here." ]
      Nota =
        "Every 6-digit CBO 2002 \"ocupação\" with its official title. Only codes are added: a code the current table no longer lists stays, and existing titles are not changed."
      Minimo = 2700
      Extras = []
      Itens = acrescentar atuais daFonte }

let gerar () : Tabela =
    let conteudo = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Sources", arquivo))
    let resumo = Convert.ToHexString(SHA256.HashData conteudo).ToLowerInvariant()
    if resumo <> sha256 then failwithf "%s tem o SHA-256 %s, que não foi revisado" arquivo resumo
    montar (lerItensAtuais pastaDeDados.Value "cbo.json") (lerLatin1 conteudo)
