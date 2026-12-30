module BrazilianUtils.Tests.MunicipalityTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("Conceição do Coité", "Ba", "2908408")>]
[<InlineData("conceicao do coite", "BA", "2908408")>]
[<InlineData("CONCEIÇÃO DO COITÉ", "BA", "2908408")>]
[<InlineData("São Paulo", "SP", "3550308")>]
[<InlineData("sao paulo", "sp", "3550308")>]
[<InlineData("  sao  paulo ", "SP", "3550308")>]
[<InlineData("sao\tpaulo", "SP", "3550308")>]
[<InlineData("Ceara-Mirim", "RN", "2402600")>]
[<InlineData("Paßos", "MG", "3147907")>]
[<InlineData("São Paulo", " Sp ", "3550308")>]
[<InlineData("Bom Jesus", "PI", "2201903")>]
[<InlineData("Bom Jesus", "RS", "4302303")>]
[<InlineData("Ribeirãozinho do Maranhão", "MA", "2104552")>]
[<InlineData("Santa Bárbara d'Oeste", "SP", "3545803")>]
[<InlineData("Santa Bárbara d’Oeste", "SP", "3545803")>]
[<InlineData("Santa Bárbara d‘Oeste", "SP", "3545803")>]
[<InlineData("Santa Bárbara d´Oeste", "SP", "3545803")>]
[<InlineData("santa barbara d`oeste", "sp", "3545803")>]
let shouldGetCodeByName (municipalityName: string) (stateCode: string) (esperado: string) =
    Assert.Equal(Some esperado, Municipality.GetCodeByName municipalityName stateCode)

[<Theory>]
[<InlineData("saopaulo", "SP")>]
[<InlineData("São Paulo", "RJ")>]
[<InlineData("Município Inexistente", "RS")>]
[<InlineData("São Paulo", "XX")>]
[<InlineData("São Paulo", "")>]
[<InlineData("São Paulo", "SPX")>]
[<InlineData("", "SP")>]
[<InlineData("   ", "SP")>]
[<InlineData(null, "SP")>]
[<InlineData("São Paulo", null)>]
let shouldGetCodeByNameReturnNone (municipalityName: string) (stateCode: string) =
    Assert.Equal(None, Municipality.GetCodeByName municipalityName stateCode)

[<Fact>]
let shouldGetCodeByNameForEveryMunicipality () =
    for municipio in Municipality.List None do
        Assert.Equal(Some municipio.Code, Municipality.GetCodeByName municipio.Name municipio.StateCode)

// Primeiro o estado-sede do DDD (61: DF antes de GO), depois os demais, por nome.
[<Theory>]
[<InlineData("(61)", "5300108 5200258 5204003 5205497 5206206 5208004 5212501 5215231 5215603 5217609 5219753 5221858 5222203")>]
[<InlineData(68, "1200013 1200054 1200104 1200138 1200179 1200203 1200252 1200302 1200328 1200336 1200344 1200351 1200385 1200807 1200393 1200401 1200427 1200435 1200500 1200450 1200609 1200708")>]
[<InlineData("95", "1400050 1400027 1400100 1400159 1400175 1400209 1400233 1400282 1400308 1400407 1400456 1400472 1400506 1400605 1400704")>]
[<InlineData("(0xx95)", "1400050 1400027 1400100 1400159 1400175 1400209 1400233 1400282 1400308 1400407 1400456 1400472 1400506 1400605 1400704")>]
let shouldListByAreaCode (areaCode: obj) (codigos: string) =
    let resultado = Municipality.ListByAreaCode areaCode |> List.map (fun m -> m.Code)
    Assert.Equal<string list>(codigos.Split(' ') |> Array.toList, resultado)

[<Theory>]
[<InlineData("20")>]
[<InlineData("")>]
[<InlineData("DDD")>]
[<InlineData(-11)>]
[<InlineData(1.1)>]
let shouldListByAreaCodeBeEmpty (areaCode: obj) =
    Assert.Empty(Municipality.ListByAreaCode areaCode)

// O algarismo árabe não é lido.
[<Theory>]
[<InlineData("3550308")>]
[<InlineData("3550308\u0663 SP")>]
let shouldGetByCode (code: string) =
    Assert.Equal(Some "São Paulo", Municipality.GetByCode code |> Option.map (fun m -> m.Name))
