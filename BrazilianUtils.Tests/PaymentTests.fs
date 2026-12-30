module BrazilianUtils.Tests.PaymentTests

open BrazilianUtils
open Xunit

let private contaValida banco agencia conta digito =
    BankAccount.IsValid { BankCode = banco; Agency = agencia; Account = conta; Digit = digito }

[<Theory>]
[<InlineData("001", "9823", "77574412", "3")>]
[<InlineData("001", "7499", "004302341", "X")>]
[<InlineData("001", "7499", "004.302.341", " x ")>]
[<InlineData("033", "6435", "13227014", "0")>]
[<InlineData("041", "2985", "743303669", "6")>]
[<InlineData("104", "3192", "67566290293", "2")>]
[<InlineData("104", "5913", "814553746202", "3")>]
[<InlineData("237", "3072", "6847132", "P")>]
[<InlineData("260", "6439", "84833", "5")>]
[<InlineData("341", "7554", "88828", "4")>]
[<InlineData("399", "1451", "800754", "5")>]
[<InlineData("745", "3149", "3597719042", "5")>]
[<InlineData("077", "1", "1", "0")>] // sem regra publicada
[<InlineData("422", "3334", "4684", "1")>] // regra genérica
[<InlineData("422", "3334", "4684", "79")>]
let shouldAcceptBankAccount (banco: string) (agencia: string) (conta: string) (digito: string) =
    Assert.True(contaValida banco agencia conta digito)

[<Theory>]
[<InlineData("001", "9823", "77574412", "4")>]
[<InlineData("001", "9823", "7757441", "3")>] // conta curta
[<InlineData("341", "755", "88828", "4")>] // agência curta
[<InlineData("077", "1", "1", "X")>]
[<InlineData("077", "1", "1", "10")>]
[<InlineData("999", "1234", "12345", "5")>] // banco sem código COMPE
[<InlineData("422", "3334", "4684", "78")>]
[<InlineData("422", "3334", "", "1")>]
[<InlineData(null, null, null, null)>]
let shouldRejectBankAccount (banco: string) (agencia: string) (conta: string) (digito: string) =
    Assert.False(contaValida banco agencia conta digito)

[<Theory>]
[<InlineData("BR4600000000000010001234567C1", true)>]
[<InlineData("br46 0000 0000 0000 1000 1234 567c 1", true)>]
[<InlineData("BR46 00000 000 0000 1000 1234 567C 1", false)>] // grupo de 5
[<InlineData("BR4500000000000010001234567C1", false)>]
[<InlineData("DE4600000000000010001234567C1", false)>]
[<InlineData(null, false)>]
let shouldValidateIban (value: string) (esperado: bool) = Assert.Equal(esperado, Iban.IsValid value)

[<Theory>]
[<InlineData("4111 1111 1111 1111", true)>]
[<InlineData("4111 1111 1111 1111 ", true)>]
[<InlineData("-4111 1111 1111 1111", false)>]
[<InlineData("4111111111111112", false)>]
[<InlineData("0000000000000000", false)>]
[<InlineData(4111111111111111L, true)>]
[<InlineData(null, false)>]
let shouldValidateCreditCard (value: obj) (esperado: bool) = Assert.Equal(esperado, CreditCard.IsValid value)

[<Theory>]
[<InlineData("12.abc.345/01de-35", "cnpj", "12ABC34501DE35")>]
[<InlineData("529.982.247-25", "cpf", "52998224725")>]
[<InlineData("(11) 98765-4321", "phone", "+5511987654321")>]
[<InlineData("Fulano@Example", "email", "fulano@example")>]
[<InlineData(" 123E4567-e12b-12d1-a456-426655440000 ", "evp", "123e4567-e12b-12d1-a456-426655440000")>]
let shouldGetPixKey (value: string) (tipo: string) (normalizada: string) =
    let esperado : PixKey.PixKeyInfo option = Some { Type = tipo; Value = normalizada }
    Assert.Equal(esperado, PixKey.GetInfo value)

[<Theory>]
[<InlineData("(11) 3333-4444")>] // telefone fixo
[<InlineData("a&b@example.com")>]
[<InlineData("tel 11987654321")>]
[<InlineData("")>]
[<InlineData(null)>]
let shouldNotGetPixKey (value: string) = Assert.Equal(None, PixKey.GetInfo value)
