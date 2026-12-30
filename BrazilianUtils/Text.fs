module BrazilianUtils.Text

open System
open System.Globalization
open System.Text
open System.Text.RegularExpressions
open Helpers

let private preposicoes =
    set [ "de"; "da"; "do"; "das"; "dos"; "e" ]

let private designacoes =
    set [ "LTDA"; "ME"; "EPP"; "CNPJ"; "CPF"; "S.A."; "EIRELI" ]

let private ehNumeroRomano (palavra: string) =
    palavra.Length >= 2 && Regex.IsMatch(palavra.ToUpper(), "^[IVXLCDM]+$")

let private capitalizarPalavra (palavra: string) (primeira: bool) (ultima: bool) : string =
    let maiuscula = palavra.ToUpper()
    if designacoes.Contains(maiuscula) then
        maiuscula
    elif preposicoes.Contains(palavra.ToLower()) && not primeira && not ultima then
        palavra.ToLower()
    elif ehNumeroRomano palavra then
        maiuscula
    else
        let minuscula = palavra.ToLower()
        if minuscula.Length = 0 then
            minuscula
        else
            let primeiroCaractere = minuscula.[0]
            if Char.IsLetter primeiroCaractere then
                string (Char.ToUpper primeiroCaractere) + minuscula.Substring(1)
            else
                minuscula

let private palavrasMinusculas =
    [ "a"; "ao"; "aos"; "à"; "às"; "ante"; "após"; "até"; "com"; "da"; "das"; "de"; "do"; "dos"; "del"
      "della"; "den"; "der"; "di"; "du"; "e"; "em"; "na"; "nas"; "no"; "nos"; "num"; "numa"; "o"
      "para"; "pela"; "pelas"; "pelo"; "pelos"; "perante"; "por"; "sem"; "sob"; "sobre"; "van"; "von" ]

let private designacoesDeEmpresa =
    [ "CIA"; "EIRELI"; "EPP"; "LTDA"; "ME"; "MEI"; "S.A"; "S.A."; "S.S."; "S/A"; "S/S"; "SCP" ]

let private palavrasMaiusculas =
    designacoesDeEmpresa
    @ [ "CEP"; "CNPJ"; "CPF"; "RG"; "UF" ]
    @ [ "II"; "III"; "IV"; "VII"; "VIII"; "IX"; "XI"; "XII"; "XIII"; "XIV"; "XV"; "XVI"; "XVII"; "XVIII"
        "XIX"; "XX"; "XXI"; "XXII"; "XXIII"; "XXIV"; "XXV"; "XXVI"; "XXVII"; "XXVIII"; "XXIX"; "XXX"
        "XXXI"; "XXXII"; "XXXIII"; "XXXIV"; "XXXV"; "XXXVI"; "XXXVII"; "XXXVIII"; "XXXIX" ]

let private ehPontuacao (trecho: string) = trecho.Length = 1 && "-/'’‘(){}[]\"“”:;,".Contains trecho
let private ehApostrofo (trecho: string) = trecho = "'" || trecho = "’" || trecho = "‘"
let private ehPalavra (trecho: string) =
    trecho |> Seq.exists (fun c -> not (Char.IsWhiteSpace c)) && not (ehPontuacao trecho)

let private maiusculaInicial (palavra: string) : string =
    let inicio = StringInfo.GetNextTextElementLength palavra
    let inicio = if Char.IsSurrogate palavra.[0] then inicio else 1
    palavra.Substring(0, inicio).ToUpperInvariant() + palavra.Substring(inicio).ToLowerInvariant()

