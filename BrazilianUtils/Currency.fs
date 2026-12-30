module BrazilianUtils.Currency

open System
open System.Globalization
open Helpers

let private ehSeparador (c: char) = c = ',' || c = '.'

let private limitarPrecisao (precision: int option) : int = defaultArg precision 2 |> max 0 |> min 20

/// Lê um valor monetário escrito, com ou sem símbolo. O último separador é o
/// decimal quando tem no máximo `casasMaximas` dígitos depois dele; senão, é de
/// milhar. A pontuação depois do último dígito ("R$ 10,00.") não conta. Sem separador, o valor é dividido por 10^`unidadesMenores`. O que não
/// tem dígitos vale 0.
let private lerValor (unidadesMenores: int) (casasMaximas: int) (texto: string) : float =
    let texto = if isNull texto then "" else texto
    let limpo = texto |> String.filter (fun c -> Char.IsAsciiDigit c || ehSeparador c)
    let digitos = apenasDigitos limpo
    if digitos = "" then
        0.0
    else
        let ler (numero: string) = Double.Parse(numero, NumberStyles.Float, CultureInfo.InvariantCulture)
        let semPontuacaoFinal = limpo.TrimEnd(',', '.')
        let separador = semPontuacaoFinal.LastIndexOfAny([| ','; '.' |])
        let modulo =
            if limpo = digitos then
                ler digitos / Math.Pow(10.0, float unidadesMenores)
            elif separador >= 0 && semPontuacaoFinal.Length - separador - 1 <= casasMaximas then
                ler $"0{apenasDigitos (limpo.Substring(0, separador))}.{semPontuacaoFinal.Substring(separador + 1)}"
            else
                ler digitos

        let prefixo = texto |> Seq.takeWhile (Char.IsAsciiDigit >> not)
        if modulo <> 0.0 && Seq.contains '-' prefixo then -modulo else modulo

let private numeroPtBr = NumberFormatInfo(NumberDecimalSeparator = ",", NumberGroupSeparator = ".")

/// O módulo de um número com `casas` decimais, no padrão brasileiro. Arredonda a
/// forma decimal mais curta do número, com o meio para longe do zero: 1,005 vira
/// 1,01, e não 1,00.
let private formatarModulo (casas: int) (numero: float) : string =
    let texto = (abs numero).ToString("R", CultureInfo.InvariantCulture)
    let formato = $"N{casas}"
    if abs numero < 1e28 then
        let valor = Decimal.Parse(texto, NumberStyles.Float, CultureInfo.InvariantCulture)
        Math.Round(valor, casas, MidpointRounding.AwayFromZero).ToString(formato, numeroPtBr)
    else
        System.Numerics.BigInteger.Parse(texto, NumberStyles.Float, CultureInfo.InvariantCulture).ToString(formato, numeroPtBr)

/// Formata um valor em reais no padrão brasileiro. Aceita número ou texto.
/// `symbol` inclui o `R$` e `precision` é o número de casas decimais, de 0 a 20
/// (o padrão é 2). Um valor negativo que arredonda para zero não tem sinal.
/// Devolve "" quando o valor não é um número finito.
///
/// Examples:
///     FormatWithOptions 1234.5 (Some true) None = "R$ 1.234,50"
///     FormatWithOptions -1234.5 (Some true) (Some 0) = "-R$ 1.235"
///     FormatWithOptions "R$ 1.234,56" None None = "1.234,56"
let FormatWithOptions (value: obj) (symbol: bool option) (precision: int option) : string =
    let casas = limitarPrecisao precision
    let formatarDecimal (n: decimal) =
        n < 0M, Math.Round(abs n, casas, MidpointRounding.AwayFromZero).ToString($"N{casas}", numeroPtBr)
    let numero =
        match value with
        | null -> Some(formatarDecimal 0M)
        | :? string as s ->
            let n = lerValor 0 (max 2 casas) s
            // Dígitos demais para um número viram infinito.
            if Double.IsFinite n then Some(n < 0.0, formatarModulo casas n) else None
        | :? float as n when Double.IsFinite n -> Some(Double.IsNegative n, formatarModulo casas n)
        | :? float32 as n when Single.IsFinite n ->
            // `decimal n` guarda só 7 dígitos e falha acima de 7,9e28.
            let texto = n.ToString("R", CultureInfo.InvariantCulture)
            Some(Single.IsNegative n, formatarModulo casas (Double.Parse(texto, CultureInfo.InvariantCulture)))
        | :? decimal as n -> Some(formatarDecimal n)
        | :? int as n -> Some(formatarDecimal (decimal n))
        | :? int64 as n -> Some(formatarDecimal (decimal n))
        | _ -> None

    match numero with
    | None -> ""
    | Some(negativo, texto) ->
        let temSinal = negativo && texto |> Seq.exists (fun c -> c >= '1' && c <= '9')
        (if temSinal then "-" else "") + (if symbol = Some true then "R$ " else "") + texto

