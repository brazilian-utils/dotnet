module BrazilianUtils.Nbs

open Helpers

type NbsInfo =
    { Code: string
      Description: string }

let private tamanho = 9
let private padrao = @"\A[0-9][\s.\-/]*[0-9]{4}[\s.\-/]*[0-9]{2}[\s.\-/]*[0-9]{2}\z"

/// Tabela NBS 2.0 (Nomenclatura Brasileira de Serviços, códigos completos de 9
/// dígitos), carregada uma única vez a partir do recurso incorporado `nbs.json`.
let private tabela =
    carregarTabela "nbs.json" (fun item ->
        { Code = item.GetProperty("code").GetString()
          Description = item.GetProperty("description").GetString() })

/// Consulta um código NBS na tabela oficial NBS 2.0. Nenhum código NBS começa
/// com zero, então nada é preenchido: os 9 dígitos precisam estar escritos.
let Get (value: obj) : NbsInfo option =
    match lerCodigoParaConsulta 1 padrao value with
    | None -> None
    | Some codigo ->
        match tabela.Value.TryGetValue(codigo) with
        | true, item -> Some item
        | false, _ -> None

/// Valida se um código NBS existe na tabela oficial NBS 2.0.
let IsValid (value: obj) : bool = Get value |> Option.isSome

/// Formata um código NBS no padrão `N.NNNN.NN.NN`, aplicando a máscara até onde
/// os dígitos alcançarem. Não valida o código (use `IsValid`). `pad` preenche
/// com zeros à esquerda até 9 dígitos.
///
/// Examples:
///     Format "101011100" None = "1.0101.11.00"
let Format (value: obj) (pad: bool option) : string = formatarCodigo "0.0000.00.00" pad value

/// Remove a formatação do NBS e mantém apenas dígitos, limitado a 9 dígitos.
let Parse (value: obj) : string = digitosDoCodigo tamanho value
