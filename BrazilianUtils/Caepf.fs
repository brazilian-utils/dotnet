module BrazilianUtils.Caepf

open Helpers

let private pesosPrimeiroDigito = [ 5; 4; 3; 2; 9; 8; 7; 6; 5; 4; 3; 2 ]
let private pesosSegundoDigito = [ 6; 5; 4; 3; 2; 9; 8; 7; 6; 5; 4; 3; 2 ]

let private regraDigito digito =
    match digito with
    | 0 | 1 -> 0
    | _ -> 11 - digito

let private calcularDigito pesos valor =
    valor |> calculateModulus11 pesos |> regraDigito

/// Formata um CAEPF no padrão `000.000.000/000-00`, aplicando a máscara até onde os
/// dígitos alcançarem. Aceita texto ou número inteiro e não valida (use
/// `IsValid`). `pad` preenche com zeros à esquerda.
///
/// Examples:
///     FormatWithOptions "29311861000184" (Some true) = "293.118.610/001-84"
let FormatWithOptions (value: obj) (pad: bool option) : string = formatarCodigo "000.000.000/000-00" pad value

/// Formata um CAEPF no padrão `000.000.000/000-00`, aplicando a máscara até
/// onde os dígitos alcançarem.
///
/// Examples:
///     Format "29311861000184" = "293.118.610/001-84"
let Format (value: obj) : string = FormatWithOptions value None

let private formato = formatoDeDigitos [ 3; 3; 3; 3; 2 ]

/// Valida um CAEPF (Cadastro de Atividade Econômica da Pessoa Física): 14
/// dígitos, sendo os 12 primeiros a base (CPF do titular + 3 dígitos de
/// sequência) e os 2 últimos os dígitos verificadores, calculados no padrão
/// do CNPJ e então deslocados em 12 unidades (módulo 100).
///
/// Examples:
///     IsValid "29311861000184" = true
let IsValid (value: obj) : bool =
    let texto = (lerCodigo value).Trim()
    let digitos = if formato.IsMatch texto then stringToIntList texto else []
    if digitos.IsEmpty || not (isNotRepdigit digitos.[0..11]) then
        false
    else
        let baseNumero = digitos.[0..11]
        let digito1 = calcularDigito pesosPrimeiroDigito baseNumero
        let digito2 = calcularDigito pesosSegundoDigito (baseNumero @ [ digito1 ])
        let parEstiloCnpj = digito1 * 10 + digito2
        let parEsperado = (parEstiloCnpj + 12) % 100
        digitos.[12] = parEsperado / 10 && digitos.[13] = parEsperado % 10

/// Remove a formatação do CAEPF e mantém apenas dígitos, limitado a 14 dígitos.
let Parse (value: obj) : string = digitosDoCodigo 14 value
