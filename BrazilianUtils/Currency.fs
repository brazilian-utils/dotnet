module BrazilianUtils.Currency

open System
open System.Globalization
open Helpers

// --- analisarValorMonetario ---
// Interpreta uma string monetária no padrão brasileiro ou americano.
// Regra: a última "," ou "." seguida de 1 a `precisao` dígitos é o separador
// decimal; qualquer outra ocorrência de "," ou "." é separador de milhar.
// Um valor sem nenhum separador é tratado conforme `semSeparadorComoCentavos`.
let private ehSeparador (c: char) = c = ',' || c = '.'

let private analisarValorMonetario (valorTexto: string) (semSeparadorComoCentavos: bool) (precisao: int) : decimal option =
    let textoAparado = valorTexto.Trim().Replace("R$", "").Trim()
    if textoAparado = "" then
        Some 0M
    else
        let negativo = textoAparado.StartsWith("-")
        let semSinal = if negativo then textoAparado.Substring(1) else textoAparado
        let indiceUltimoSeparador = semSinal |> Seq.tryFindIndexBack ehSeparador
        match indiceUltimoSeparador with
        | None ->
            let apenasDigitos = semSinal |> String.filter Char.IsDigit
            if apenasDigitos = "" then
                None
            else
                let numero = decimal (Int64.Parse(apenasDigitos))
                let resultado =
                    if semSeparadorComoCentavos then numero / (pown 10M precisao) else numero
                Some (if negativo then -resultado else resultado)
        | Some indice ->
            let candidatoDecimal = semSinal.Substring(indice + 1)
            let ehParteDecimal =
                candidatoDecimal.Length >= 1
                && candidatoDecimal.Length <= (max 2 precisao)
                && candidatoDecimal |> Seq.forall Char.IsDigit
            if not ehParteDecimal then
                None
            else
                let parteInteira = semSinal.Substring(0, indice) |> String.filter Char.IsDigit
                let parteInteiraFinal = if parteInteira = "" then "0" else parteInteira
                let textoNumero = parteInteiraFinal + "." + candidatoDecimal
                match Decimal.TryParse(textoNumero, NumberStyles.Number, CultureInfo.InvariantCulture) with
                | true, numero -> Some (if negativo then -numero else numero)
                | false, _ -> None

let private paraDecimal (valor: obj) : decimal option =
    match valor with
    | :? decimal as d -> Some d
    | :? int as i -> Some (decimal i)
    | :? int64 as i -> Some (decimal i)
    | :? float as f when not (Double.IsNaN f) && not (Double.IsInfinity f) -> Some (decimal f)
    | :? float32 as f -> Some (decimal f)
    | :? string as s -> analisarValorMonetario s false 2
    | _ -> None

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

/// Formata um valor (string ou número) como moeda brasileira (BRL), padrão `1.234,56`.
///
/// Não adiciona o símbolo "R$"; para entrada inválida (não numérica/não finita)
/// retorna uma string vazia.
///
/// Examples:
///     Format 1000.01M = "1.000,01"
///     Format "R$ 1.234,56" = "1.234,56"
let Format (value: obj) : string =
    match paraDecimal value with
    | None -> ""
    | Some numero ->
        try
            // Sem `CultureInfo`, que falha no modo invariante de globalização.
            let cultura = NumberFormatInfo(NumberDecimalSeparator = ",", NumberGroupSeparator = ".")
            numero.ToString("N2", cultura)
        with _ -> ""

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

/// Interpreta uma string em formato de moeda brasileira e devolve o número correspondente.
///
/// Um valor sem separador decimal é interpretado como centavos (dividido por 100).
///
/// Examples:
///     Parse "R$ 1.234,56" = 1234.56
///     Parse "1234" = 12.34
let Parse (value: string) : float =
    match analisarValorMonetario value true 2 with
    | Some numero -> float numero
    | None -> 0.0

