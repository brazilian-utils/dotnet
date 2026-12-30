module BrazilianUtils.Cst

open System.Text.RegularExpressions
open Helpers

// Tabela A - Origem da Mercadoria (1º dígito do CST de ICMS de 3 dígitos)
let private origemIcms = set [ "0"; "1"; "2"; "3"; "4"; "5"; "6"; "7"; "8" ]

// Tabela B - Tributação pelo ICMS (2 últimos dígitos do CST)
let private tabelaBIcms =
    set [ "00"; "02"; "10"; "15"; "20"; "30"; "40"; "41"; "50"; "51"; "53"; "60"; "61"; "70"; "90" ]

// Tabela do IPI (IN RFB 1.009/2010)
let private cstIpi =
    set [ "00"; "01"; "02"; "03"; "04"; "05"; "49"; "50"; "51"; "52"; "53"; "54"; "55"; "99" ]

// Tabela do PIS/COFINS (Guia Prático EFD-Contribuições, compartilhada pelos dois tributos)
let private cstPisCofins =
    set [ "01"; "02"; "03"; "04"; "05"; "06"; "07"; "08"; "09"; "49"; "50"; "51"; "52"; "53"
          "54"; "55"; "56"; "60"; "61"; "62"; "63"; "64"; "65"; "66"; "67"; "70"; "71"; "72"
          "73"; "74"; "75"; "98"; "99" ]

/// Valida se um código CST é válido para um tributo.
///
/// `tax`: "icms" (2 dígitos, ou 3 com a origem da mercadoria), "ipi", "pis" ou
/// "cofins" (2 dígitos; PIS e COFINS usam a mesma tabela). Sem ele, ou com outro
/// valor, basta o código estar em uma das tabelas. Um único dígito é lido como
/// os 3 do ICMS: 0 é "000".
///
/// Examples:
///     IsValid "060" (Some "icms") = true
///     IsValid "01" (Some "pis") = true
let IsValid (value: obj) (tax: string option) : bool =
    let texto = (lerCodigo value).Trim()
    let completo = if texto.Length = 1 then "00" + texto else texto
    if not (Regex.IsMatch(completo, @"\A(?:[0-9][\s.\-/]*)?[0-9]{2}\z")) then
        false
    else
        let codigo = apenasDigitos completo
        let ehIcms =
            tabelaBIcms.Contains(codigo.Substring(codigo.Length - 2))
            && (codigo.Length = 2 || origemIcms.Contains(codigo.Substring(0, 1)))
        match tax with
        | Some "icms" -> ehIcms
        | Some "ipi" -> cstIpi.Contains codigo
        | Some "pis" | Some "cofins" -> cstPisCofins.Contains codigo
        | _ -> ehIcms || cstIpi.Contains codigo || cstPisCofins.Contains codigo
