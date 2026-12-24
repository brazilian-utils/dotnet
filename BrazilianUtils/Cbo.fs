module BrazilianUtils.Cbo

open Helpers

type CboInfo =
    { Code: string
      Description: string }

let private tamanho = 6
let private padrao = @"\A[0-9]{4}[\s.\-/]*[0-9]{2}\z"

/// Tabela oficial CBO 2002 (6 dígitos), carregada uma única vez a partir do
/// recurso incorporado `cbo.json`.
let private tabela =
    carregarTabela "cbo.json" (fun item -> item.GetProperty("description").GetString())

/// Consulta um código CBO na tabela oficial CBO 2002.
let Get (value: obj) : CboInfo option =
    lerCodigoParaConsulta tamanho padrao value
    |> Option.bind (fun codigo ->
        match tabela.Value.TryGetValue codigo with
        | true, descricao -> Some { Code = codigo; Description = descricao }
        | false, _ -> None)

/// Valida se um código CBO existe na tabela oficial CBO 2002.
let IsValid (value: obj) : bool = Get value |> Option.isSome

/// Remove a formatação do CBO e mantém apenas dígitos, limitado a 6 dígitos.
/// Nada é preenchido com zeros: um zero à esquerda precisa estar escrito.
let Parse (value: obj) : string = digitosDoCodigo tamanho value

/// Formata um código CBO no padrão `NNNN-NN`, aplicando a máscara até onde os
/// dígitos alcançarem. Não valida o código (use `IsValid`). `pad` preenche com
/// zeros à esquerda até 6 dígitos.
///
/// Examples:
///     Format "212405" None = "2124-05"
///     Format 10205 (Some true) = "0102-05"
let Format (value: obj) (pad: bool option) : string = formatarCodigo "0000-00" pad value
