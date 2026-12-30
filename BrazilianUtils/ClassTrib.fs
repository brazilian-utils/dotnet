module BrazilianUtils.ClassTrib

open Helpers

type ClassTribInfo =
    { Code: string
      Cst: string
      Name: string
      Description: string }

let private tamanho = 6
let private tamanhoCst = 3
let private padrao = @"\A[0-9]{6}\z"
let private padraoCst = @"\A[0-9]{3}\z"

/// Tabela de Classificação Tributária do IBS e da CBS (cClassTrib), carregada
/// uma única vez a partir do recurso incorporado `class-trib.json`.
let private tabela =
    carregarTabela "class-trib.json" (fun item ->
        let codigo = item.GetProperty("code").GetString()
        { Code = codigo
          Cst = codigo.Substring(0, tamanhoCst)
          Name = item.GetProperty("name").GetString()
          Description = item.GetProperty("description").GetString() })

/// Consulta um código de classificação tributária do IBS e da CBS
/// (cClassTrib, 6 dígitos) na tabela oficial. Os 3 primeiros dígitos são o CST.
let Get (value: obj) : ClassTribInfo option =
    match lerCodigoParaConsulta tamanho padrao value with
    | None -> None
    | Some codigo ->
        match tabela.Value.TryGetValue(codigo) with
        | true, item -> Some item
        | false, _ -> None

/// Valida se um cClassTrib existe na tabela oficial e, quando `cst` é
/// informado, se pertence a esse CST.
///
/// Examples:
///     IsValid "200001" None = true
///     IsValid "200001" (Some "000") = false
let IsValid (value: obj) (cst: obj option) : bool =
    match Get value, cst with
    | None, _ -> false
    | Some _, None -> true
    | Some info, Some esperado -> lerCodigoParaConsulta tamanhoCst padraoCst esperado = Some info.Cst
