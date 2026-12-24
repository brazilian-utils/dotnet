module BrazilianUtils.Number

open System

let private unidades = [| ""; "um"; "dois"; "três"; "quatro"; "cinco"; "seis"; "sete"; "oito"; "nove" |]
let private dezenasEspeciais = [| "dez"; "onze"; "doze"; "treze"; "quatorze"; "quinze"; "dezesseis"; "dezessete"; "dezoito"; "dezenove" |]
let private dezenas = [| ""; ""; "vinte"; "trinta"; "quarenta"; "cinquenta"; "sessenta"; "setenta"; "oitenta"; "noventa" |]
let private centenas = [| ""; "cento"; "duzentos"; "trezentos"; "quatrocentos"; "quinhentos"; "seiscentos"; "setecentos"; "oitocentos"; "novecentos" |]

let private centenasFemininas = [| ""; "cento"; "duzentas"; "trezentas"; "quatrocentas"; "quinhentas"; "seiscentas"; "setecentas"; "oitocentas"; "novecentas" |]

let private grupoPorExtenso (feminino: bool) (n: int) : string =
    let unidade digito =
        match digito with
        | 1 when feminino -> "uma"
        | 2 when feminino -> "duas"
        | _ when digito < 10 -> unidades.[digito]
        | _ -> dezenasEspeciais.[digito - 10]

    let centena =
        if n = 100 then "cem"
        elif feminino then centenasFemininas.[n / 100]
        else centenas.[n / 100]

    let resto = n % 100
    let dezena =
        if resto = 0 then ""
        elif resto < 20 then unidade resto
        elif resto % 10 = 0 then dezenas.[resto / 10]
        else $"{dezenas.[resto / 10]} e {unidade (resto % 10)}"

    [ centena; dezena ] |> List.filter ((<>) "") |> String.concat " e "

/// Escreve um inteiro de 0 a 999.999.999.999.999 por extenso. O feminino vale
/// para as centenas, os milhares e as unidades ("duas mil"), nunca para milhão
/// em diante, que são substantivos masculinos ("dois milhões").
let internal inteiroPorExtenso (feminino: bool) (valor: int64) : string =
    if valor = 0L then
        "zero"
    else
        let escalas = [| "", ""; "mil", "mil"; "milhão", "milhões"; "bilhão", "bilhões"; "trilhão", "trilhões" |]
        let grupos =
            [ 4 .. -1 .. 0 ]
            |> List.map (fun escala -> escala, int (valor / pown 1000L escala % 1000L))
            |> List.filter (fun (_, grupo) -> grupo > 0)

        let escrever (escala, grupo) =
            let singular, plural = escalas.[escala]
            if escala = 0 then grupoPorExtenso feminino grupo
            elif escala = 1 && grupo = 1 then singular
            else $"{grupoPorExtenso (feminino && escala < 2) grupo} {if grupo = 1 then singular else plural}"

        let _, ultimo = List.last grupos
        let inicio = grupos |> List.take (grupos.Length - 1) |> List.map escrever |> String.concat " "
        let conector = if ultimo < 100 || ultimo % 100 = 0 then " e " else " "
        if inicio = "" then escrever (List.last grupos) else inicio + conector + escrever (List.last grupos)

/// Escreve a parte inteira de um número por extenso, até 999.999.999.999.999 em
/// módulo. `gender` "feminine" flexiona o número ("duas mil"); sem ele, usa o
/// masculino. Devolve "" quando o número não é finito ou passa do limite.
///
/// Examples:
///     ConvertToWordsWithOptions 2002.0 (Some "feminine") = "duas mil e duas"
///     ConvertToWordsWithOptions 1200.0 None = "mil e duzentos"
let ConvertToWordsWithOptions (value: float) (gender: string option) : string =
    if not (Double.IsFinite value) || abs (Math.Truncate value) > 999999999999999.0 then
        ""
    else
        let inteiro = int64 (Math.Truncate value)
        let texto = inteiroPorExtenso (gender = Some "feminine") (abs inteiro)
        if inteiro < 0L then "menos " + texto else texto

/// Escreve a parte inteira de um número por extenso, em português brasileiro.
/// Devolve "" quando o número não é finito ou passa de 999.999.999.999.999 em
/// módulo.
///
/// Examples:
///     ConvertToWords 1235.0 = "mil duzentos e trinta e cinco"
///     ConvertToWords 1200.0 = "mil e duzentos"
///     ConvertToWords -3.0 = "menos três"
let ConvertToWords (value: float) : string = ConvertToWordsWithOptions value None