/// Converte um número para sua representação textual em português brasileiro.
let private numeroParaPortugues (n: int64) : string =
    let unidades = [| ""; "um"; "dois"; "três"; "quatro"; "cinco"; "seis"; "sete"; "oito"; "nove" |]
    let dezenasEspeciais = [| "dez"; "onze"; "doze"; "treze"; "quatorze"; "quinze"; "dezesseis"; "dezessete"; "dezoito"; "dezenove" |]
    let dezenas = [| ""; ""; "vinte"; "trinta"; "quarenta"; "cinquenta"; "sessenta"; "setenta"; "oitenta"; "noventa" |]
    let centenas = [| ""; "cento"; "duzentos"; "trezentos"; "quatrocentos"; "quinhentos"; "seiscentos"; "setecentos"; "oitocentos"; "novecentos" |]

    let rec converterAbaixoDeMil (n: int) : string =
        if n = 0 then ""
        elif n = 100 then "cem"
        elif n < 10 then unidades.[n]
        elif n < 20 then dezenasEspeciais.[n - 10]
        elif n < 100 then
            let dezena = n / 10
            let unidade = n % 10
            if unidade = 0 then dezenas.[dezena]
            else sprintf "%s e %s" dezenas.[dezena] unidades.[unidade]
        else
            let centena = n / 100
            let resto = n % 100
            if resto = 0 then centenas.[centena]
            else sprintf "%s e %s" centenas.[centena] (converterAbaixoDeMil resto)

    let rec converter (n: int64) (escala: int) : string =
        if n = 0L then ""
        else
            let nomesEscala = [| ""; "mil"; "milhão"; "bilhão"; "trilhão"; "quatrilhão" |]
            let nomesEscalaPlural = [| ""; "mil"; "milhões"; "bilhões"; "trilhões"; "quatrilhões" |]
            let divisor = pown 1000L escala
            let quociente = n / divisor
            let resto = n % divisor

            if quociente = 0L then converter n (escala - 1)
            else
                let parteAtual = int (quociente % 1000L)
                let partesSuperiores = quociente / 1000L

                let textoParte =
                    if escala = 1 && parteAtual = 1 then ""
                    elif parteAtual = 0 then ""
                    else converterAbaixoDeMil parteAtual

                let nomeEscala =
                    if escala = 0 then ""
                    elif escala = 1 then " mil"
                    elif parteAtual = 1 then sprintf " %s" nomesEscala.[escala]
                    else sprintf " %s" nomesEscalaPlural.[escala]

                let textoAtual =
                    if String.IsNullOrEmpty textoParte then nomeEscala.TrimStart()
                    else textoParte + nomeEscala

                let textoResto = converter resto (escala - 1)

                let textoSuperior =
                    if partesSuperiores > 0L then converter (partesSuperiores * 1000L) escala
                    else ""

                let conector =
                    if not (String.IsNullOrEmpty textoResto) && resto < 100L && resto > 0L then " e "
                    elif not (String.IsNullOrEmpty textoResto) then " "
                    else ""

                if String.IsNullOrEmpty textoSuperior then
                    (if String.IsNullOrEmpty textoAtual then textoResto else textoAtual + conector + textoResto)
                else
                    textoSuperior + " " + textoAtual + conector + textoResto

    if n = 0L then "zero"
    else
        let mutable escalaMaxima = 0
        let mutable temp = n
        while temp >= 1000L do
            temp <- temp / 1000L
            escalaMaxima <- escalaMaxima + 1
        converter n escalaMaxima

/// Converte um valor monetário em Reais para sua representação por extenso, em
/// português brasileiro, minúsculo e sem vírgulas entre os grupos.
///
/// - O valor é truncado (não arredondado) em 2 casas decimais.
/// - Retorna uma string vazia para entrada inválida ou acima de 999 trilhões de reais.
///
/// Examples:
///     ConvertToWords 1523.45M = "mil quinhentos e vinte e três reais e quarenta e cinco centavos"
///     ConvertToWords 1.00M = "um real"
///     ConvertToWords 0.50M = "cinquenta centavos"
///     ConvertToWords 0.00M = "zero reais"
let ConvertToWords (amount: decimal) : string =
    try
        let valorTruncado = Math.Floor(amount * 100M) / 100M

        if valorTruncado <> valorTruncado then ""
        elif abs valorTruncado > 999000000000000.00M then ""
        else
            let negativo = valorTruncado < 0M
            let valorAbsoluto = abs valorTruncado

            let reais = int64 (Math.Floor(valorAbsoluto))
            let centavos = int ((valorAbsoluto - decimal reais) * 100M)

            let partes = ResizeArray<string>()

            if reais > 0L then
                let textoReais = numeroParaPortugues reais
                let textoMoeda = if reais = 1L then "real" else "reais"
                let conector = if textoReais.EndsWith("lhão") || textoReais.EndsWith("lhões") then "de " else ""
                partes.Add(sprintf "%s %s%s" textoReais conector textoMoeda)

            if centavos > 0 then
                let textoCentavos = numeroParaPortugues (int64 centavos)
                let palavraCentavo = if centavos = 1 then "centavo" else "centavos"
                if reais > 0L then
                    partes.Add(sprintf "e %s %s" textoCentavos palavraCentavo)
                else
                    partes.Add(sprintf "%s %s" textoCentavos palavraCentavo)

            if reais = 0L && centavos = 0 then
                partes.Add("zero reais")

            let resultado = String.Join(" ", partes)
            if negativo then sprintf "menos %s" resultado else resultado
    with
    | :? InvalidOperationException
    | :? OverflowException
    | :? ArgumentException -> ""
