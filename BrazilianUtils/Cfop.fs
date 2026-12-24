module BrazilianUtils.Cfop

open Helpers

type CfopInfo =
    { Code: string
      Description: string }

let private tamanho = 4
let private padrao = @"\A[0-9]{1}[\s.\-/]*[0-9]{3}\z"

/// Tabela oficial de CFOP operáveis (exclui cabeçalhos de grupo/subgrupo),
/// carregada uma única vez a partir do recurso incorporado `cfop.json`.
let private tabela =
    carregarTabela "cfop.json" (fun item -> item.GetProperty("description").GetString())

/// Consulta um código CFOP na tabela oficial (Anexo II do Convênio SINIEF
/// s/nº 1970 em vigor).
let Get (value: obj) : CfopInfo option =
    lerCodigoParaConsulta tamanho padrao value
    |> Option.bind (fun codigo ->
        match tabela.Value.TryGetValue codigo with
        | true, descricao -> Some { Code = codigo; Description = descricao }
        | false, _ -> None)

/// Valida se um código CFOP existe na tabela oficial (cabeçalhos de
/// grupo/subgrupo não contam).
let IsValid (value: obj) : bool = Get value |> Option.isSome

/// Remove a formatação do CFOP e mantém apenas dígitos, limitado a 4
/// dígitos. Nada é preenchido com zero.
let Parse (value: obj) : string = digitosDoCodigo tamanho value

/// Formata um código CFOP no padrão `N.NNN`, aplicando a máscara até onde os
/// dígitos alcançarem. Não valida o código (use `IsValid`). `pad` preenche com
/// zeros à esquerda até 4 dígitos.
///
/// Examples:
///     Format "5102" None = "5.102"
///     Format 102 (Some true) = "0.102"
let Format (value: obj) (pad: bool option) : string = formatarCodigo "0.000" pad value
