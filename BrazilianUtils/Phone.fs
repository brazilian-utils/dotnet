module BrazilianUtils.Phone

open System
open BrazilianUtils
open System.Text.RegularExpressions
open Helpers

let private areaCodes =
    [ [ 1; 1 ]
      [ 1; 2 ]
      [ 1; 3 ]
      [ 1; 4 ]
      [ 1; 5 ]
      [ 1; 6 ]
      [ 1; 7 ]
      [ 1; 8 ]
      [ 1; 9 ]
      [ 2; 1 ]
      [ 2; 2 ]
      [ 2; 4 ]
      [ 2; 7 ]
      [ 2; 8 ]
      [ 3; 1 ]
      [ 3; 2 ]
      [ 3; 3 ]
      [ 3; 4 ]
      [ 3; 5 ]
      [ 3; 7 ]
      [ 3; 8 ]
      [ 4; 1 ]
      [ 4; 2 ]
      [ 4; 3 ]
      [ 4; 4 ]
      [ 4; 5 ]
      [ 4; 6 ]
      [ 4; 7 ]
      [ 4; 8 ]
      [ 4; 9 ]
      [ 5; 1 ]
      [ 5; 3 ]
      [ 5; 4 ]
      [ 5; 5 ]
      [ 6; 1 ]
      [ 6; 2 ]
      [ 6; 3 ]
      [ 6; 4 ]
      [ 6; 5 ]
      [ 6; 6 ]
      [ 6; 7 ]
      [ 6; 8 ]
      [ 6; 9 ]
      [ 7; 1 ]
      [ 7; 3 ]
      [ 7; 4 ]
      [ 7; 5 ]
      [ 7; 7 ]
      [ 7; 9 ]
      [ 8; 1 ]
      [ 8; 2 ]
      [ 8; 3 ]
      [ 8; 4 ]
      [ 8; 5 ]
      [ 8; 6 ]
      [ 8; 7 ]
      [ 8; 8 ]
      [ 8; 9 ]
      [ 9; 1 ]
      [ 9; 2 ]
      [ 9; 3 ]
      [ 9; 4 ]
      [ 9; 5 ]
      [ 9; 6 ]
      [ 9; 7 ]
      [ 9; 8 ]
      [ 9; 9 ] ]

let private mobilePhoneLength = 11

let private landlinePhoneLength = 10

let private isValidCode (phone: int list) =
    areaCodes
    |> List.exists (fun x -> x.[0] = phone.[0] && x.[1] = phone.[1])

let private prefixosNaoGeograficos = [ "0300"; "0303"; "0500"; "0800"; "0900" ]
let private raizesAbreviadas = [ "300"; "400" ]

let private codigosDeUtilidadePublica =
    set [ "100"; "102"; "103"; "104"; "105"; "106"; "111"; "112"; "115"; "116"; "117"; "118"; "121"; "123"
          "125"; "127"; "128"; "129"; "130"; "132"; "133"; "134"; "135"; "136"; "138"; "141"; "142"; "145"
          "146"; "147"; "148"; "150"; "151"; "152"; "153"; "154"; "155"; "156"; "157"; "158"; "159"; "160"
          "161"; "162"; "163"; "164"; "165"; "166"; "167"; "168"; "174"; "180"; "181"; "185"; "188"; "190"
          "191"; "192"; "193"; "194"; "195"; "196"; "197"; "198"; "199" ]

let private ehServico (digitos: string) : bool =
    match digitos.Length with
    | 11 -> List.contains (digitos.Substring(0, 4)) prefixosNaoGeograficos
    | 8 -> List.contains (digitos.Substring(0, 3)) raizesAbreviadas
    | _ -> codigosDeUtilidadePublica.Contains digitos

/// Remove o código do Brasil escrito como tal (`+55` ou `0055`).
let private removerCodigoExplicito (texto: string) : string =
    let encontrado = Regex.Match(texto, @"\A\s*(?:\+|00)\s*55")
    apenasDigitos (texto.Substring encontrado.Length)

/// Dígitos do número nacional. Um 55 sem `+` só é o código do país quando o que
/// sobra tem o tamanho de um telefone com DDD.
let private numeroNacional (texto: string) : string =
    let digitos = apenasDigitos texto
    let semCodigo = removerCodigoExplicito texto
    if semCodigo.Length <> digitos.Length then
        semCodigo
    else
        [ "0055"; "55" ]
        |> List.tryPick (fun prefixo ->
            let resto = if digitos.StartsWith(prefixo, StringComparison.Ordinal) then digitos.Substring prefixo.Length else ""
            if resto.Length = landlinePhoneLength || resto.Length = mobilePhoneLength then Some resto else None)
        |> Option.defaultValue digitos

let private digitosDeServico (texto: string) : string =
    let nacional = numeroNacional texto
    if ehServico nacional then nacional else removerCodigoExplicito texto

let private temSoCaracteresDeTelefone (texto: string) : bool =
    texto |> Seq.forall (fun c -> Char.IsAsciiDigit c || Char.IsWhiteSpace c || "()+./-".Contains c)

