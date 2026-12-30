module BrazilianUtils.Cno

open Helpers

// O CNO substituiu o CEI para obras de construção civil e manteve a mesma
// numeração e regra de dígito verificador.
let private pesos = [ 7; 4; 1; 8; 5; 2; 1; 6; 3; 7; 4 ]

let private calcularDigitoVerificador (baseNumero: int list) : int =
    let soma =
        List.zip baseNumero pesos
        |> List.sumBy (fun (digito, peso) -> digito * peso)
    let dezenas = (soma / 10) % 10
    let unidades = soma % 10
    let somaParcial = dezenas + unidades
    let digitoUnidades = somaParcial % 10
    (10 - digitoUnidades) % 10

/// Formata um CNO no padrão `00.000.00000/00`, aplicando a máscara até onde os
/// dígitos alcançarem. Aceita texto ou número inteiro e não valida (use
/// `IsValid`). `pad` preenche com zeros à esquerda.
///
/// Examples:
///     FormatWithOptions "11583002498" (Some true) = "01.158.30024/98"
let FormatWithOptions (value: obj) (pad: bool option) : string = formatarCodigo "00.000.00000/00" pad value

/// Formata um CNO no padrão `00.000.00000/00` (a numeração do CEI),
/// aplicando a máscara até onde os dígitos alcançarem.
///
/// Examples:
///     Format "111130137368" = "11.113.01373/68"
let Format (value: obj) : string = FormatWithOptions value None

let private formato = formatoDeDigitos [ 2; 3; 5; 2 ]

/// Valida um CNO (Cadastro Nacional de Obras): mesmas regras do CEI.
///
/// Examples:
///     IsValid "110840168062" = true
let IsValid (value: obj) : bool =
    let texto = (lerCodigo value).Trim()
    if not (formato.IsMatch texto) then
        false
    else
        let digitos = stringToIntList texto
        isNotRepdigit digitos && calcularDigitoVerificador digitos.[0..10] = digitos.[11]

/// Remove a formatação do CNO e mantém apenas dígitos, limitado a 12 dígitos.
let Parse (value: obj) : string = digitosDoCodigo 12 value
