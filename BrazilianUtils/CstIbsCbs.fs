module BrazilianUtils.CstIbsCbs

open System.Text.Json
open Helpers

type CstIbsCbsInfo =
    { Code: string
      Description: string }

let private tamanho = 3
let private padrao = @"\A[0-9]{3}\z"

/// CST do IBS e da CBS, da Tabela de Classificação Tributária do IBS e CBS do
/// Portal Nacional da NF-e, carregados uma única vez a partir do recurso
/// incorporado `cst-ibs-cbs.json`.
let private tabela =
    lazy (
        use documento = JsonDocument.Parse(lerRecursoEmbutido "cst-ibs-cbs.json")
        documento.RootElement.GetProperty("data").EnumerateArray()
        |> Seq.map (fun item -> item.GetProperty("code").GetString(), item.GetProperty("description").GetString())
        |> Map.ofSeq
    )

/// Consulta um CST do IBS e da CBS (3 dígitos) na tabela oficial.
///
/// Examples:
///     Get 410 = Some { Code = "410"; Description = "Imunidade e não incidência" }
let Get (value: obj) : CstIbsCbsInfo option =
    lerCodigoParaConsulta tamanho padrao value
    |> Option.bind (fun codigo ->
        tabela.Value
        |> Map.tryFind codigo
        |> Option.map (fun descricao -> { Code = codigo; Description = descricao }))

/// Valida se um CST do IBS e da CBS existe na tabela oficial.
let IsValid (value: obj) : bool = Get value |> Option.isSome
