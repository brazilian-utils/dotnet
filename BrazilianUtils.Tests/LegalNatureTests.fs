module BrazilianUtils.Tests.LegalNatureTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("2076", "2070")>]
[<InlineData("304-2", "3069")>]
[<InlineData("5002", "5010")>]
let shouldGetLegacyLegalNature (code: string) (currentCode: string) =
    let natureza = (LegalNature.Get code).Value
    Assert.True natureza.Legacy
    Assert.Equal(Some currentCode, natureza.CurrentCode)
    Assert.False((LegalNature.List None).ContainsKey code)
