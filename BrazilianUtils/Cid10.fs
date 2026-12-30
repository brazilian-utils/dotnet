module BrazilianUtils.Cid10

open System
open System.Text.Json
open System.Text.RegularExpressions
open Helpers

type Cid10Info =
    { Code: string
      Description: string }

let private tamanho = 4
let private padrao = @"\A[A-Z][0-9]{2}(\.?[0-9])?\z"

/// Tabela CID-10 do DATASUS (categorias de 3 caracteres e subcategorias de 4),
/// carregada uma única vez a partir do recurso incorporado `cid10.json`.
let private tabela : Lazy<System.Collections.Generic.Dictionary<string, string>> =
    lazy (
        let json = lerRecursoEmbutido "cid10.json"
        use documento = JsonDocument.Parse(json)
        let dicionario = System.Collections.Generic.Dictionary<string, string>()
        for item in documento.RootElement.GetProperty("data").EnumerateArray() do
            dicionario.[item.GetProperty("code").GetString()] <- item.GetProperty("description").GetString()
        dicionario
    )

/// Consulta um código da CID-10 (categoria `A00` ou subcategoria `A00.0`, com
/// ou sem o ponto, em maiúsculas ou minúsculas) na tabela do DATASUS.
///
/// Examples:
///     Get "F32.2" = Some { Code = "F322"; Description = "Episódio depressivo grave sem sintomas psicóticos" }
let Get (value: string) : Cid10Info option =
    if String.IsNullOrWhiteSpace value then
        None
    else
        let texto = value.Trim().ToUpperInvariant()
        if not (Regex.IsMatch(texto, padrao)) then
            None
        else
            let codigo = texto.Replace(".", "")
            match tabela.Value.TryGetValue(codigo) with
            | true, descricao -> Some { Code = codigo; Description = descricao }
            | false, _ -> None

/// Valida se um código existe na tabela CID-10 do DATASUS.
let IsValid (value: string) : bool = Get value |> Option.isSome

/// Remove a formatação do código CID-10: mantém letras e dígitos, em
/// maiúsculas, limitado a 4 caracteres.
///
/// Examples:
///     Parse "f32.2" = "F322"
let Parse (value: string) : string =
    if isNull value then
        ""
    else
        let codigo = (value |> String.filter Char.IsAsciiLetterOrDigit).ToUpperInvariant()
        if codigo.Length > tamanho then codigo.Substring(0, tamanho) else codigo

/// Formata um código CID-10 no padrão `A00.0`; o ponto só é escrito quando há a
/// subcategoria. Não valida o código (use `IsValid`).
///
/// Examples:
///     Format "f322" = "F32.2"
let Format (value: string) : string =
    let codigo = Parse value
    if codigo.Length > 3 then codigo.Insert(3, ".") else codigo
