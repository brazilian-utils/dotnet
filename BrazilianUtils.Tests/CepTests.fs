module BrazilianUtils.Tests.CepTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("92990000")>]
[<InlineData("92990-000")>]
let shouldBeValid cep =
    cep
    |> Cep.IsValid
    |> Assert.True

[<Theory>]
[<InlineData("")>]
[<InlineData(null)>]
[<InlineData("9299000")>]
[<InlineData("929900000")>]
[<InlineData("92990-32")>]
let shouldBeInvalid cep =
    cep
    |> Cep.IsValid
    |> Assert.False

[<Theory>]
[<InlineData"92990000">]
[<InlineData"92990-000">]
let shouldFormattedStringMatchRegex cep =
    Assert.Matches(@"^\d{5}-\d{3}$", Cep.Format cep)

[<Theory>]
[<InlineData"">]
[<InlineData"1">]
[<InlineData"1234">]
let formatShouldNotThrowOnShortInput cep =
    // Regressão: Format lançava ArgumentOutOfRangeException para menos de 5 caracteres.
    Cep.Format cep |> ignore

[<Theory>]
[<InlineData("01310-100", "SP")>]
[<InlineData("72800-000", "GO")>]
[<InlineData(20040020, "RJ")>]
[<InlineData("92.500-000", "RS")>]
[<InlineData("70 040 010", "DF")>]
[<InlineData(" 01310-100 ", "SP")>]
[<InlineData("69300-000", "RR")>]
[<InlineData("69050000", "AM")>]
[<InlineData("69650000", "AM")>]
[<InlineData("72799999", "DF")>]
[<InlineData("73350000", "DF")>]
[<InlineData("72900000", "GO")>]
[<InlineData("73700000", "GO")>]
[<InlineData("74000000", "GO")>]
[<InlineData("10000000", "SP")>]
[<InlineData("01000000", "SP")>]
[<InlineData("68899999", "PA")>]
[<InlineData("68900000", "AP")>]
[<InlineData("69900000", "AC")>]
[<InlineData("76800000", "RO")>]
[<InlineData("78899999", "MT")>]
[<InlineData("79000000", "MS")>]
[<InlineData("99999999", "RS")>]
let shouldGetState (cep: obj) (uf: string) =
    Assert.Equal(Some uf, Cep.GetState cep |> Option.map (fun e -> e.Code))

[<Theory>]
[<InlineData("78900-000")>]
[<InlineData("00000000")>]
[<InlineData("00999999")>]
[<InlineData("78950000")>]
[<InlineData("78999999")>]
[<InlineData("12345")>]
[<InlineData("013101000")>]
[<InlineData("")>]
[<InlineData("abc01310100")>]
[<InlineData("01310-10a")>]
[<InlineData("CEP 01310-100")>]
[<InlineData("__proto__")>]
[<InlineData(1310100)>]
[<InlineData(-20040020)>]
[<InlineData(2004002.5)>]
[<InlineData(null)>]
let shouldGetStateReturnNone (cep: obj) =
    Assert.Equal(None, Cep.GetState cep)