let private temDdd (nacional: string) : bool =
    nacional |> Seq.map charToInt |> Seq.toList |> isValidCode

let private ehFixo (nacional: string) : bool =
    nacional.Length = landlinePhoneLength && temDdd nacional && nacional.[2] >= '2' && nacional.[2] <= '6'

let private ehCelular (nacional: string) (version: int option) : bool =
    nacional.Length = mobilePhoneLength
    && temDdd nacional
    && nacional.[2] >= '7'
    // Como na biblioteca JavaScript, 0 vale o mesmo que não informar a versão.
    && (List.contains (defaultArg version 1) [ 0; 1 ] || nacional.Substring(2, 3) <> "700")

/// Verifica se um celular é válido: DDD existente e 9 dígitos começados por 7, 8
/// ou 9, com ou sem máscara e código do país. `version` 1 (o padrão) aceita os
/// números de satélite (começados por 700); 2 e qualquer outra os recusam.
///
/// Examples:
///     IsValidMobileWithOptions "(11) 98765-4321" None = true
///     IsValidMobileWithOptions "(11) 70012-3456" (Some 2) = false
let IsValidMobileWithOptions (value: string) (version: int option) : bool =
    not (isNull value) && temSoCaracteresDeTelefone value && ehCelular (numeroNacional value) version

/// Verifica se um telefone é válido, com ou sem máscara e código do país.
/// `accept` diz os tipos aceitos: "mobile", "landline" e "service" (sem ele, os
/// dois primeiros). `version` 1 (o padrão) aceita os celulares de satélite
/// (começados por 700); 2 e qualquer outra os recusam.
///
/// Examples:
///     IsValidWithOptions "0800 123 4567" None (Some [ "service" ]) = true
///     IsValidWithOptions "(11) 98765-4321" None (Some [ "landline" ]) = false
let IsValidWithOptions (value: string) (version: int option) (accept: string list option) : bool =
    if isNull value || not (temSoCaracteresDeTelefone value) then
        false
    else
        let aceita tipo = accept |> Option.defaultValue [ "mobile"; "landline" ] |> List.contains tipo
        let nacional = numeroNacional value
        (aceita "service" && ehServico (digitosDeServico value))
        || (aceita "landline" && ehFixo nacional)
        || (aceita "mobile" && ehCelular nacional version)

let private formatarServico (esconder: bool) (digitos: string) : string =
    let comecaCom prefixos = prefixos |> List.exists (fun (p: string) -> digitos.StartsWith(p, StringComparison.Ordinal))
    if comecaCom prefixosNaoGeograficos then
        aplicarMascara (if esconder then "0000 *** **00" else "0000 000 0000") None digitos
    elif comecaCom raizesAbreviadas then
        aplicarMascara (if esconder then "0000-**00" else "0000-0000") None digitos
    elif esconder && not (ehServico digitos) then
        String('*', digitos.Length)
    else
        digitos

/// Formata um telefone, aplicando a máscara até onde os dígitos alcançarem.
/// Aceita texto ou número inteiro e não valida (use `IsValid`). `mask` é uma de:
///
///   - "sn": só o número do assinante, `00000-0000` (o padrão)
///   - "nanp": com DDD, `(00) 00000-0000`
///   - "international": `+55 00 00000-0000`
///   - "e164": `+5500000000000`
///   - "service": `0000 000 0000`, `0000-0000` ou o código de 3 dígitos
///   - "auto": escolhe pelo número
///
/// `obfuscate` esconde parte dos dígitos.
///
/// Examples:
///     FormatWithOptions "11987654321" (Some "nanp") None = "(11) 98765-4321"
///     FormatWithOptions "11987654321" (Some "nanp") (Some true) = "(11) *****-**21"
///     FormatWithOptions "08001234567" (Some "auto") None = "0800 123 4567"
let FormatWithOptions (value: obj) (mask: string option) (obfuscate: bool option) : string =
    let texto = lerCodigo value
    let esconder = obfuscate = Some true
    let nacional = numeroNacional texto
    let servico = digitosDeServico texto
    let digitos = apenasDigitos texto

    let mascara =
        match mask with
        | Some "auto" when ehServico servico -> "service"
        | Some "auto" when nacional <> digitos -> "international"
        | Some "auto" when digitos.Length > 9 -> "nanp"
        | Some ("e164" | "international" | "nanp" | "service" as escolhida) -> escolhida
        | _ -> "sn"

    let ehCurto (numero: string) = numero.Length <= landlinePhoneLength
    let escolher (padrao: string) (escondida: string) = if esconder then escondida else padrao

    match mascara with
    | "service" -> formatarServico esconder servico
    | "e164" | "international" when ehServico servico -> formatarServico esconder servico
    | "e164" | "international" when nacional = "" -> ""
    | "e164" ->
        "+55"
        + aplicarMascara
            (if ehCurto nacional then escolher "00000000000" "00******00" else escolher "00000000000" "00*******00")
            None
            nacional
    | "international" ->
        "+55 "
        + aplicarMascara
            (if ehCurto nacional then escolher "00 0000-0000" "00 ****-**00" else escolher "00 00000-0000" "00 *****-**00")
            None
            nacional
    | "nanp" ->
        let numero = removerCodigoExplicito texto
        aplicarMascara
            (if numero.Length = landlinePhoneLength then
                 escolher "(00) 0000-0000" "(00) ****-**00"
             else
                 escolher "(00) 00000-0000" "(00) *****-**00")
            None
            numero
    | _ -> aplicarMascara (escolher "00000-0000" "*****-**00") None (removerCodigoExplicito texto)

