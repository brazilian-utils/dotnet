module BrazilianUtils.CstIbsCbs

open Helpers

type CstIbsCbsInfo =
    { Code: string
      Description: string }

let private tamanho = 3
let private padrao = @"\A[0-9]{3}\z"

/// CST do IBS e da CBS, da Tabela de Classificação Tributária do IBS e CBS
/// publicada em 23/06/2026 (Informe Técnico 2025.002 v.1.60), no Portal
/// Nacional da NF-e.
let private tabela =
    [ "000", "Tributação integral"
      "010", "Tributação com alíquotas uniformes"
      "011", "Tributação com alíquotas uniformes reduzidas"
      "200", "Alíquota reduzida"
      "220", "Alíquota fixa"
      "221", "Alíquota fixa proporcional"
      "222", "Redução de base de cálculo"
      "400", "Isenção"
      "410", "Imunidade e não incidência"
      "510", "Diferimento"
      "515", "Diferimento com redução de alíquota"
      "550", "Suspensão"
      "620", "Tributação monofásica"
      "800", "Transferência de crédito"
      "810", "Ajuste de IBS na ZFM"
      "811", "Ajustes"
      "820", "Tributação em documento específico"
      "830", "Exclusão de base de cálculo" ]
    |> Map.ofList

/// Consulta um CST do IBS e da CBS (3 dígitos) na tabela oficial.
///
/// Examples:
///     Get 410 = Some { Code = "410"; Description = "Imunidade e não incidência" }
let Get (value: obj) : CstIbsCbsInfo option =
    lerCodigoParaConsulta tamanho padrao value
    |> Option.bind (fun codigo ->
        tabela
        |> Map.tryFind codigo
        |> Option.map (fun descricao -> { Code = codigo; Description = descricao }))

/// Valida se um CST do IBS e da CBS existe na tabela oficial.
let IsValid (value: obj) : bool = Get value |> Option.isSome
