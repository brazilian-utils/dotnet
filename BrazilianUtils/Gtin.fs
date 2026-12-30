module BrazilianUtils.Gtin

open System
open Helpers

type GtinInfo =
    { Type: string
      Length: int
      Prefix: string
      IsBrazilian: bool
      IsRestrictedCirculation: bool
      CheckDigit: int }

let private tamanhos = [ 8; 12; 13; 14 ]

/// Prefixos GS1 da GS1 Brasil.
let private prefixosBrasil = [ "789"; "790" ]

/// Dígito verificador GS1 (módulo 10, pesos 3 e 1 a partir da direita).
let internal calcularDigitoGs1 (corpo: string) : int =
    let soma =
        corpo
        |> Seq.rev
        |> Seq.mapi (fun i c -> charToInt c * (if i % 2 = 0 then 3 else 1))
        |> Seq.sum
    (10 - soma % 10) % 10

/// Valida um GTIN (código de barras EAN/UPC) de 8, 12, 13 ou 14 dígitos pelo
/// dígito verificador GS1. `lengths` restringe os tamanhos aceitos.
///
/// Aceita apenas dígitos (espaços nas pontas são ignorados) e rejeita um código
/// só de zeros.
///
/// Examples:
///     IsValid "7891000315507" None = true
///     IsValid "7891000315507" (Some [ 8 ]) = false
let IsValid (value: string) (lengths: int list option) : bool =
    if isNull value then
        false
    else
        let digitos = value.Trim()
        let aceitos = defaultArg lengths tamanhos
        List.contains digitos.Length tamanhos
        && List.contains digitos.Length aceitos
        && digitos |> Seq.forall Char.IsAsciiDigit
        && digitos |> Seq.exists ((<>) '0')
        && calcularDigitoGs1 (digitos.Substring(0, digitos.Length - 1)) = charToInt digitos.[digitos.Length - 1]

/// Extrai os campos de um GTIN: a estrutura (`GTIN-8`, `GTIN-12`, `GTIN-13` ou
/// `GTIN-14`), o prefixo GS1, se o prefixo é da GS1 Brasil (789 ou 790), se é
/// de circulação restrita (uso interno) e o dígito verificador. Devolve None
/// quando o GTIN é inválido.
///
/// O prefixo diz qual organização GS1 licenciou o número, não o país de origem
/// do produto.
let GetInfo (value: string) : GtinInfo option =
    if not (IsValid value None) then
        None
    else
        let digitos = value.Trim()
        let normalizado = digitos.PadLeft(14, '0')
        // Um GTIN-8 em 14 dígitos tem 5 zeros depois do dígito indicador.
        let ehGs1De8 = normalizado.Substring(1, 5) = "00000"
        let prefixo = normalizado.Substring((if ehGs1De8 then 6 else 1), 3)
        let restrito =
            if ehGs1De8 then
                prefixo.[0] = '0' || prefixo.[0] = '2'
            else
                prefixo.StartsWith("02", StringComparison.Ordinal)
                || prefixo.StartsWith("04", StringComparison.Ordinal)
                || prefixo.[0] = '2'
        Some
            { Type = sprintf "GTIN-%d" digitos.Length
              Length = digitos.Length
              Prefix = prefixo
              IsBrazilian = List.contains prefixo prefixosBrasil
              IsRestrictedCirculation = restrito
              CheckDigit = charToInt digitos.[digitos.Length - 1] }
