module BrazilianUtils.Tests.RegistroProfissionalTests

open Xunit
open BrazilianUtils

let private validar conselho estado valor =
    RegistroProfissional.IsValid { Value = valor; Council = conselho; State = estado }

[<Theory>]
[<InlineData("OAB", "123456/SP")>]
[<InlineData("CRM", "1234-rj")>]
[<InlineData("CRO", "12345/SP")>]
[<InlineData("CRO", "CRO-SP 12345-IS")>]
[<InlineData("CRO", "CRO-SP-TPD 1234-R")>]
[<InlineData("CRP", "06/12345")>]
[<InlineData("CRC", "SP-123456/O-3")>]
[<InlineData("CRC", "SP-123456/O-3 T-MG")>]
let shouldBeValid (conselho: string) (valor: string) = Assert.True(validar conselho None valor)

[<Theory>]
[<InlineData("OAB", "123456SP")>]
[<InlineData("CRM", "123456SP")>]
[<InlineData("CRO", "12345SP")>]
[<InlineData("CRP", "0612345")>]
[<InlineData("CRC", "SP123456O3")>]
let shouldNotRequirePunctuation (conselho: string) (valor: string) = Assert.True(validar conselho None valor)

[<Theory>]
[<InlineData("OAB", "123/SP")>]
[<InlineData("OAB", "123456/XX")>]
[<InlineData("OAB", "123456#SP")>]
[<InlineData("oab", "123456/SP")>]
[<InlineData("CREA", "123456/SP")>]
[<InlineData("CRO", "CRO-SP-TSB 1234-R")>]
[<InlineData("CRO", "CRO-SP-XYZ 1234")>]
[<InlineData("CRP", "00/12345")>]
[<InlineData("CRP", "25/12345")>]
[<InlineData("CRC", "SP-123456/O-3 T-XX")>]
[<InlineData(null, "123456/SP")>]
[<InlineData("OAB", null)>]
let shouldBeInvalid (conselho: string) (valor: string) = Assert.False(validar conselho None valor)

[<Fact>]
let shouldCheckTheExpectedState () =
    Assert.True(validar "OAB" (Some " sp ") "123456/SP")
    Assert.False(validar "OAB" (Some "RJ") "123456/SP")
    Assert.True(validar "CRP" (Some "RJ") "06/12345")
