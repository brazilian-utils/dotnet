module BrazilianUtils.LicensePlate

open System
open System.Text.RegularExpressions
open Helpers

// FUNÇÕES PRIVADAS DE VALIDAÇÃO
// =============================

/// Verifica se uma string corresponde ao formato antigo de placa brasileira.
/// Padrão: 'LLLNNNN'
let private isValidOldFormat (licensePlate: string) : bool =
    if String.IsNullOrEmpty(licensePlate) then
        false
    else
        let semEspacos = licensePlate.Trim()
        let padrao = @"^[A-Za-z]{3}[0-9]{4}$"
        Regex.IsMatch(semEspacos, padrao)

/// Verifica se uma string corresponde ao formato Mercosul de placa brasileira.
/// Padrão: 'LLLNLNN'
let private isValidMercosul (licensePlate: string) : bool =
    if String.IsNullOrEmpty(licensePlate) then
        false
    else
        let maiusculo = licensePlate.Trim().ToUpper()
        let padrao = @"^[A-Z]{3}\d[A-Z]\d{2}$"
        Regex.IsMatch(maiusculo, padrao)

/// Remove hífen e espaços internos e converte para maiúsculo, para as
/// funções que toleram máscara (convertToMercosul e isValid, conforme o contrato).
let private normalizar (value: string) : string =
    if isNull value then ""
    else value.Replace("-", "").Replace(" ", "").Trim().ToUpper()

// FORMATAÇÃO
// ==========

let private formato = Regex($@"\A\s*[A-Za-z]{{3}}{separadores}[0-9A-Za-z]{{4}}\s*\z")

/// Formato de uma placa sem máscara e em maiúsculas.
let private lerFormato (placa: string) : string option =
    if Regex.IsMatch(placa, @"\A[A-Z]{3}[0-9]{4}\z") then Some "LLLNNNN"
    elif Regex.IsMatch(placa, @"\A[A-Z]{3}[0-9][A-Z][0-9]{2}\z") then Some "LLLNLNN"
    else None

/// Identifica o formato de uma placa: "LLLNNNN" (antiga) ou "LLLNLNN"
/// (Mercosul). Aceita um separador entre as letras e os números. Devolve None
/// quando a placa é inválida.
///
/// Examples:
///     GetFormat "ABC-1234" = Some "LLLNNNN"
///     GetFormat "ABC1D23" = Some "LLLNLNN"
let GetFormat (value: string) : string option =
    if isNull value || not (formato.IsMatch value) then None else lerFormato (apenasAlfanumericos value)

/// Verifica se uma placa é válida. `format` limita a um dos formatos, "LLLNNNN"
/// (antiga) ou "LLLNLNN" (Mercosul); sem ele, ou com outro valor, os dois valem.
///
/// Examples:
///     IsValidWithOptions "ABC-1234" (Some "LLLNLNN") = false
let IsValidWithOptions (value: string) (format: string option) : bool =
    match GetFormat value, format with
    | None, _ -> false
    | Some lido, Some ("LLLNNNN" | "LLLNLNN" as exigido) -> lido = exigido
    | Some _, _ -> true

/// Verifica se uma placa é válida, no formato antigo ou no Mercosul.
///
/// Examples:
///     IsValid "ABC-1234" = true
///     IsValid "ABC1D23" = true
let IsValid (value: string) : bool = IsValidWithOptions value None

/// Remove a formatação da placa, limitada a 7 letras e dígitos em maiúsculas.
///
/// Examples:
///     Parse "abc-1234" = "ABC1234"
let Parse (value: string) : string =
    if isNull value then "" else cortar 7 (apenasAlfanumericos value)

/// Formata uma placa: `ABC-1234` no formato antigo e `ABC1D23` no Mercosul.
/// Aceita uma placa incompleta e devolve "" quando ela não segue nenhum dos dois.
///
/// Examples:
///     Format "abc1234" = "ABC-1234"
///     Format "abc1d23" = "ABC1D23"
let Format (value: string) : string =
    let placa = Parse value
    let letras = cortar 3 placa
    let numeros = placa.Substring letras.Length
    if letras = "" || not (letras |> Seq.forall Char.IsAsciiLetter) then ""
    elif numeros = "" then placa
    elif numeros |> Seq.forall Char.IsAsciiDigit then letras + "-" + numeros
    elif Regex.IsMatch(numeros, @"\A[0-9][A-Z][0-9]{0,2}\z") then placa
    else ""

/// Converte uma placa antiga para o formato Mercosul, trocando o segundo número
/// pela letra correspondente. Devolve "" se a placa não for do formato antigo.
///
/// Examples:
///     ConvertToMercosul "ABC-1234" = "ABC1C34"
let ConvertToMercosul (value: string) : string =
    if GetFormat value <> Some "LLLNNNN" then
        ""
    else
        let placa = Parse value
        let letra = char (int 'A' + charToInt placa.[4])
        $"{placa.Substring(0, 4)}{letra}{placa.Substring 5}"

/// Gera uma placa aleatória e válida (7 caracteres, sem formatação) no formato
/// "LLLNNNN" (antiga) ou "LLLNLNN" (Mercosul), que é o padrão. A letra do meio de
/// uma placa Mercosul vai de K a Z, porque as de A a J são de placas convertidas.
let Generate (format: string option) : string =
    let sortearLetra primeira = char (Random.Shared.Next(int primeira, int 'Z' + 1))
    let letras = String.init 3 (fun _ -> string (sortearLetra 'A'))
    if format = Some "LLLNNNN" then
        letras + sortearDigitos 4
    else
        $"{letras}{sortearDigitos 1}{sortearLetra 'K'}{sortearDigitos 2}"

