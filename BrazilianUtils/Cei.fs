module BrazilianUtils.Cei

open Helpers

let private pesos = [ 7; 4; 1; 8; 5; 2; 1; 6; 3; 7; 4 ]

/// Calcula o dígito verificador do CEI a partir dos 11 dígitos-base: soma
/// ponderada, soma as dezenas da soma às suas unidades, e devolve o
/// complemento a 10 do dígito de unidades resultante (10 vira 0).
let private calcularDigitoVerificador (baseNumero: int list) : int =
    let soma =
        List.zip baseNumero pesos
        |> List.sumBy (fun (digito, peso) -> digito * peso)
    let dezenas = (soma / 10) % 10
    let unidades = soma % 10
    let somaParcial = dezenas + unidades
    let digitoUnidades = somaParcial % 10
    (10 - digitoUnidades) % 10

/// Formata um CEI no padrão `00.000.00000/00`, aplicando a máscara até onde os
/// dígitos alcançarem. Aceita texto ou número inteiro e não valida (use
/// `IsValid`). `pad` preenche com zeros à esquerda.
///
/// Examples:
///     FormatWithOptions "11583002498" (Some true) = "01.158.30024/98"
let FormatWithOptions (value: obj) (pad: bool option) : string = formatarCodigo "00.000.00000/00" pad value

/// Formata um CEI no padrão usual `00.000.00000/00`, aplicando a máscara até
/// onde os dígitos alcançarem.
///
/// Examples:
///     Format "277297118187" = "27.729.71181/87"
let Format (value: obj) : string = FormatWithOptions value None

let private formato = formatoDeDigitos [ 2; 3; 5; 2 ]

/// Valida um CEI (Cadastro Específico do INSS): 12 dígitos, 11 dígitos-base
/// e um dígito verificador. Um valor cujos dígitos são todos iguais é
/// rejeitado.
///
/// Examples:
///     IsValid "277297118187" = true
let IsValid (value: obj) : bool =
    let texto = (lerCodigo value).Trim()
    if not (formato.IsMatch texto) then
        false
    else
        let digitos = stringToIntList texto
        isNotRepdigit digitos && calcularDigitoVerificador digitos.[0..10] = digitos.[11]

/// Remove a formatação do CEI e mantém apenas dígitos, limitado a 12 dígitos.
let Parse (value: obj) : string = digitosDoCodigo 12 value
