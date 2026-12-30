module BrazilianUtils.Suframa

open System
open System.Text
open System.Text.RegularExpressions
open Helpers

let private tamanho = 9
let private padrao = @"\A[0-9]{1,2}[\s.\-/]*[0-9]{4}[\s.\-/]*[0-9]{2}[\s.\-/]*[0-9]\z"

/// Lê uma inscrição (string ou número); um número precisa ser inteiro, não
/// negativo e no máximo 2^53 - 1.
let private paraTexto (value: obj) : string =
    match value with
    | :? string as s -> s
    | :? int as i when i >= 0 -> string i
    | :? int64 as i when i >= 0L && i <= 9007199254740991L -> string i
    | _ -> ""

/// Dígito verificador: módulo 11 com pesos 2 a 9 a partir da direita; resto 0
/// ou 1 vira 0.
let private calcularDigito (corpo: string) : int =
    let resto = (corpo |> Seq.rev |> Seq.mapi (fun i c -> charToInt c * (i + 2)) |> Seq.sum) % 11
    if resto < 2 then 0 else 11 - resto

/// Valida uma inscrição SUFRAMA (Zona Franca de Manaus): 9 dígitos no padrão
/// `NN.NNNN.NNN`, em que os 2 primeiros são o setor de atividade e o último é
/// o dígito verificador. O zero à esquerda do setor pode ser omitido.
///
/// Não verifica se a inscrição existe.
let IsValid (suframa: string) : bool =
    if isNull suframa then
        false
    else
        let texto = suframa.Trim()
        if not (Regex.IsMatch(texto, padrao)) then
            false
        else
            let digitos = (texto |> String.filter Char.IsAsciiDigit).PadLeft(tamanho, '0')
            not (digitos.StartsWith("00", StringComparison.Ordinal))
            && calcularDigito (digitos.Substring(0, tamanho - 1)) = charToInt digitos.[tamanho - 1]

/// Remove a formatação e mantém apenas dígitos, limitado a 9 dígitos.
let Parse (value: obj) : string =
    let digitos = paraTexto value |> String.filter Char.IsAsciiDigit
    if digitos.Length > tamanho then digitos.Substring(0, tamanho) else digitos

/// Formata uma inscrição SUFRAMA no padrão `NN.NNNN.NNN`, aplicando a máscara
/// até onde os dígitos alcançarem. Não valida (use `IsValid`). `pad` preenche
/// com zeros à esquerda até 9 dígitos.
///
/// Examples:
///     Format "101040105" None = "10.1040.105"
let Format (value: obj) (pad: bool option) : string =
    let digitos = Parse value
    if digitos = "" then
        ""
    else
        let sb = StringBuilder(if pad = Some true then digitos.PadLeft(tamanho, '0') else digitos)
        if sb.Length > 2 then sb.Insert(2, ".") |> ignore
        if sb.Length > 7 then sb.Insert(7, ".") |> ignore
        sb.ToString()

/// Gera uma inscrição SUFRAMA aleatória e válida (9 dígitos, sem formatação).
let Generate () : string =
    let random = Random()
    let setor = random.Next(1, 100).ToString("D2")
    let corpo = setor + random.Next(0, 1000000).ToString("D6")
    corpo + string (calcularDigito corpo)
