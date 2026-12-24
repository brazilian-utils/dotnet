module BrazilianUtils.Tests.CpfInfoTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("123.456.789-09", "12345678", "9", "PR SC", "09")>]
[<InlineData("12345678909", "12345678", "9", "PR SC", "09")>]
[<InlineData("40152673113", "40152673", "1", "DF GO MT MS TO", "13")>]
[<InlineData("73091462200", "73091462", "2", "AC AP AM PA RO RR", "00")>]
[<InlineData("20581746317", "20581746", "3", "CE MA PI", "17")>]
[<InlineData("91827364483", "91827364", "4", "AL PB PE RN", "83")>]
[<InlineData("56473829598", "56473829", "5", "BA SE", "98")>]
[<InlineData("37192048631", "37192048", "6", "MG", "31")>]
[<InlineData("84620513717", "84620513", "7", "ES RJ", "17")>]
[<InlineData("15937264819", "15937264", "8", "SP", "19")>]
[<InlineData("60248175920", "60248175", "9", "PR SC", "20")>]
[<InlineData("48301692065", "48301692", "0", "RS", "65")>]
[<InlineData("280012389-38", "28001238", "9", "PR SC", "38")>]
[<InlineData(" 111 444 777 35\n", "11144477", "7", "ES RJ", "35")>]
let shouldGetInfo (value: string) (baseDoCpf: string) (regiao: string) (estados: string) (digitos: string) =
    let esperado : Cpf.CpfInfo option =
        Some
            { Base = baseDoCpf
              FiscalRegion = regiao
              States = estados.Split(' ') |> Array.toList
              CheckDigits = digitos }
    Assert.Equal(esperado, Cpf.GetInfo value)

[<Theory>]
[<InlineData("12345678900")>]
[<InlineData("00000000000")>]
[<InlineData("111.111.111-11")>]
[<InlineData("1234567890")>]
[<InlineData("123456789090")>]
[<InlineData("123.456.789-09a")>]
[<InlineData("123_456_789_09")>]
[<InlineData("")>]
[<InlineData("__proto__")>]
let shouldGetInfoReturnNone (value: string) =
    Assert.Equal(None, Cpf.GetInfo value)
