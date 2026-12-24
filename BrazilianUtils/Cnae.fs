module BrazilianUtils.Cnae

open Helpers

type CnaeInfo =
    { Code: string
      Description: string }

let private tamanho = 7
let private padrao = @"\A[0-9]{4}[\s.\-/]*[0-9]{1}[\s.\-/]*[0-9]{2}\z"

/// Tabela oficial CNAE-Subclasses 2.3 (7 dígitos), carregada uma única vez a
/// partir do recurso incorporado `cnae.json`.
let private tabela =
    carregarTabela "cnae.json" (fun item -> item.GetProperty("description").GetString())

/// Formata um CNAE no padrão `0000-0/00`, aplicando a máscara até onde os
/// dígitos alcançarem. Aceita texto ou número inteiro e não valida (use
/// `IsValid`). `pad` preenche com zeros à esquerda.
///
/// Examples:
///     FormatWithOptions "111301" (Some true) = "0111-3/01"
let FormatWithOptions (value: obj) (pad: bool option) : string = formatarCodigo "0000-0/00" pad value

/// Formata um código CNAE no padrão `NNNN-N/NN`, aplicando a máscara até
/// onde os dígitos alcançarem. Não valida o código (use `IsValid`).
let Format (value: obj) : string = FormatWithOptions value None

/// Consulta um código CNAE na tabela oficial CNAE-Subclasses 2.3.
let Get (value: obj) : CnaeInfo option =
    lerCodigoParaConsulta tamanho padrao value
    |> Option.bind (fun codigo ->
        match tabela.Value.TryGetValue codigo with
        | true, descricao -> Some { Code = codigo; Description = descricao }
        | false, _ -> None)

/// Valida se um código CNAE existe na tabela oficial CNAE-Subclasses 2.3.
let IsValid (value: obj) : bool = Get value |> Option.isSome

/// Remove a formatação do CNAE e mantém apenas dígitos, limitado a 7 dígitos.
let Parse (value: obj) : string = digitosDoCodigo tamanho value
