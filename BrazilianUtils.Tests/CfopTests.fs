module BrazilianUtils.Tests.CfopTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("5102", "5.102")>]
[<InlineData(5102, "5.102")>]
[<InlineData("5.102", "5.102")>]
[<InlineData("51", "5.1")>]
[<InlineData("5", "5")>]
[<InlineData("", "")>]
[<InlineData(null, "")>]
[<InlineData("abc5102", "5.102")>]
[<InlineData("5102999", "5.102")>]
[<InlineData(-5102, "")>]
[<InlineData(5102.5, "")>]
[<InlineData(9007199254740992L, "")>]
let shouldFormat (value: obj) (esperado: string) =
    Assert.Equal(esperado, Cfop.Format value None)

[<Theory>]
[<InlineData("", "")>]
[<InlineData("2", "0.002")>]
[<InlineData("102", "0.102")>]
[<InlineData("5102", "5.102")>]
[<InlineData(102, "0.102")>]
[<InlineData(null, "")>]
[<InlineData(-5102, "")>]
let shouldFormatWithPad (value: obj) (esperado: string) =
    Assert.Equal(esperado, Cfop.Format value (Some true))
