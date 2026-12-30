module BrazilianUtils.Tests.SuframaTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("123456789")>]
[<InlineData("12.3456.789")>]
[<InlineData("10001018")>]
[<InlineData("010001018")>]
[<InlineData("101234015")>]
[<InlineData("205678106")>]
[<InlineData("601234308")>]
[<InlineData("20.5678.10-6")>]
[<InlineData("20 5678 10 6")>]
[<InlineData("1.0001.018")>]
[<InlineData("100000010")>]
[<InlineData("600001300")>]
[<InlineData("100000061")>]
[<InlineData(" 20--5678//10 6 ")>]
let shouldBeValid (value: string) =
    Assert.True(Suframa.IsValid value)

[<Theory>]
[<InlineData("001234560")>]
[<InlineData("")>]
[<InlineData("   ")>]
[<InlineData("1234567")>]
[<InlineData("0001018")>]
[<InlineData("1234567899")>]
[<InlineData("1234567090")>]
[<InlineData("12345678A9")>]
[<InlineData("12#3456#789")>]
[<InlineData("abcdefghi")>]
[<InlineData("123456780")>]
[<InlineData("205678105")>]
[<InlineData("10001019")>]
[<InlineData("100000011")>]
[<InlineData("600001301")>]
[<InlineData("000000000")>]
[<InlineData("000000019")>]
[<InlineData("01234560")>]
[<InlineData("(12)3456789")>]
[<InlineData("12,3456,789")>]
[<InlineData("12*3456*789")>]
[<InlineData("1.23456789")>]
[<InlineData("123.456.789")>]
[<InlineData("-123456789")>]
[<InlineData("123456789.")>]
[<InlineData("123456788")>]
let shouldBeInvalid (value: string) =
    Assert.False(Suframa.IsValid value)

[<Theory>]
[<InlineData("123456789", "12.3456.789")>]
[<InlineData("10001018", "10.0010.18")>]
[<InlineData(-101234567, "")>]
[<InlineData("", "")>]
[<InlineData("2", "2")>]
[<InlineData("205", "20.5")>]
[<InlineData("205678", "20.5678")>]
[<InlineData("2056781", "20.5678.1")>]
[<InlineData("205678106", "20.5678.106")>]
[<InlineData("20.5678.10-6", "20.5678.106")>]
[<InlineData("20#Error*&@#5678#Char!106", "20.5678.106")>]
[<InlineData(205, "20.5")>]
[<InlineData(205678106, "20.5678.106")>]
[<InlineData(10001018, "10.0010.18")>]
[<InlineData("205678106999", "20.5678.106")>]
[<InlineData(-1, "")>]
[<InlineData(1.5, "")>]
[<InlineData(9007199254740992L, "")>]
let shouldFormat (value: obj) (esperado: string) =
    Assert.Equal(esperado, Suframa.Format value None)

[<Theory>]
[<InlineData("10001018", "01.0001.018")>]
[<InlineData(10001018, "01.0001.018")>]
[<InlineData("1", "00.0000.001")>]
[<InlineData("205678106", "20.5678.106")>]
[<InlineData(-101234567, "")>]
[<InlineData("", "")>]
[<InlineData("abc", "")>]
let shouldFormatWithPad (value: obj) (esperado: string) =
    Assert.Equal(esperado, Suframa.Format value (Some true))

[<Theory>]
[<InlineData("10001018", "10.0010.18")>]
let shouldFormatWithoutPad (value: obj) (esperado: string) =
    Assert.Equal(esperado, Suframa.Format value (Some false))

[<Theory>]
[<InlineData("12.3456.789", "123456789")>]
[<InlineData("20.5678.10-6", "205678106")>]
[<InlineData("123456789", "123456789")>]
[<InlineData("10001018", "10001018")>]
[<InlineData(123456789, "123456789")>]
[<InlineData("12#Error*&@#3456#Char!789", "123456789")>]
[<InlineData("123456789123", "123456789")>]
[<InlineData("", "")>]
[<InlineData(10123456.7, "")>]
[<InlineData(-1, "")>]
[<InlineData(9007199254740992L, "")>]
let shouldParse (value: obj) (esperado: string) =
    Assert.Equal(esperado, Suframa.Parse value)

[<Fact>]
let shouldGenerateValidSuframa () =
    for _ in 1..200 do
        let gerado = Suframa.Generate()
        Assert.Matches("^[0-9]{9}$", gerado)
        Assert.True(Suframa.IsValid gerado)
