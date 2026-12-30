module BrazilianUtils.Tests.CstIbsCbsTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData(10)>]
[<InlineData("000")>]
[<InlineData("410")>]
[<InlineData("830")>]
[<InlineData(200)>]
[<InlineData(0)>]
[<InlineData("0")>]
[<InlineData("11")>]
[<InlineData(" 410 ")>]
[<InlineData("220")>]
let shouldBeValid (value: obj) =
    Assert.True(CstIbsCbs.IsValid value)

[<Theory>]
[<InlineData("100")>]
[<InlineData("999")>]
[<InlineData(20)>]
[<InlineData("060")>]
[<InlineData("49")>]
[<InlineData("0000")>]
[<InlineData("200001")>]
[<InlineData("cst200")>]
[<InlineData("2.00")>]
[<InlineData("200\n1")>]
[<InlineData("")>]
[<InlineData("   ")>]
[<InlineData(-200)>]
[<InlineData(20.5)>]
[<InlineData("constructor")>]
let shouldBeInvalid (value: obj) =
    Assert.False(CstIbsCbs.IsValid value)

[<Theory>]
[<InlineData(410, "410", "Imunidade e não incidência")>]
[<InlineData("000", "000", "Tributação integral")>]
[<InlineData(620, "620", "Tributação monofásica")>]
[<InlineData("200", "200", "Alíquota reduzida")>]
[<InlineData("011", "011", "Tributação com alíquotas uniformes reduzidas")>]
[<InlineData("820", "820", "Tributação em documento específico")>]
[<InlineData("222", "222", "Redução de base de cálculo")>]
[<InlineData("515", "515", "Diferimento com redução de alíquota")>]
[<InlineData("811", "811", "Ajustes")>]
[<InlineData(10, "010", "Tributação com alíquotas uniformes")>]
[<InlineData("10", "010", "Tributação com alíquotas uniformes")>]
[<InlineData(" 010 ", "010", "Tributação com alíquotas uniformes")>]
[<InlineData(0, "000", "Tributação integral")>]
let shouldGet (value: obj) (code: string) (description: string) =
    let esperado : CstIbsCbs.CstIbsCbsInfo option =
        Some
            { Code = code
              Description = description }
    Assert.Equal(esperado, CstIbsCbs.Get value)

[<Theory>]
[<InlineData("100")>]
[<InlineData("060")>]
[<InlineData("0000")>]
[<InlineData("200001")>]
[<InlineData("cst200")>]
[<InlineData("2-00")>]
[<InlineData("")>]
[<InlineData("__proto__")>]
[<InlineData(-200)>]
[<InlineData(20.5)>]
let shouldGetReturnNone (value: obj) =
    Assert.Equal(None, CstIbsCbs.Get value)
