module BrazilianUtils.Tests.CnpjInfoTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("12.345.678/0001-95", "12345678", "0001", "95", true)>]
[<InlineData("12345678000195", "12345678", "0001", "95", true)>]
[<InlineData("12345678000276", "12345678", "0002", "76", false)>]
[<InlineData("00000001000136", "00000001", "0001", "36", true)>]
[<InlineData("  12 345 678 0002 76  ", "12345678", "0002", "76", false)>]
let shouldGetInfo (value: string) (root: string) (branch: string) (checkDigits: string) (isInitialHeadquarters: bool) =
    let esperado : Cnpj.CnpjInfo option =
        Some
            { Root = root
              Branch = branch
              CheckDigits = checkDigits
              IsInitialHeadquarters = isInitialHeadquarters }
    Assert.Equal(esperado, Cnpj.GetInfo value None)

[<Theory>]
[<InlineData("12.abc.345/01de-35", "12ABC345", "01DE", "35", false)>]
[<InlineData("12.345.678/0001-95", "12345678", "0001", "95", true)>]
[<InlineData("12.ABC.345/01DE-35", "12ABC345", "01DE", "35", false)>]
[<InlineData("12abc34501de35", "12ABC345", "01DE", "35", false)>]
[<InlineData("AB.12C.D34/0001-84", "AB12CD34", "0001", "84", true)>]
[<InlineData("AA345678/000A-29", "AA345678", "000A", "29", false)>]
[<InlineData("12.345.678/000A-08", "12345678", "000A", "08", false)>]
let shouldGetInfoVersion2 (value: string) (root: string) (branch: string) (checkDigits: string) (isInitialHeadquarters: bool) =
    let esperado : Cnpj.CnpjInfo option =
        Some
            { Root = root
              Branch = branch
              CheckDigits = checkDigits
              IsInitialHeadquarters = isInitialHeadquarters }
    Assert.Equal(esperado, Cnpj.GetInfo value (Some 2))

[<Theory>]
[<InlineData("12.ABC.345/01DE-35")>]
[<InlineData("12345678000190")>]
[<InlineData("00000000000000")>]
[<InlineData("1234567800019")>]
[<InlineData("123456780001955")>]
[<InlineData("12.345.678/0001-95x")>]
[<InlineData("12_345_678_0001_95")>]
[<InlineData("")>]
let shouldGetInfoReturnNone (value: string) =
    Assert.Equal(None, Cnpj.GetInfo value None)

[<Theory>]
[<InlineData("12345678000195", "12345678", "0001", "95", true)>]
let shouldGetInfoVersion3 (value: string) (root: string) (branch: string) (checkDigits: string) (isInitialHeadquarters: bool) =
    let esperado : Cnpj.CnpjInfo option =
        Some
            { Root = root
              Branch = branch
              CheckDigits = checkDigits
              IsInitialHeadquarters = isInitialHeadquarters }
    Assert.Equal(esperado, Cnpj.GetInfo value (Some 3))

[<Theory>]
[<InlineData("12.ABC.345/01DE-35")>]
let shouldGetInfoReturnNoneVersion1 (value: string) =
    Assert.Equal(None, Cnpj.GetInfo value (Some 1))

[<Theory>]
[<InlineData("12ABC34501DE34")>]
[<InlineData("12ABC34501DE3A")>]
[<InlineData("11111111111111")>]
let shouldGetInfoReturnNoneVersion2 (value: string) =
    Assert.Equal(None, Cnpj.GetInfo value (Some 2))
