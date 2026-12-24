module BrazilianUtils.Isbn

open System
open System.Text.Json
open System.Text.RegularExpressions
open Helpers

type IsbnInfo =
    { Isbn: string
      Prefix: string
      RegistrationGroup: string
      Registrant: string
      Publication: string
      CheckDigit: int
      Agency: string
      IsBrazilian: bool }

let private tamanho = 13
let private tamanhoPrefixo = 3
let private padrao = @"\A9[\s.\-/]*7[\s.\-/]*[89]([\s.\-/]*[0-9]){10}\z"

/// Uma regra diz o tamanho do próximo elemento para os 7 dígitos seguintes até
/// `Limite`; tamanho 0 é uma faixa que a agência ainda não atribuiu.
type private Regra = { Limite: int; Tamanho: int }

/// Lê uma lista de regras: cada item é o limite da faixa, sem os 9 finais,
/// seguido de um dígito com o tamanho do elemento.
let private lerRegras (texto: string) : Regra list =
    texto.Split(',')
    |> Array.map (fun item ->
        { Limite = int (item.Substring(0, item.Length - 1).PadRight(7, '9'))
          Tamanho = charToInt item.[item.Length - 1] })
    |> Array.toList

/// Faixas da Agência Internacional do ISBN (RangeMessage), carregadas uma única
/// vez a partir do recurso incorporado `isbn-ranges.json`: as regras de cada
/// prefixo GS1 e, por `prefixo-grupo`, a agência e as regras do grupo.
let private faixas =
    lazy (
        use documento = JsonDocument.Parse(lerRecursoEmbutido "isbn-ranges.json")
        let raiz = documento.RootElement
        let prefixos =
            [ for p in raiz.GetProperty("prefixes").EnumerateObject() -> p.Name, lerRegras (p.Value.GetString()) ]
            |> Map.ofList
        let grupos = System.Collections.Generic.Dictionary<string, string * Regra list>()
        for item in raiz.GetProperty("data").EnumerateArray() do
            grupos.[item.GetProperty("group").GetString()] <-
                (item.GetProperty("agency").GetString(), lerRegras (item.GetProperty("rules").GetString()))
        prefixos, grupos
    )

let private tamanhoDoElemento (regras: Regra list) (digitos: string) : int =
    let valor = int (digitos.PadRight(7, '0').Substring(0, 7))
    regras
    |> List.tryFind (fun regra -> valor <= regra.Limite)
    |> Option.map (fun regra -> regra.Tamanho)
    |> Option.defaultValue 0

/// Remove a formatação do ISBN e mantém apenas dígitos, limitado a 13 dígitos.
let Parse (value: string) : string =
    if isNull value then
        ""
    else
        let digitos = value |> String.filter Char.IsAsciiDigit
        if digitos.Length > tamanho then digitos.Substring(0, tamanho) else digitos

/// Valida um ISBN-13 (prefixo 978 ou 979, com ou sem hífens) pelo dígito
/// verificador. O prefixo 979-0 é de partituras (ISMN) e é rejeitado.
///
/// Examples:
///     IsValid "978-85-333-0227-3" = true
let IsValid (value: string) : bool =
    if isNull value || not (Regex.IsMatch(value.Trim(), padrao)) then
        false
    else
        let digitos = Parse value
        not (digitos.StartsWith("9790", StringComparison.Ordinal))
        && Gtin.calcularDigitoGs1 (digitos.Substring(0, tamanho - 1)) = charToInt digitos.[tamanho - 1]

/// Separa um ISBN-13 em seus elementos: prefixo, grupo de registro (país ou
/// idioma), editora, publicação e dígito verificador, pelas faixas da Agência
/// Internacional do ISBN. Devolve None quando o ISBN é inválido ou está em uma
/// faixa ainda não atribuída.
let GetInfo (value: string) : IsbnInfo option =
    if not (IsValid value) then
        None
    else
        let isbn = Parse value
        let prefixo = isbn.Substring(0, tamanhoPrefixo)
        let corpo = isbn.Substring(tamanhoPrefixo, tamanho - tamanhoPrefixo - 1)
        let prefixos, grupos = faixas.Value
        let grupo = corpo.Substring(0, tamanhoDoElemento prefixos.[prefixo] corpo)
        match grupos.TryGetValue(prefixo + "-" + grupo) with
        | false, _ -> None
        | true, (agencia, regras) ->
            let resto = corpo.Substring(grupo.Length)
            match tamanhoDoElemento regras resto with
            | 0 -> None
            | tamanhoEditora ->
                Some
                    { Isbn = isbn
                      Prefix = prefixo
                      RegistrationGroup = grupo
                      Registrant = resto.Substring(0, tamanhoEditora)
                      Publication = resto.Substring(tamanhoEditora)
                      CheckDigit = charToInt isbn.[tamanho - 1]
                      Agency = agencia
                      IsBrazilian = (agencia = "Brazil") }

/// Formata um ISBN-13 com os hífens nas posições definidas pela Agência
/// Internacional do ISBN. Essas posições dependem do número, então um ISBN
/// inválido ou em faixa não atribuída devolve uma string vazia.
///
/// Examples:
///     Format "9788533302273" = "978-85-333-0227-3"
let Format (value: string) : string =
    match GetInfo value with
    | None -> ""
    | Some info ->
        String.Join("-", [ info.Prefix; info.RegistrationGroup; info.Registrant; info.Publication; string info.CheckDigit ])
