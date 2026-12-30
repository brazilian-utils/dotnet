module BrazilianUtils.Tests.CstTests

open BrazilianUtils
open Xunit

[<Fact>]
let singleDigitZeroShouldBeValid () =
    Cst.IsValid (box "0") None
    |> Assert.True

[<Theory>]
// Regressão: um único dígito era interpretado como a origem do ICMS (com
// Tabela B "00"), quando deveria ser interpretado como o último dígito da
// forma de 3 dígitos, com origem fixa em 0.
[<InlineData("1")>]
[<InlineData("5")>]
[<InlineData("9")>]
let singleDigitOtherThanZeroShouldBeInvalid (value: string) =
    Cst.IsValid (box value) None
    |> Assert.False

[<Theory>]
[<InlineData("61", "icms")>]
[<InlineData("802", "icms")>]
[<InlineData("0-60", "icms")>]
[<InlineData("99", "ipi")>]
[<InlineData("98", "cofins")>]
let shouldBeValidForTax (value: string) (tax: string) = Assert.True(Cst.IsValid value (Some tax))

[<Theory>]
[<InlineData("960", "icms")>]
[<InlineData("060", "ipi")>]
[<InlineData("98", "ipi")>]
[<InlineData("0", "pis")>]
let shouldBeInvalidForTax (value: string) (tax: string) = Assert.False(Cst.IsValid value (Some tax))
