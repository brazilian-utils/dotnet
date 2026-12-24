module BrazilianUtils.Iban

open System
open System.Text.RegularExpressions
open Helpers

type IbanInfo =
    { CountryCode: string
      CheckDigits: string
      BankIspb: string
      Branch: string
      Account: string
      AccountType: string
      Owner: string }

let private tamanho = 29

/// Remove a formatação do IBAN e mantém letras e dígitos, em maiúsculas, limitado
/// a 29 caracteres.
let Parse (value: obj) : string = lerCodigo value |> apenasAlfanumericos |> cortar tamanho

/// Formata um IBAN no agrupamento de impressão ISO 13616: blocos de 4
/// caracteres separados por espaço, em maiúsculo. Não valida (use `IsValid`).
let Format (value: string) : string =
    let compacto = Parse value
    if compacto = "" then
        ""
    else
        [ for i in 0 .. 4 .. compacto.Length - 1 -> compacto.Substring(i, min 4 (compacto.Length - i)) ]
        |> String.concat " "

/// Resto da divisão por 97 (ISO 7064 MOD 97-10) do IBAN com os 4 primeiros
/// caracteres no fim e cada letra trocada por um número, de A = 10 a Z = 35.
let private calcularResto (iban: string) : int =
    iban.Substring 4 + iban.Substring(0, 4)
    |> Seq.fold
        (fun resto c ->
            if Char.IsAsciiDigit c then
                (resto * 10 + int c - int '0') % 97
            else
                (resto * 100 + int c - int 'A' + 10) % 97)
        0

/// Valida um IBAN brasileiro: `BR`, 2 dígitos verificadores (ISO 7064 MOD
/// 97-10), ISPB de 8 letras ou dígitos, agência de 5 dígitos, conta de 10
/// dígitos, 1 letra do tipo de conta e 1 letra ou dígito, menos 0, do titular.
/// Aceita a forma impressa, em grupos de 4 caracteres.
let IsValid (value: string) : bool =
    let texto = (lerCodigo value).Trim()
    let iban = apenasAlfanumericos texto
    Regex.IsMatch(texto, @"\A[A-Za-z0-9]{4}(?:[\s.\-/]*[A-Za-z0-9]{4})*(?:[\s.\-/]*[A-Za-z0-9]{1,3})?\z")
    && Regex.IsMatch(iban, @"\ABR[0-9]{2}[0-9A-Z]{8}[0-9]{15}[A-Z][A-Z1-9]\z")
    && calcularResto iban = 1

/// Interpreta um IBAN brasileiro em seus campos; devolve None sempre que
/// `IsValid` devolveria falso.
let GetInfo (value: string) : IbanInfo option =
    if not (IsValid value) then
        None
    else
        let iban = Parse value
        Some
            { CountryCode = iban.Substring(0, 2)
              CheckDigits = iban.Substring(2, 2)
              BankIspb = iban.Substring(4, 8)
              Branch = iban.Substring(12, 5)
              Account = iban.Substring(17, 10)
              AccountType = iban.Substring(27, 1)
              Owner = iban.Substring(28, 1) }
