module BrazilianUtils.Ie

open System.Text.RegularExpressions
open Helpers

let private digito (texto: string) (posicao: int) : int = int texto.[posicao] - int '0'

/// Soma dos dígitos multiplicados pelos pesos, um a um.
let private somarComPesos (pesos: int list) (corpo: string) : int =
    pesos |> List.mapi (fun i peso -> digito corpo i * peso) |> List.sum

/// Soma dos dígitos com os pesos de 2 a `maiorPeso`, da direita para a esquerda,
/// recomeçando em 2.
let private somar (maiorPeso: int) (corpo: string) : int =
    somarComPesos [ for i in corpo.Length - 1 .. -1 .. 0 -> 2 + i % (maiorPeso - 1) ] corpo

/// Módulo menos o resto; 10 ou mais viram 0.
let private complemento (modulo: int) (soma: int) : int =
    let resultado = modulo - soma % modulo
    if resultado >= 10 then 0 else resultado

/// Confere os dígitos finais, em que cada um é calculado com os anteriores.
let private terminaCom (quantidade: int) (calcular: string -> int) (ie: string) : bool =
    [ ie.Length - quantidade .. ie.Length - 1 ]
    |> List.forall (fun posicao -> digito ie posicao = calcular (ie.Substring(0, posicao)))

let private comecaCom (prefixos: string list) (ie: string) : bool =
    prefixos |> List.exists (fun prefixo -> ie.StartsWith(prefixo, System.StringComparison.Ordinal))

let private modulo11 (maiorPeso: int) (corpo: string) : int = somar maiorPeso corpo |> complemento 11

/// A regra mais comum: 9 dígitos, com um verificador de módulo 11.
let private comum (ie: string) : bool = ie.Length = 9 && terminaCom 1 (modulo11 9) ie

let private acreOuDistritoFederal (prefixos: string list) (ie: string) : bool =
    ie.Length = 13 && comecaCom prefixos ie && terminaCom 2 (modulo11 9) ie

let private amapa (ie: string) : bool =
    if ie.Length <> 9 || not (comecaCom [ "03" ] ie) then
        false
    else
        let corpo = ie.Substring(0, 8)
        let parcela, quandoOnze =
            match int corpo with
            | n when n >= 3000001 && n <= 3017000 -> 5, 0
            | n when n >= 3017001 && n <= 3019022 -> 9, 1
            | _ -> 0, 0
        let esperado =
            match 11 - (parcela + somar 9 corpo) % 11 with
            | 10 -> 0
            | 11 -> quandoOnze
            | outro -> outro
        digito ie 8 = esperado

/// O último dígito é calculado antes do penúltimo.
let private bahia (ie: string) : bool =
    if ie.Length <> 8 && ie.Length <> 9 then
        false
    else
        let modulo = if [ 6; 7; 9 ] |> List.contains (digito ie (ie.Length - 8)) then 11 else 10
        let corpo = ie.Substring(0, ie.Length - 2)
        let segundo = somar 10 corpo |> complemento modulo
        let primeiro = somar 10 $"{corpo}{segundo}" |> complemento modulo
        ie = $"{corpo}{primeiro}{segundo}"

let private goias (ie: string) : bool =
    if ie.Length <> 9 || not (comecaCom [ "10"; "11"; "15"; "20"; "21"; "22"; "23"; "24"; "25"; "26"; "27"; "28"; "29" ] ie) then
        false
    else
        let corpo = ie.Substring(0, 8)
        let numero = int corpo
        let verificador = digito ie 8
        if numero = 11094402 then
            verificador = 0 || verificador = 1
        elif somar 9 corpo % 11 = 1 && numero >= 10103105 && numero <= 10119997 then
            verificador = 1
        else
            verificador = modulo11 9 corpo

/// O primeiro verificador é o módulo 10 do número com um zero depois do
/// município; o segundo, um módulo 11.
let private minasGerais (ie: string) : bool =
    let calcular (corpo: string) =
        if corpo.Length = 12 then
            modulo11 11 corpo
        else
            let soma =
                corpo.Insert(3, "0")
                |> Seq.mapi (fun i c -> (int c - int '0') * (1 + i % 2))
                |> Seq.sumBy (fun produto -> produto / 10 + produto % 10)
            (10 - soma % 10) % 10
    ie.Length = 13 && terminaCom 2 calcular ie

let private matoGrosso (ie: string) : bool =
    (ie.Length = 9 || ie.Length = 11) && terminaCom 1 (modulo11 9) (ie.PadLeft(11, '0'))