/// Escreve cada palavra com inicial maiúscula, preposições e artigos em minúsculas
/// (menos a primeira palavra) e siglas, numerais romanos e designações de empresa
/// em maiúsculas. Junta os espaços repetidos. `lowerCaseWords` e `upperCaseWords`
/// substituem as duas listas.
///
/// Examples:
///     CapitalizeWithOptions "COMÉRCIO DE BEBIDAS LTDA" None None = "Comércio de Bebidas LTDA"
///     CapitalizeWithOptions "ana dos santos" (Some []) None = "Ana Dos Santos"
let CapitalizeWithOptions (value: string) (lowerCaseWords: string list option) (upperCaseWords: string list option) : string =
    let montar padrao (dobrar: string -> string) lista =
        defaultArg lista padrao |> List.filter (isNull >> not) |> List.map dobrar |> Set.ofList
    let minusculas = montar palavrasMinusculas (fun p -> p.ToLowerInvariant()) lowerCaseWords
    let maiusculas = montar palavrasMaiusculas (fun p -> p.ToUpperInvariant()) upperCaseWords

    let trechos = Regex.Split((if isNull value then "" else value.Trim()), @"(\s+|[-/'’‘(){}\[\]""“”:;,])")
    let trecho i = if i >= 0 && i < trechos.Length then trechos.[i] else ""
    let proximaPalavra i =
        seq { i + 1 .. trechos.Length - 1 } |> Seq.tryFind (fun j -> ehPalavra trechos.[j]) |> Option.defaultValue trechos.Length

    /// Se a próxima palavra vem ligada a esta (só espaço, hífen, barra ou
    /// apóstrofo entre as duas) e a designação que ela começa ("S/A").
    let olharAdiante i =
        let j = proximaPalavra i
        if j = trechos.Length then
            false, ""
        else
            let ligada =
                trechos.[i + 1 .. j - 1]
                |> Array.forall (fun t -> String.IsNullOrWhiteSpace t || t = "-" || t = "/" || ehApostrofo t)
            let depoisDaBarra = trechos.[j + 1 .. min (proximaPalavra j) (trechos.Length - 1)] |> String.concat ""
            ligada, (if depoisDaBarra.StartsWith '/' then trechos.[j] + depoisDaBarra else trechos.[j])

    let saida = ResizeArray<string>()
    let fimDaSaida quantidade = saida |> Seq.skip (max 0 (saida.Count - quantidade)) |> String.concat ""
    let mutable palavras = 0
    let mutable depoisDeHifen = false

    for i in 0 .. trechos.Length - 1 do
        let atual = trechos.[i]
        if atual = "" then
            ()
        elif String.IsNullOrWhiteSpace atual then
            saida.Add " "
            depoisDeHifen <- false
        elif ehPontuacao atual then
            let depoisDeDesignacao =
                saida.Count > 0 && List.contains (saida.[saida.Count - 1].ToUpperInvariant()) designacoesDeEmpresa
            saida.Add atual
            depoisDeHifen <- (atual = "-" || ehApostrofo atual) && not depoisDeDesignacao
        else
            let minuscula = atual.ToLowerInvariant()
            let maiuscula = atual.ToUpperInvariant()
            let composta = (fimDaSaida 2).ToUpperInvariant() + maiuscula
            let ligada, designacao = olharAdiante i

            // "ME" só é designação no fim ou antes de outra ("ME LTDA"), nunca em "diga-me",
            // mas sim em "LTDA-ME".
            let podeSerMaiuscula () =
                maiuscula <> "ME"
                || (not depoisDeHifen
                    && (designacao = ""
                        || (let seguinte = designacao.ToUpperInvariant()
                            ligada && List.contains seguinte designacoesDeEmpresa && maiusculas.Contains seguinte)))

            let ehPosicaoDeEstado () =
                (saida.Count > 0 && saida.[saida.Count - 1] = "/")
                || (designacao = ""
                    && (let escrito = String.concat "" saida
                        [ " - "; " – "; ", " ] |> List.exists (fun s -> escrito.EndsWith(s, StringComparison.Ordinal))))

            if composta <> maiuscula && maiusculas.Contains composta then
                let inicio = max 0 (saida.Count - 2)
                saida.RemoveRange(inicio, saida.Count - inicio)
                saida.Add composta
            elif minuscula.Length = 1 && ehApostrofo (trecho (i - 1)) then
                saida.Add minuscula
            elif minuscula = "d" && ehApostrofo (trecho (i + 1)) && ehPalavra (trecho (i + 2)) then
                saida.Add minuscula
            elif palavras > 0 && ligada && minusculas.Contains minuscula then
                saida.Add minuscula
            elif maiusculas.Contains maiuscula && podeSerMaiuscula () then
                saida.Add maiuscula
            elif siglasDosEstados.Contains maiuscula && ehPosicaoDeEstado () then
                saida.Add maiuscula
            else
                saida.Add(maiusculaInicial atual)
            palavras <- palavras + 1

    String.concat "" saida

/// Capitaliza uma string da forma como um nome, razão social ou endereço
/// brasileiro é escrito, sem necessidade de configuração.
///
/// Examples:
///     Capitalize "jose da silva" = "Jose da Silva"
///     Capitalize "empresa ltda" = "Empresa LTDA"
let Capitalize (value: string) : string =
    if String.IsNullOrEmpty value then
        ""
    else
        let colapsado = Regex.Replace(value.Trim(), @"\s+", " ")
        if colapsado = "" then
            ""
        else
            let palavras = colapsado.Split(' ')
            palavras
            |> Array.mapi (fun i palavra -> capitalizarPalavra palavra (i = 0) (i = palavras.Length - 1))
            |> String.concat " "

/// Letra básica de cada letra acentuada do português.
let private letrasSemAcento =
    Seq.zip "ÀÁÂÃÄÇÈÉÊËÌÍÎÏÑÒÓÔÕÖÙÚÛÜàáâãäçèéêëìíîïñòóôõöùúûü" "AAAAACEEEEIIIINOOOOOUUUUaaaaaceeeeiiiinooooouuuu"
    |> dict

/// Separa cada letra dos seus acentos (Unicode NFD). `Normalize` rejeita um texto
/// com um surrogate sem par, como um emoji cortado ao meio, e devolve o texto como
/// está no modo invariante de globalização, o padrão das imagens Alpine do .NET.
let private decompor (texto: string) : string =
    let decomposto =
        try
            texto.Normalize NormalizationForm.FormD
        with :? ArgumentException ->
            texto |> String.collect (fun c -> if Char.IsSurrogate c then string c else (string c).Normalize NormalizationForm.FormD)
    decomposto
    |> String.map (fun c ->
        match letrasSemAcento.TryGetValue c with
        | true, letra -> letra
        | false, _ -> c)

/// Remove marcas diacríticas (acentos, tis, cedilhas) de uma string,
/// decompondo cada caractere acentuado (Unicode NFD) e descartando toda
/// marca combinante (categoria Unicode M).
///
/// Examples:
///     RemoveAccents "São Paulo" = "Sao Paulo"
///     RemoveAccents "Açaí" = "Acai"
let RemoveAccents (value: string) : string =
    if isNull value then
        ""
    else
        decompor value
        |> Seq.filter (fun c -> CharUnicodeInfo.GetUnicodeCategory(c) <> UnicodeCategory.NonSpacingMark)
        |> Seq.toArray
        |> String
