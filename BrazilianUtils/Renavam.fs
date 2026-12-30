module BrazilianUtils.Renavam

open System
open Helpers

// CONSTANTS
let private renavamDvWeights = [| 2; 3; 4; 5; 6; 7; 8; 9; 2; 3 |]

// PRIVATE FUNCTIONS
// =================

/// Validate the format of a RENAVAM string
let private validateRenavamFormat (renavam: string) : bool =
    if String.IsNullOrEmpty(renavam) then
        false
    elif renavam.Length <> 11 then
        false
    elif not (renavam |> Seq.forall Char.IsDigit) then
        false
    elif renavam |> Seq.distinct |> Seq.length = 1 then
        // All digits are the same (e.g., "11111111111")
        false
    else
        true

/// Sum the weighted digits of a RENAVAM
let private sumWeightedDigits (renavam: string) : int =
    let baseDigits = 
        renavam.Substring(0, 10)
        |> Seq.rev
        |> Seq.map (fun c -> int c - int '0')
        |> Seq.toArray
    
    Array.zip baseDigits renavamDvWeights
    |> Array.map (fun (digit, weight) -> digit * weight)
    |> Array.sum

/// Calculate the verification digit for a RENAVAM
let private calculateRenavamDv (renavam: string) : int =
    let weightedSum = sumWeightedDigits renavam
    let dv = 11 - (weightedSum % 11)
    if dv >= 10 then 0 else dv

// PUBLIC FUNCTIONS
// ================

/// Verifica se um RENAVAM é válido: 9 ou 11 dígitos, escritos juntos ou
/// separados por espaço, `.`, `-` ou `/`, e o dígito verificador correto. O de 9
/// dígitos é o formato antigo, completado com zeros à esquerda.
///
/// Examples:
///     IsValid "86769597308" = true
///     IsValid "8676959730-8" = true
let IsValid (value: obj) : bool =
    let digitos = lerCodigo value |> removerSeparadores
    if digitos.Length <> 9 && digitos.Length <> 11 then
        false
    else
        let renavam = digitos.PadLeft(11, '0')
        renavam |> Seq.forall Char.IsAsciiDigit
        && renavam |> Seq.exists ((<>) renavam.[0])
        && calculateRenavamDv renavam = charToInt renavam.[10]

/// Validates the Brazilian vehicle registration number (RENAVAM).
///
/// This function takes a RENAVAM string and checks if it is valid.
/// A valid RENAVAM consists of exactly 11 digits, with the last digit as
/// a verification digit calculated from the previous 10 digits.
///
/// Examples:
///     isValidRenavam "86769597308" = true
///     isValidRenavam "12345678901" = false
///     isValidRenavam "1234567890a" = false
///     isValidRenavam "12345678 901" = false
///     isValidRenavam "12345678" = false
///     isValidRenavam "" = false
[<System.Obsolete("Use `IsValid`.")>]
let isValidRenavam (renavam: string) : bool =
    if not (validateRenavamFormat renavam) then
        false
    else
        let expectedDv = calculateRenavamDv renavam
        let actualDv = int renavam.[10] - int '0'
        expectedDv = actualDv

/// Gera um RENAVAM aleatório e válido (11 dígitos, sem formatação),
/// construído para satisfazer `IsValid` por construção.
let Generate () : string =
    let random = Random()
    let rec gerarBase () =
        let baseDigitos = List.init 10 (fun _ -> random.Next(0, 10))
        if baseDigitos |> List.distinct |> List.length = 1 then gerarBase () else baseDigitos

    let baseTexto = gerarBase () |> List.map string |> String.concat ""
    let dv = calculateRenavamDv (baseTexto + "0")
    baseTexto + string dv