/// Formata um valor (texto ou número) em reais no padrão brasileiro, com 2 casas
/// decimais e sem o `R$`. Um texto sem dígitos vale 0. Devolve "" quando o valor
/// não é um número finito.
///
/// Examples:
///     Format 1000.01M = "1.000,01"
///     Format "R$ 1.234,56" = "1.234,56"
let Format (value: obj) : string = FormatWithOptions value None None

/// Lê um valor monetário escrito, com ou sem símbolo. `precision` é o número de
/// casas decimais, de 0 a 20 (o padrão é 2): um texto sem separador é lido nessa
/// menor unidade. Devolve 0 quando não há dígitos.
///
/// Examples:
///     ParseWithOptions "R$ 1.234,56" None = 1234.56
///     ParseWithOptions "123456" (Some 3) = 123.456
let ParseWithOptions (value: string) (precision: int option) : float =
    let casas = limitarPrecisao precision
    lerValor casas (max 2 casas) value

/// Lê um valor monetário escrito, com ou sem símbolo. Um texto sem separador é
/// lido em centavos. O último separador é o decimal quando tem no máximo 2
/// dígitos depois dele; senão, é de milhar. Devolve 0 quando não há dígitos.
///
/// Examples:
///     Parse "R$ 1.234,56" = 1234.56
///     Parse "R$ 1.234" = 1234.0
///     Parse "1234" = 12.34
let Parse (value: string) : float = ParseWithOptions value None

/// Escreve um valor em reais por extenso, em minúsculas.
///
/// - O valor é truncado, e não arredondado, em 2 casas decimais.
/// - Acima de 90 trilhões de reais, os centavos são ignorados, como nas outras
///   bibliotecas, em que o número não tem precisão para eles.
/// - Devolve "" acima de 999.999.999.999.999 reais.
///
/// Examples:
///     ConvertToWords 1523.45M = "mil quinhentos e vinte e três reais e quarenta e cinco centavos"
///     ConvertToWords 1000000M = "um milhão de reais"
///     ConvertToWords 0.50M = "cinquenta centavos"
let ConvertToWords (amount: decimal) : string =
    let modulo = abs amount
    let reais = Math.Truncate modulo
    if reais > 999999999999999M then
        ""
    else
        let centavos = if modulo <= 90071992547409.91M then int ((modulo - reais) * 100M |> Math.Truncate) else 0
        let texto =
            if reais = 0M && centavos = 0 then
                "zero reais"
            else
                let porExtenso = Number.inteiroPorExtenso false
                let textoReais = porExtenso (int64 reais)
                let conector = if textoReais.EndsWith "lhão" || textoReais.EndsWith "lhões" then " de" else ""
                [ if reais > 0M then $"""{textoReais}{conector} {if reais = 1M then "real" else "reais"}"""
                  if centavos > 0 then $"""{porExtenso (int64 centavos)} {if centavos = 1 then "centavo" else "centavos"}""" ]
                |> String.concat " e "
        if amount < 0M && texto <> "zero reais" then $"menos {texto}" else texto
