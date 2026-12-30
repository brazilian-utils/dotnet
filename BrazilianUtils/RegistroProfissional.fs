module BrazilianUtils.RegistroProfissional

open System.Text.RegularExpressions
open Helpers

/// Parâmetros para a validação estrutural de um registro/inscrição
/// profissional (OAB, CRM, CRO, CRP ou CRC).
type IsValidRegistroProfissionalParams =
    { Value: string
      Council: string
      State: string option }

/// Expressão de cada conselho, aplicada ao registro sem separadores e em
/// maiúsculas.
let private formatos =
    let numeroEUf = "(?<numero>[0-9]{4,6})(?<uf>[A-Z]{2})"
    [ "OAB", numeroEUf
      "CRM", numeroEUf
      "CRO", "(?:[0-9]{3,6}(?<uf>[A-Z]{2})|CRO(?<ufDoConselho>[A-Z]{2})(?<categoria>[A-Z]{1,3})?[0-9]{3,6}(?<sufixo>IS|R)?)"
      "CRP", "(?<regiao>[0-9]{2})[0-9]{4,6}"
      "CRC", "(?<uf>[A-Z]{2})[0-9]{6}[OP][0-9](?:[TS](?<ufDestino>[A-Z]{2}))?" ]
    |> List.map (fun (conselho, formato) -> conselho, Regex($@"\A{formato}\z"))
    |> Map.ofList

/// Categorias do CRO e os sufixos que cada uma aceita: `IS` (inscrição
/// secundária) e `R` (remida).
let private categoriasDoCro =
    Map.ofList
        [ "", [ "IS"; "R" ]
          "TPD", [ "IS"; "R" ]
          "TSB", [ "IS" ]
          "ASB", [ "IS" ]
          "APD", [ "IS" ]
          "CLM", []
          "CLF", []
          "LPM", []
          "LPF", []
          "PV", []
          "T", [] ]

/// Verifica apenas a estrutura de um número de registro profissional
/// (quantidade de dígitos e UF), nunca um dígito verificador. Espaço, `.`, `-` e
/// `/` são aceitos em qualquer posição.
///
/// - OAB e CRM: 4 a 6 dígitos e a UF (`123456/SP`).
/// - CRO: 3 a 6 dígitos e a UF (`12345/SP`), ou `CRO-SP 12345`, com a categoria
///   (`CRO-SP-TPD 1234`) e o sufixo `IS` ou `R` quando houver.
/// - CRP: código regional de 2 dígitos (01 a 24) e 4 a 6 dígitos
///   (`06/12345`); o estado esperado é ignorado.
/// - CRC: UF, 6 dígitos, tipo de inscrição (`O` ou `P`) e um dígito
///   (`SP-123456/O-3`), opcionalmente seguido de uma transferência
///   (`T-MG` ou `S-MG`); o estado esperado deve casar com a UF de origem.
let IsValid (parametros: IsValidRegistroProfissionalParams) : bool =
    let valor = if isNull parametros.Value then "" else parametros.Value
    let encontrado =
        if Regex.IsMatch(valor, @"\A[0-9A-Za-z\s.\-/]+\z") then
            Option.ofObj parametros.Council
            |> Option.bind (fun conselho -> Map.tryFind conselho formatos)
            |> Option.map (fun formato -> formato.Match(apenasAlfanumericos valor))
        else
            None

    match encontrado with
    | Some registro when registro.Success ->
        let grupo (nome: string) =
            if registro.Groups.[nome].Success then Some registro.Groups.[nome].Value else None
        let regiaoValida = grupo "regiao" |> Option.forall (fun r -> int r >= 1 && int r <= 24)
        let categoriaValida =
            (grupo "ufDoConselho").IsNone
            || (match Map.tryFind (defaultArg (grupo "categoria") "") categoriasDoCro with
                | None -> false
                | Some sufixos -> grupo "sufixo" |> Option.forall (fun s -> List.contains s sufixos))
        let ufValida =
            match grupo "uf" |> Option.orElse (grupo "ufDoConselho"), parametros.State with
            | None, _ -> true
            | Some uf, Some estado when not (System.String.IsNullOrEmpty estado) ->
                siglasDosEstados.Contains uf && estado.Trim().ToUpperInvariant() = uf
            | Some uf, _ -> siglasDosEstados.Contains uf
        regiaoValida
        && categoriaValida
        && grupo "ufDestino" |> Option.forall siglasDosEstados.Contains
        && ufValida
    | _ -> false
