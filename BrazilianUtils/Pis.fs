module BrazilianUtils.Pis

open System
open Helpers

#nowarn "44" // `formatPis` usa `isValid`, também obsoleta

// CONSTANTS
let private weights = [| 3; 2; 9; 8; 7; 6; 5; 4; 3; 2 |]

// PRIVATE FUNCTIONS
// =================

/// Calculate the checksum digit of the given `basePis` string.
let private checksum (basePis: string) : int =
    let pisDigits = basePis |> Seq.map (fun c -> int c - int '0') |> Seq.toArray
    let pisSum = 
        Array.zip pisDigits weights
        |> Array.map (fun (digit, weight) -> digit * weight)
        |> Array.sum
    
    let checkDigit = 11 - (pisSum % 11)
    
    if checkDigit = 10 || checkDigit = 11 then 0 else checkDigit

// FORMATTING
// ==========

let private tamanho = 11

/// Verifica se um PIS é válido: 11 dígitos, com ou sem máscara, e o dígito
/// verificador correto.
///
/// Examples:
///     IsValid "120.56874.10-7" = true
///     IsValid "12056874108" = false
let IsValid (value: string) : bool =
    if isNull value || value |> Seq.exists (fun c -> not (Char.IsAsciiDigit c || Char.IsWhiteSpace c || "().,*/-".Contains c)) then
        false
    else
        let pis = apenasDigitos value
        pis.Length = tamanho
        && pis |> Seq.exists ((<>) pis.[0])
        && checksum (pis.Substring(0, 10)) = charToInt pis.[10]

/// Formata um PIS no padrão `000.00000.00-0`, aplicando a máscara até onde os
/// dígitos alcançarem. Aceita texto ou número inteiro e não valida (use
/// `IsValid`). `pad` preenche com zeros à esquerda e `obfuscate` esconde parte
/// dos dígitos (`***.00000.00-*`).
///
/// Examples:
///     FormatWithOptions "12056874107" None (Some true) = "***.56874.10-*"
let FormatWithOptions (value: obj) (pad: bool option) (obfuscate: bool option) : string =
    let mascara = if obfuscate = Some true then "***.00000.00-*" else "000.00000.00-0"
    formatarCodigo mascara pad value

/// Formata um PIS no padrão `000.00000.00-0`, aplicando a máscara até onde os
/// dígitos alcançarem. Não valida (use `IsValid`).
///
/// Examples:
///     Format "12056874107" = "120.56874.10-7"
let Format (value: obj) : string = FormatWithOptions value None None

/// Remove a formatação do PIS e mantém apenas dígitos, limitado a 11 dígitos.
///
/// Examples:
///     Parse "120.56874.10-7" = "12056874107"
let Parse (value: obj) : string = digitosDoCodigo tamanho value

/// Gera um PIS aleatório e válido (11 dígitos, sem formatação).
let Generate () : string =
    let rec sortearBase () =
        let basePis = sortearDigitos 10
        if basePis |> Seq.forall ((=) basePis.[0]) then sortearBase () else basePis

    let basePis = sortearBase ()
    basePis + string (checksum basePis)

/// Remove formatting symbols from a PIS.
///
/// This function takes a PIS (Programa de Integração Social) string with
/// formatting symbols and returns a cleaned version with no symbols.
///
/// Examples:
///     removeSymbols "123.456.789-09" = "12345678909"
///     removeSymbols "98765432100" = "98765432100"
let removeSymbols (pis: string) : string =
    pis.Replace(".", "").Replace("-", "")

// OPERATIONS
// ==========

/// Returns whether or not the verifying checksum digit of the
/// given `PIS` match its base number.
///
/// Examples:
///     isValid "82178537464" = true
///     isValid "55550207753" = true
[<System.Obsolete("Use `IsValid`.")>]
let isValid (pis: string) : bool =
    if String.IsNullOrEmpty(pis) then
        false
    elif pis.Length <> 11 then
        false
    elif not (pis |> Seq.forall Char.IsDigit) then
        false
    elif pis |> Seq.distinct |> Seq.length = 1 then
        // Todos os dígitos iguais (ex.: "00000000000") é sempre inválido
        false
    else
        let calculatedChecksum = checksum (pis.Substring(0, 10))
        let lastDigit = int pis.[10] - int '0'
        calculatedChecksum = lastDigit

/// Format a valid PIS (Programa de Integração Social) string with
/// standard visual aid symbols.
///
/// This function takes a valid numbers-only PIS string as input
/// and adds standard formatting visual aid symbols for display.
///
/// Examples:
///     formatPis "12345678909" = Some "123.45678.90-9"
///     formatPis "98765432100" = Some "987.65432.10-0"
[<System.Obsolete("Use `Format`.")>]
let formatPis (pis: string) : string option =
    if not (isValid pis) then
        None
    else
        Some (sprintf "%s.%s.%s-%s" 
            (pis.Substring(0, 3))
            (pis.Substring(3, 5))
            (pis.Substring(8, 2))
            (pis.Substring(10, 1)))

/// Generate a random valid Brazilian PIS number.
///
/// This function generates a random PIS number with the following characteristics:
/// - It has 11 digits
/// - It passes the weight calculation check
///
/// Examples:
///     generate() = "12345678909"
///     generate() = "98765432100"
/// Remove a formatação do PIS e mantém apenas dígitos, limitado a 11 dígitos.
///
/// Examples:
///     parse "123.45678.90-1" = "12345678901"
[<System.Obsolete("Use `Parse`.")>]
let parse (value: string) : string =
    let apenasDigitos = value |> Seq.filter Char.IsDigit |> Seq.toArray |> String
    if apenasDigitos.Length > 11 then apenasDigitos.Substring(0, 11) else apenasDigitos

[<System.Obsolete("Use `Generate`.")>]
let generate () : string =
    let random = Random()
    let baseNumber =
        List.init 10 (fun _ -> random.Next(0, 10))
        |> List.map string
        |> String.concat ""
    let checksumDigit = checksum baseNumber

    baseNumber + checksumDigit.ToString()
