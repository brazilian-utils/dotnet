module BrazilianUtils.Tests.NbsTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("1.0101")>]
[<InlineData("1.01")>]
[<InlineData("1.0101.1")>]
[<InlineData("1.9999.99.99")>]
[<InlineData("1.0101.11.01")>]
[<InlineData("1.0101abc11.00")>]
[<InlineData("")>]
[<InlineData(-101011100)>]
[<InlineData("constructor")>]
[<InlineData("9.9999.99.99")>]
[<InlineData(101011100.5)>]
[<InlineData("10..101.11.00")>]
let shouldBeInvalid (value: obj) =
    Assert.False(Nbs.IsValid value)

[<Theory>]
[<InlineData("101011100")>]
[<InlineData("1.0101.11.00")>]
[<InlineData("1.2606.00.00")>]
[<InlineData(101011100)>]
[<InlineData("1..0101.11.00")>]
[<InlineData("  1.0101.11.00\n")>]
[<InlineData("1.0402.29.00")>]
[<InlineData("1.0403.29.00")>]
[<InlineData("1.0904.40.00")>]
[<InlineData("1.0101 - 11/.00")>]
let shouldBeValid (value: obj) =
    Assert.True(Nbs.IsValid value)

[<Theory>]
[<InlineData("1.0101.11.00", "101011100", "Serviços de construção de edificações residenciais de um e dois pavimentos")>]
[<InlineData("101011100", "101011100", "Serviços de construção de edificações residenciais de um e dois pavimentos")>]
[<InlineData(101011100, "101011100", "Serviços de construção de edificações residenciais de um e dois pavimentos")>]
[<InlineData(126050000, "126050000", "Serviços domésticos")>]
[<InlineData("  1.0101.11.00\n", "101011100", "Serviços de construção de edificações residenciais de um e dois pavimentos")>]
[<InlineData("1 0101 11 00", "101011100", "Serviços de construção de edificações residenciais de um e dois pavimentos")>]
[<InlineData("1-0101-11-00", "101011100", "Serviços de construção de edificações residenciais de um e dois pavimentos")>]
[<InlineData("1/0101/11/00", "101011100", "Serviços de construção de edificações residenciais de um e dois pavimentos")>]
[<InlineData("1.010111.00", "101011100", "Serviços de construção de edificações residenciais de um e dois pavimentos")>]
[<InlineData("1.0904.40.00", "109044000", "Serviços de retrocessão")>]
[<InlineData("1.0402.29.00", "104022900", "Serviços de transporte aquaviário nacional, exceto local, de passageiros não classificados em subposições anteriores")>]
[<InlineData("1.0402.11.10", "104021110", "Serviços de transporte rodoviário nacional, exceto local, prestados exclusivamente por meio de ônibus")>]
[<InlineData("1.1706.24.00", "117062400", "Serviços de distribuição de programas de televisão por assinatura, na modalidade \"pague por exibição\" (pay-per-view)")>]
[<InlineData("1..0101.11.00", "101011100", "Serviços de construção de edificações residenciais de um e dois pavimentos")>]
[<InlineData("1.0101 - 11/.00", "101011100", "Serviços de construção de edificações residenciais de um e dois pavimentos")>]
let shouldGet (value: obj) (code: string) (description: string) =
    let esperado : Nbs.NbsInfo option =
        Some
            { Code = code
              Description = description }
    Assert.Equal(esperado, Nbs.Get value)

[<Theory>]
[<InlineData("1.0402.11.11")>]
[<InlineData("1.01")>]
[<InlineData("1.0101")>]
[<InlineData("1.0101.1")>]
[<InlineData("1.9999.99.99")>]
[<InlineData("9.9999.99.99")>]
[<InlineData("1.0101abc11.00")>]
[<InlineData("10.101.11.00")>]
[<InlineData("1010111000")>]
[<InlineData("1,0101,11,00")>]
[<InlineData("")>]
[<InlineData(-101011100)>]
[<InlineData(101011100.5)>]
let shouldGetReturnNone (value: obj) =
    Assert.Equal(None, Nbs.Get value)

[<Theory>]
[<InlineData(-101011100, "")>]
[<InlineData("101011100", "1.0101.11.00")>]
[<InlineData(126050000, "1.2605.00.00")>]
[<InlineData("1.0101.11.00", "1.0101.11.00")>]
[<InlineData("999999999", "9.9999.99.99")>]
[<InlineData("1", "1")>]
[<InlineData("10", "1.0")>]
[<InlineData("10101", "1.0101")>]
[<InlineData("101011", "1.0101.1")>]
[<InlineData("1010111", "1.0101.11")>]
[<InlineData("10101110", "1.0101.11.0")>]
[<InlineData("abc101011100", "1.0101.11.00")>]
[<InlineData("1010111009", "1.0101.11.00")>]
[<InlineData("", "")>]
[<InlineData("abc", "")>]
[<InlineData(-1, "")>]
[<InlineData(1.5, "")>]
[<InlineData(1e+21, "")>]
let shouldFormat (value: obj) (esperado: string) =
    Assert.Equal(esperado, Nbs.Format value None)

[<Theory>]
[<InlineData("1", "0.0000.00.01")>]
[<InlineData("10101", "0.0001.01.01")>]
[<InlineData("101011100", "1.0101.11.00")>]
[<InlineData("", "")>]
[<InlineData("abc", "")>]
[<InlineData(1, "0.0000.00.01")>]
[<InlineData(-1, "")>]
let shouldFormatWithPad (value: obj) (esperado: string) =
    Assert.Equal(esperado, Nbs.Format value (Some true))

[<Theory>]
[<InlineData("10", "1.0")>]
let shouldFormatWithoutPad (value: obj) (esperado: string) =
    Assert.Equal(esperado, Nbs.Format value (Some false))

[<Theory>]
[<InlineData("1.0101.11.00", "101011100")>]
[<InlineData("1?ABC.0101-11/00abc", "101011100")>]
[<InlineData("1.0101.11.00999", "101011100")>]
[<InlineData(126050000, "126050000")>]
[<InlineData("1.01", "101")>]
[<InlineData("1", "1")>]
[<InlineData("", "")>]
[<InlineData(-1, "")>]
[<InlineData(1.5, "")>]
let shouldParse (value: obj) (esperado: string) =
    Assert.Equal(esperado, Nbs.Parse value)