/// Converte uma placa no padrão antigo (LLLNNNN) para o formato Mercosul (LLLNLNN).
/// Aceita a máscara com hífen. Retorna uma string vazia quando a conversão não é
/// possível (placa já é Mercosul, é inválida, ou está vazia).
///
/// Examples:
///     convertToMercosul "ABC4567" = "ABC4F67"
///     convertToMercosul "ABC-1234" = "ABC1C34"
///     convertToMercosul "ABC4*67" = ""
[<System.Obsolete("Use `ConvertToMercosul`.")>]
let convertToMercosul (licensePlate: string) : string =
    if isNull licensePlate then
        ""
    else
        let semTraco = licensePlate.Replace("-", "")
        if not (isValidOldFormat semTraco) then
            ""
        else
            let letrasEDigitos = semTraco.Trim().ToUpper() |> Seq.toArray
            // Converte o 5º caractere (índice 4) de dígito para letra
            letrasEDigitos.[4] <- char (int 'A' + (int letrasEDigitos.[4] - int '0'))
            String(letrasEDigitos)

/// Formata uma placa no padrão correto.
/// Recebe uma placa em qualquer padrão (LLLNNNN ou LLLNLNN) e devolve a versão formatada.
///
/// Examples:
///     formatLicensePlate "ABC1234" = Some "ABC-1234"  // formato antigo (ganha hífen)
///     formatLicensePlate "abc1e34" = Some "ABC1E34"   // formato Mercosul
///     formatLicensePlate "ABC123" = None
[<System.Obsolete("Use `Format`.")>]
let formatLicensePlate (licensePlate: string) : string option =
    let maiusculo = licensePlate.ToUpper()

    if isValidOldFormat licensePlate then
        Some (maiusculo.Substring(0, 3) + "-" + maiusculo.Substring(3))
    elif isValidMercosul licensePlate then
        Some maiusculo
    else
        None

// OPERAÇÕES
// ==========

/// Remove o símbolo de hífen (-) de uma placa.
///
/// Examples:
///     removeSymbols "ABC-123" = "ABC123"
///     removeSymbols "abc123" = "abc123"
let removeSymbols (licensePlateNumber: string) : string =
    licensePlateNumber.Replace("-", "")

/// Devolve o formato de uma placa brasileira. 'LLLNNNN' para o padrão antigo e
/// 'LLLNLNN' para o Mercosul.
///
/// Examples:
///     getFormat "abc1234" = Some "LLLNNNN"
///     getFormat "abc1d23" = Some "LLLNLNN"
///     getFormat "ABCD123" = None
[<System.Obsolete("Use `GetFormat`.")>]
let getFormat (licensePlate: string) : string option =
    if isValidOldFormat licensePlate then
        Some "LLLNNNN"
    elif isValidMercosul licensePlate then
        Some "LLLNLNN"
    else
        None

/// Retorna se um número de placa brasileira é válido (formato antigo ou Mercosul).
/// Não verifica se a placa realmente existe.
///
/// Tolera a máscara com hífen ou espaço e ignora maiúsculas/minúsculas.
///
/// Args:
///     licensePlate: o número da placa a ser validado.
[<System.Obsolete("Use `IsValid`.")>]
let isValid (licensePlate: string) : bool =
    if String.IsNullOrEmpty licensePlate then
        false
    else
        let normalizado = normalizar licensePlate
        isValidOldFormat normalizado || isValidMercosul normalizado

/// Remove a formatação da placa e devolve apenas letras e dígitos maiúsculos,
/// limitado a 7 caracteres.
///
/// Examples:
///     parse "abc-1234" = "ABC1234"
///     parse "abc123456" = "ABC1234"
[<System.Obsolete("Use `Parse`.")>]
let parse (value: string) : string =
    if isNull value then
        ""
    else
        let apenasAlfanumerico =
            value.ToUpper()
            |> String.filter Char.IsLetterOrDigit
        if apenasAlfanumerico.Length > 7 then apenasAlfanumerico.Substring(0, 7) else apenasAlfanumerico

/// Gera uma placa válida no formato informado. Caso nenhum formato seja informado,
/// devolve uma placa no formato Mercosul.
///
/// Args:
///     format: o formato desejado para a placa.
///             'LLLNLNN' para o padrão Mercosul ou 'LLLNNNN' para o antigo.
///             O padrão é 'LLLNLNN'.
///
/// Examples:
///     generate None = "ABC1D23"
///     generate (Some "LLLNLNN") = "ABC4D56"
///     generate (Some "LLLNNNN") = "ABC1234"
///     generate (Some "invalid") = None
[<System.Obsolete("Use `Generate`.")>]
let generate (format: string option) : string option =
    let random = Random()
    let selectedFormat = defaultArg format "LLLNLNN"
    let upperFormat = selectedFormat.ToUpper()

    if upperFormat <> "LLLNLNN" && upperFormat <> "LLLNNNN" then
        None
    else
        let generated =
            upperFormat
            |> Seq.map (fun c ->
                if c = 'L' then
                    char (random.Next(26) + int 'A')
                else
                    char (random.Next(10) + int '0')
            )
            |> Seq.toArray
            |> String

        Some generated
