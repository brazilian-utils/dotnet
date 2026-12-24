module BrazilianUtils.Cpf

open Helpers
open System.Text

let private cpfLength = 11
let private firstCheckDigitWeights = [ 10..-1..2 ]
let private secondCheckDigitWeights = [ 11..-1..2 ]

let private digitRule digit =
    match digit with
    | 0 | 1 -> 0
    | _ -> 11 - digit

let private calculateDigit weights value =
    value
    |> calculateModulus11 weights
    |> digitRule

let private validateCheckDigit value weights checkDigit =
    value
    |> calculateDigit weights
    |> ((=) checkDigit)

let private isValidFirstCheckDigit (value : int list) =
    let checkDigitPos = 9
    let checkDigit = value.[checkDigitPos]
    validateCheckDigit value firstCheckDigitWeights checkDigit

let private isValidSecondCheckDigit (value : int list) =
    let checkDigitPos = 10
    let checkDigit = value.[checkDigitPos]
    validateCheckDigit value secondCheckDigitWeights checkDigit

let private hasCpfLength = hasLength cpfLength

//  Visible members
let IsValid cpf =
    let cpf' = stringToIntList cpf
    [ hasValue; hasCpfLength; isNotRepdigit; isValidFirstCheckDigit; isValidSecondCheckDigit ]
    |> Seq.forall (fun validator -> validator cpf')

/// Formata um CPF no padrão `000.000.000-00`, aplicando a máscara até onde os
/// dígitos alcançarem. Aceita texto ou número inteiro e não valida (use
/// `IsValid`). `pad` preenche com zeros à esquerda e `obfuscate` esconde parte
/// dos dígitos (`***.000.000-**`).
///
/// Examples:
///     FormatWithOptions "12345678909" None (Some true) = "***.456.789-**"
let FormatWithOptions (value: obj) (pad: bool option) (obfuscate: bool option) : string =
    let mascara = if obfuscate = Some true then "***.000.000-**" else "000.000.000-00"
    formatarCodigo mascara pad value

let Format cpf =
    let clearValue = OnlyNumbers cpf
    let sb = StringBuilder(clearValue)
    if sb.Length >= 3 then sb.Insert(3, ".") |> ignore
    if sb.Length >= 7 then sb.Insert(7, ".") |> ignore
    if sb.Length >= 11 then sb.Insert(11, "-") |> ignore
    sb.ToString()

/// Remove os símbolos de formatação (mantém o restante).
///
/// Examples:
///     RemoveSymbols "831.595.621-31" = "83159562131"
let RemoveSymbols (cpf: string) : string =
    cpf.Replace(".", "").Replace("-", "")

/// Remove a formatação do CPF e mantém apenas dígitos, limitado a 11 dígitos.
///
/// Examples:
///     Parse "943.895.751-04" = "94389575104"
let Parse (value: string) : string =
    let apenasDigitos = OnlyNumbers value
    if apenasDigitos.Length > 11 then apenasDigitos.Substring(0, 11) else apenasDigitos

let Generate () =
    let baseCpf = generateRandomNumbers (cpfLength - 2)
    let firstCheckDigit = calculateDigit firstCheckDigitWeights baseCpf
    let secondCheckDigit = calculateDigit secondCheckDigitWeights (baseCpf@[firstCheckDigit])
    baseCpf @ [firstCheckDigit] @ [secondCheckDigit]
    |> List.map (fun x -> x.ToString())
    |> String.concat ""

let private regiaoFiscalPorEstado =
    Map.ofList
        [ "RS", "0"; "DF", "1"; "GO", "1"; "MT", "1"; "MS", "1"; "TO", "1"; "AC", "2"; "AP", "2"; "AM", "2"
          "PA", "2"; "RO", "2"; "RR", "2"; "CE", "3"; "MA", "3"; "PI", "3"; "AL", "4"; "PB", "4"; "PE", "4"
          "RN", "4"; "BA", "5"; "SE", "5"; "MG", "6"; "ES", "7"; "RJ", "7"; "SP", "8"; "PR", "9"; "SC", "9" ]

/// Gera um CPF aleatório e válido (11 dígitos, sem formatação). `state` fixa a
/// região fiscal (9º dígito) da UF; sem ela, ou com uma UF desconhecida, a
/// região é sorteada.
///
/// Examples:
///     GenerateWithOptions (Some "SP") // o 9º dígito é 8
let GenerateWithOptions (state: string option) : string =
    let regiao () =
        state
        |> Option.bind (fun uf -> if isNull uf then None else Map.tryFind (uf.Trim().ToUpperInvariant()) regiaoFiscalPorEstado)
        |> Option.defaultWith (fun () -> sortearDigitos 1)

    let rec sortearBase () =
        let baseCpf = stringToIntList (sortearDigitos 8 + regiao ())
        if isNotRepdigit baseCpf then baseCpf else sortearBase ()

    let baseCpf = sortearBase ()
    let primeiro = calculateDigit firstCheckDigitWeights baseCpf
    let segundo = calculateDigit secondCheckDigitWeights (baseCpf @ [ primeiro ])
    baseCpf @ [ primeiro; segundo ] |> List.map string |> String.concat ""

/// Dados que os dígitos de um CPF informam.
type CpfInfo =
    { Base: string
      FiscalRegion: string
      States: string list
      CheckDigits: string }

/// Estados de cada região fiscal da Receita Federal (o 9º dígito do CPF),
/// ordenados pelo nome.
let private estadosPorRegiaoFiscal =
    [| [ "RS" ]
       [ "DF"; "GO"; "MT"; "MS"; "TO" ]
       [ "AC"; "AP"; "AM"; "PA"; "RO"; "RR" ]
       [ "CE"; "MA"; "PI" ]
       [ "AL"; "PB"; "PE"; "RN" ]
       [ "BA"; "SE" ]
       [ "MG" ]
       [ "ES"; "RJ" ]
       [ "SP" ]
       [ "PR"; "SC" ] |]

/// Extrai os campos de um CPF: os 8 dígitos da base, a região fiscal em que ele
/// foi emitido (com os estados dela) e os dígitos verificadores. Devolve None
/// quando o CPF é inválido ou traz caracteres fora da máscara.
///
/// Examples:
///     (GetInfo "123.456.789-09").Value.States = [ "PR"; "SC" ]
let GetInfo (value: string) : CpfInfo option =
    let padrao = @"\A[0-9]{3}[\s.\-/]*[0-9]{3}[\s.\-/]*[0-9]{3}[\s.\-/]*[0-9]{2}\z"
    if isNull value
       || not (System.Text.RegularExpressions.Regex.IsMatch(value.Trim(), padrao))
       || not (IsValid value) then
        None
    else
        let digitos = OnlyNumbers value
        let regiao = digitos.Substring(8, 1)
        Some
            { Base = digitos.Substring(0, 8)
              FiscalRegion = regiao
              States = estadosPorRegiaoFiscal.[int regiao]
              CheckDigits = digitos.Substring(9) }
