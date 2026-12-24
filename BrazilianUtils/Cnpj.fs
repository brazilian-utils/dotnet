module BrazilianUtils.Cnpj

open Helpers
open System
open System.Text

let private cnpjLength = 14
let private firstCheckDigitWeights = [ 5; 4; 3; 2; 9; 8; 7; 6; 5; 4; 3; 2 ]
let private secondCheckDigitWeights = [ 6; 5; 4; 3; 2; 9; 8; 7; 6; 5; 4; 3; 2 ]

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
    let checkDigitPos = 12
    let checkDigit = value.[checkDigitPos]
    validateCheckDigit value firstCheckDigitWeights checkDigit

let private isValidSecondCheckDigit (value : int list) =
    let checkDigitPos = 13
    let checkDigit = value.[checkDigitPos]
    validateCheckDigit value secondCheckDigitWeights checkDigit

let private hasCnpjLength = hasLength cnpjLength

// Alphanumeric CNPJ support (Instrução Normativa RFB nº 2.119)
// Converts character to CNPJ value: ASCII code - 48
// Numbers 0-9 map to 0-9, letters A-Z map to 17-42
let private charToCnpjValue (c : char) =
    int (Char.ToUpper c) - 48

let private isValidCnpjChar (c : char) =
    Char.IsDigit c || (Char.ToUpper c >= 'A' && Char.ToUpper c <= 'Z')

let private onlyAlphanumeric (value : string) =
    value
    |> String.filter isValidCnpjChar

let private stringToCnpjValues (value : string) =
    value
    |> onlyAlphanumeric
    |> Seq.map charToCnpjValue
    |> Seq.toList

let private isNotRepdigitCnpj (value : int list) =
    value
    |> Seq.forall (fun elem -> elem = value.[0])
    |> not

//  Visible members
let IsValid cnpj =
    let clearValue = stringToCnpjValues cnpj
    [ hasValue; hasCnpjLength; isNotRepdigitCnpj; isValidFirstCheckDigit; isValidSecondCheckDigit ]
    |> List.forall (fun validator -> validator clearValue)

let Format cnpj =
    let clearValue = onlyAlphanumeric cnpj
    let sb = StringBuilder(clearValue)
    if sb.Length >= 2 then sb.Insert(2, ".") |> ignore
    if sb.Length >= 6 then sb.Insert(6, ".") |> ignore
    if sb.Length >= 10 then sb.Insert(10, "/") |> ignore
    if sb.Length >= 15 then sb.Insert(15, "-") |> ignore
    sb.ToString()

let Generate () =
    let baseCnpj = generateRandomNumbers (cnpjLength - 2)
    let firstCheckDigit = calculateDigit firstCheckDigitWeights baseCnpj
    let secondCheckDigit = calculateDigit secondCheckDigitWeights (baseCnpj@[firstCheckDigit])
    baseCnpj @ [firstCheckDigit] @ [secondCheckDigit]
    |> List.map (fun x -> x.ToString())
    |> String.concat ""

/// Remove os símbolos de formatação (mantém o restante).
///
/// Examples:
///     RemoveSymbols "10.799.163/9892-71" = "10799163989271"
let RemoveSymbols (cnpj: string) : string =
    cnpj.Replace(".", "").Replace("/", "").Replace("-", "")

/// Remove a formatação do CNPJ e mantém apenas dígitos, limitado a 14 caracteres.
///
/// Examples:
///     Parse "46.843.485/0001-86" = "46843485000186"
let Parse (value: string) : string =
    let apenasDigitos = OnlyNumbers value
    if apenasDigitos.Length > 14 then apenasDigitos.Substring(0, 14) else apenasDigitos

let GenerateAlphanumeric () =
    let rnd = Random()
    let chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ"
    let generateAlphanumericChar () = chars.[rnd.Next(chars.Length)]
    let baseCnpj = List.init (cnpjLength - 2) (fun _ -> generateAlphanumericChar())
    let baseCnpjValues = baseCnpj |> List.map charToCnpjValue
    let firstCheckDigit = calculateDigit firstCheckDigitWeights baseCnpjValues
    let secondCheckDigit = calculateDigit secondCheckDigitWeights (baseCnpjValues@[firstCheckDigit])
    (baseCnpj |> List.map string |> String.concat "") + firstCheckDigit.ToString() + secondCheckDigit.ToString()

/// Partes de um CNPJ.
type CnpjInfo =
    { Root: string
      Branch: string
      CheckDigits: string
      IsInitialHeadquarters: bool }

/// Separa um CNPJ em raiz (8 caracteres), ordem do estabelecimento (4) e
/// dígitos verificadores. `IsInitialHeadquarters` indica a ordem `0001`, dada à
/// matriz na inscrição; a matriz pode ter mudado depois.
///
/// `version` 2 aceita também o CNPJ alfanumérico; por padrão (1), somente o
/// numérico. Devolve None quando o CNPJ é inválido ou traz caracteres fora da
/// máscara.
///
/// Examples:
///     (GetInfo "12.345.678/0001-95" None).Value.Root = "12345678"
///     (GetInfo "12.ABC.345/01DE-35" (Some 2)).Value.Branch = "01DE"
let GetInfo (value: string) (version: int option) : CnpjInfo option =
    let c = if version = Some 2 then "[0-9A-Za-z]" else "[0-9]"
    let s = @"[\s.\-/]*"
    let padrao = $@"\A{c}{{2}}{s}{c}{{3}}{s}{c}{{3}}{s}{c}{{4}}{s}[0-9]{{2}}\z"
    if isNull value
       || not (System.Text.RegularExpressions.Regex.IsMatch(value.Trim(), padrao))
       || not (IsValid value) then
        None
    else
        let cnpj = (onlyAlphanumeric value).ToUpperInvariant()
        let ordem = cnpj.Substring(8, 4)
        Some
            { Root = cnpj.Substring(0, 8)
              Branch = ordem
              CheckDigits = cnpj.Substring(12)
              IsInitialHeadquarters = (ordem = "0001") }
