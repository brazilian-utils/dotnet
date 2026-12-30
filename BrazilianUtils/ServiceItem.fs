module BrazilianUtils.ServiceItem

open Helpers

type ServiceItemInfo =
    { Code: string
      Description: string }

let private tamanho = 4
let private padrao = @"\A[0-9]{1,2}[\s.\-/]*[0-9]{2}\z"

/// Subitens em vigor da lista de serviços anexa à Lei Complementar 116/2003,
/// carregados uma única vez a partir do recurso incorporado `service-items.json`.
let private tabela =
    carregarTabela "service-items.json" (fun item ->
        let codigo = item.GetProperty("code").GetString()
        // "0101" é escrito na lei como "1.01".
        { Code = codigo.Substring(0, 2).TrimStart('0') + "." + codigo.Substring(2)
          Description = item.GetProperty("description").GetString() })

/// Consulta um subitem da lista de serviços da Lei Complementar 116/2003. O
/// código é devolvido como a lei o escreve (`1.01`). Um item sem subitem
/// (`1`) ou um subitem vetado (`3.01`) devolve None.
///
/// Examples:
///     (Get "01.01").Value.Code = "1.01"
let Get (value: obj) : ServiceItemInfo option =
    match lerCodigoParaConsulta tamanho padrao value with
    | None -> None
    | Some codigo ->
        match tabela.Value.TryGetValue(codigo.PadLeft(tamanho, '0')) with
        | true, item -> Some item
        | false, _ -> None

/// Valida se um código é um subitem em vigor da lista de serviços da Lei
/// Complementar 116/2003.
let IsValid (value: obj) : bool = Get value |> Option.isSome
