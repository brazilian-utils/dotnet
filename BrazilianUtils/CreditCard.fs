module BrazilianUtils.CreditCard

open System.Text.RegularExpressions
open Helpers

/// Aplica o algoritmo de Luhn sobre a lista de dígitos (da esquerda para a
/// direita) e devolve se o total é múltiplo de 10.
let private algoritmoLuhn (digitos: int list) : bool =
    digitos
    |> List.rev
    |> List.mapi (fun i digito ->
        if i % 2 = 1 then
            let dobrado = digito * 2
            if dobrado > 9 then dobrado - 9 else dobrado
        else
            digito)
    |> List.sum
    |> fun soma -> soma % 10 = 0

/// Valida um número de cartão de pagamento (crédito ou débito) pelo
/// algoritmo de Luhn: 12 a 19 dígitos e dígito verificador correto.
///
/// Não faz detecção de bandeira, faixa de emissor, validade ou CVV. Um
/// número cujos dígitos são todos iguais é rejeitado mesmo passando no Luhn.
///
/// Aceita string ou número inteiro, com espaço, `.`, `-` e `/` entre os dígitos.
let IsValid (value: obj) : bool =
    let texto = (lerCodigo value).Trim()
    let digitos = stringToIntList texto
    Regex.IsMatch(texto, @"\A[0-9]+(?:[\s.\-/]+[0-9]+)*\z")
    && digitos.Length >= 12
    && digitos.Length <= 19
    && isNotRepdigit digitos
    && algoritmoLuhn digitos