/// O verificador de Rondônia e o da numeração antiga de Pernambuco: 10 e 11
/// viram 0 e 1.
let private onzeMenosResto (soma: int) : int = (11 - soma % 11) % 10

let private pernambuco (ie: string) : bool =
    match ie.Length with
    | 9 -> terminaCom 2 (modulo11 9) ie
    | 14 -> terminaCom 1 (somarComPesos [ 5; 4; 3; 2; 1; 9; 8; 7; 6; 5; 4; 3; 2 ] >> onzeMenosResto) ie
    | _ -> false

let private rioGrandeDoNorte (ie: string) : bool =
    (ie.Length = 9 || ie.Length = 10) && comecaCom [ "20" ] ie && terminaCom 1 (modulo11 10) ie

let private roraima (ie: string) : bool =
    ie.Length = 9
    && comecaCom [ "24" ] ie
    && terminaCom 1 (fun corpo -> somarComPesos [ 1..8 ] corpo % 9) ie

/// A inscrição de produtor rural tem um `P` e só o primeiro verificador.
let private saoPaulo (ie: string) : bool =
    let verificador pesos corpo = somarComPesos pesos corpo % 11 % 10
    let primeiro = verificador [ 1; 3; 4; 5; 6; 7; 8; 10 ]
    let segundo = verificador [ 3; 2; 10; 9; 8; 7; 6; 5; 4; 3; 2 ]
    if Regex.IsMatch(ie, @"\AP0[0-9]{11}\z") then
        digito ie 9 = primeiro (ie.Substring(1, 8))
    else
        Regex.IsMatch(ie, @"\A[0-9]{12}\z")
        && digito ie 8 = primeiro (ie.Substring(0, 8))
        && digito ie 11 = segundo (ie.Substring(0, 11))

/// A numeração antiga tem 11 dígitos, com o tipo da empresa, que não entra no
/// cálculo, no terceiro e no quarto.
let private tocantins (ie: string) : bool =
    match ie.Length with
    | 9 -> comum ie
    | 11 -> List.contains (ie.Substring(2, 2)) [ "01"; "02"; "03"; "99" ] && comum (ie.Remove(2, 2))
    | _ -> false

/// Regra de cada estado, pelos roteiros de crítica do SINTEGRA.
let private regras : Map<string, string -> bool> =
    Map.ofList
        [ "AC", acreOuDistritoFederal [ "01" ]
          "AL", (fun ie -> Regex.IsMatch(ie, @"\A24[03578]") && comum ie)
          "AM", comum
          "AP", amapa
          "BA", bahia
          "CE", comum
          "DF", acreOuDistritoFederal [ "07"; "08" ]
          "ES", comum
          "GO", goias
          "MA", (fun ie -> comecaCom [ "12" ] ie && comum ie)
          "MG", minasGerais
          "MS", (fun ie -> comecaCom [ "28"; "50" ] ie && comum ie)
          "MT", matoGrosso
          "PA", (fun ie -> comecaCom [ "15"; "75"; "76"; "77"; "78"; "79" ] ie && comum ie)
          "PB", comum
          "PE", pernambuco
          "PI", comum
          "PR", (fun ie -> ie.Length = 10 && terminaCom 2 (modulo11 7) ie)
          "RJ", (fun ie -> ie.Length = 8 && terminaCom 1 (modulo11 7) ie)
          "RN", rioGrandeDoNorte
          "RO", (fun ie -> ie.Length = 14 && terminaCom 1 (somar 9 >> onzeMenosResto) ie)
          "RR", roraima
          "RS", (fun ie -> ie.Length = 10 && terminaCom 1 (modulo11 9) ie)
          "SC", comum
          "SE", comum
          "SP", saoPaulo
          "TO", tocantins ]

/// Valida a Inscrição Estadual pela regra do estado: quantidade de dígitos,
/// prefixo e dígitos verificadores. A formatação é ignorada.
///
/// `state` é a sigla do estado, em maiúsculas ou minúsculas; uma sigla
/// desconhecida devolve false. São Paulo também aceita a inscrição de produtor
/// rural, que começa com `P`.
///
/// Examples:
///     IsValid "110.042.490.114" "SP" = true
///     IsValid "110.042.490.113" "SP" = false
let IsValid (value: string) (state: string) : bool =
    let uf = if isNull state then "" else state.Trim().ToUpperInvariant()
    match Map.tryFind uf regras with
    | None -> false
    | Some regra ->
        let texto = lerCodigo value
        regra (if uf = "SP" then (apenasAlfanumericos texto).ToUpperInvariant() else apenasDigitos texto)
