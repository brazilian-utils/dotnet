module BrazilianUtils.Tests.AreaCodeTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("3550308", 11)>]
[<InlineData("4122305", 47)>]
[<InlineData("3509502", 19)>]
[<InlineData("3304557", 21)>]
[<InlineData("1200401", 68)>]
[<InlineData("2605459", 81)>]
[<InlineData(3518800, 11)>]
[<InlineData(" 355-030-8 ", 11)>]
[<InlineData("3550308 SP", 11)>]
[<InlineData("3550308\u0663", 11)>] // o algarismo árabe não é lido
[<InlineData("5300108", 61)>]
[<InlineData("5212501", 61)>]
[<InlineData("5222203", 61)>]
[<InlineData("4213609", 42)>]
[<InlineData("4102604", 49)>]
let shouldGetByMunicipalityCode (code: obj) (esperado: int) =
    Assert.Equal(Some esperado, AreaCode.GetByMunicipalityCode code)

[<Theory>]
[<InlineData("0000000")>]
[<InlineData("355030")>]
[<InlineData("35503080")>]
[<InlineData("")>]
[<InlineData("SP")>]
[<InlineData(-3550308)>]
[<InlineData(355030.8)>]
let shouldGetByMunicipalityCodeReturnNone (code: obj) =
    Assert.Equal(None, AreaCode.GetByMunicipalityCode code)

[<Fact>]
let shouldHaveAnAreaCodeInUseForEveryMunicipality () =
    for municipio in Municipality.List None do
        let ddd = AreaCode.GetByMunicipalityCode municipio.Code
        let info = AreaCode.GetInfo (box ddd.Value)
        Assert.Contains(municipio.StateCode, info.Value.StateCodes)
