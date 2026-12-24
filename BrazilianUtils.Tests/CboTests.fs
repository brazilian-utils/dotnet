module BrazilianUtils.Tests.CboTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("212405", "2124-05")>]
[<InlineData(212405, "2124-05")>]
[<InlineData("2124-05", "2124-05")>]
[<InlineData("999999", "9999-99")>]
[<InlineData("", "")>]
[<InlineData("2", "2")>]
[<InlineData("2124", "2124")>]
[<InlineData("21240", "2124-0")>]
[<InlineData(21, "21")>]
[<InlineData(10205, "1020-5")>]
[<InlineData("2124059999", "2124-05")>]
[<InlineData(null, "")>]
[<InlineData("abc212405", "2124-05")>]
[<InlineData("21.24/05", "2124-05")>]
[<InlineData(-212405, "")>]
[<InlineData(2124.05, "")>]
[<InlineData(9007199254740992L, "")>]
let shouldFormat (value: obj) (esperado: string) =
    Assert.Equal(esperado, Cbo.Format value None)

[<Theory>]
[<InlineData("", "")>]
[<InlineData("5", "0000-05")>]
[<InlineData("10205", "0102-05")>]
[<InlineData("212405", "2124-05")>]
[<InlineData(5, "0000-05")>]
[<InlineData(10205, "0102-05")>]
[<InlineData(null, "")>]
[<InlineData(-212405, "")>]
let shouldFormatWithPad (value: obj) (esperado: string) =
    Assert.Equal(esperado, Cbo.Format value (Some true))

[<Theory>]
[<InlineData("10205", "1020-5")>]
let shouldFormatWithoutPad (value: obj) (esperado: string) =
    Assert.Equal(esperado, Cbo.Format value (Some false))