/// Verifica se um telefone é válido, com ou sem máscara e código do país: um
/// celular (DDD e 9 dígitos começados por 7, 8 ou 9) ou um fixo (DDD e 8 dígitos
/// começados por 2 a 6).
///
/// Examples:
///     IsValid "(11) 98765-4321" = true
///     IsValid "+55 (11) 3000-0000" = true
///     IsValid "(11) 61234-5678" = false
let IsValid (phone: string) : bool = IsValidWithOptions phone None None

// SÍMBOLOS E MÁSCARA
// ===================

/// Remove os símbolos de formatação de telefone (espaço, parênteses, hífen e
/// o sinal de mais), mantendo o restante.
///
/// Examples:
///     RemoveSymbols "(11) 3000-0000" = "1130000000"
let RemoveSymbols (value: string) : string =
    if isNull value then ""
    else value |> String.filter (fun c -> c <> ' ' && c <> '(' && c <> ')' && c <> '-' && c <> '+')

/// Remove um código de discagem internacional (+55 / 0055 / 55) à esquerda do
/// número, quando presente e quando restarem 10 ou 11 dígitos (para não
/// confundir o DDD 55 com o código do país).
let RemoveInternationalDialingCode (value: string) : string =
    if isNull value then ""
    else
        let apenasDigitos = Helpers.OnlyNumbers value
        if apenasDigitos.StartsWith("0055") && apenasDigitos.Length > 11 then
            apenasDigitos.Substring(4)
        elif apenasDigitos.StartsWith("55") && apenasDigitos.Length > 11 then
            apenasDigitos.Substring(2)
        else
            value

/// Remove a formatação do telefone e mantém apenas dígitos, limitado a 11
/// dígitos. Remove o código do país quando ele vem com `+` ou `00`, ou quando o
/// que sobra tem o tamanho de um telefone com DDD.
///
/// Examples:
///     Parse "(11) 98888-7777" = "11988887777"
///     Parse "+55 11 98888-7777" = "11988887777"
let Parse (value: obj) : string = lerCodigo value |> numeroNacional |> cortar mobilePhoneLength

/// Formata um número de telefone no padrão de número de assinante (5 + 4
/// dígitos), sem o código do país. O DDD não é separado: use
/// `FormatWithOptions` com a máscara "nanp" ou "auto" para um número com DDD.
///
/// Examples:
///     Format "988887777" = "98888-7777"
let Format (value: obj) : string = FormatWithOptions value None None

/// Verifica se um número é um telefone fixo brasileiro válido: DDD e 8 dígitos
/// começados por 2 a 6, com ou sem máscara e código do país.
let IsValidLandline (value: string) : bool = IsValidWithOptions value None (Some [ "landline" ])

/// Verifica se um número é um celular brasileiro válido: DDD e 9 dígitos
/// começados por 7, 8 ou 9, com ou sem máscara e código do país.
let IsValidMobile (value: string) : bool = IsValidMobileWithOptions value None

/// Verifica se um número é um número de serviço brasileiro válido (sem DDD):
/// códigos não geográficos (0300/0303/0500/0800/0900 + 7 dígitos), números
/// abreviados 300X/400X (8 dígitos) ou códigos de utilidade pública de 3
/// dígitos.
let IsValidService (value: string) : bool = IsValidWithOptions value None (Some [ "service" ])

/// Gera um número de telefone brasileiro aleatório e estruturalmente válido
/// (DDD + número, sem formatação).
///
/// Args:
///     tipo: "mobile" (começa por 9), "landline" ou "service" (não geográfico
///           ou abreviado, sem DDD). Se omitido, sorteia entre celular e fixo.
let Generate (tipo: string option) : string =
    let sortear (opcoes: 'a list) = opcoes.[Random.Shared.Next opcoes.Length]
    let ddd () = sortear areaCodes |> List.map string |> String.concat ""
    let celular () = ddd () + "9" + sortearDigitos 8
    let fixo () = ddd () + string (Random.Shared.Next(2, 6)) + sortearDigitos 7
    match tipo with
    | Some "service" ->
        if Random.Shared.Next 2 = 0 then
            sortear prefixosNaoGeograficos + sortearDigitos 7
        else
            sortear raizesAbreviadas + sortearDigitos 5
    | Some "landline" -> fixo ()
    | Some "mobile" -> celular ()
    | _ -> if Random.Shared.Next 2 = 0 then celular () else fixo ()
