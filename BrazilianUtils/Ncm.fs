module BrazilianUtils.Ncm

open System.Text.Json
open Helpers

let private tamanho = 8
let private padrao = @"\A[0-9]{4}[\s.\-/]*[0-9]{2}[\s.\-/]*[0-9]{2}\z"

/// Tabela oficial NCM (Nomenclatura Comum do Mercosul, nível 8 dígitos),
/// carregada uma única vez a partir do recurso incorporado `ncm.json`.
let private tabela : Lazy<System.Collections.Generic.HashSet<string>> =
    lazy (
        let json = lerRecursoEmbutido "ncm.json"
        use documento = JsonDocument.Parse(json)
        let conjunto = System.Collections.Generic.HashSet<string>()
        for item in documento.RootElement.GetProperty("data").EnumerateArray() do
            conjunto.Add(item.GetProperty("code").GetString()) |> ignore
        conjunto
    )

/// Formata um NCM no padrão `0000.00.00`, aplicando a máscara até onde os
/// dígitos alcançarem. Aceita texto ou número inteiro e não valida (use
/// `IsValid`). `pad` preenche com zeros à esquerda.
///
/// Examples:
///     FormatWithOptions "1012100" (Some true) = "0101.21.00"
let FormatWithOptions (value: obj) (pad: bool option) : string = formatarCodigo "0000.00.00" pad value

/// Formata um código NCM no padrão `NNNN.NN.NN`, aplicando a máscara até
/// onde os dígitos alcançarem. Não valida o código (use `IsValid`).
let Format (value: obj) : string = FormatWithOptions value None

/// Valida se um código NCM existe na tabela vigente publicada pelo Siscomex.
let IsValid (value: obj) : bool =
    lerCodigoParaConsulta tamanho padrao value |> Option.exists tabela.Value.Contains

/// Remove a formatação do NCM e mantém apenas dígitos, limitado a 8 dígitos.
let Parse (value: obj) : string = digitosDoCodigo tamanho value
