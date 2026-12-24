module BrazilianUtils.Tests.ServiceItemTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("3.01")>]
[<InlineData("99.01")>]
[<InlineData("17.07")>]
[<InlineData("010101")>]
[<InlineData("1.1")>]
[<InlineData("")>]
[<InlineData(1.01)>]
[<InlineData("constructor")>]
[<InlineData("7.14")>]
[<InlineData("7.15")>]
[<InlineData("13.01")>]
[<InlineData(-101)>]
[<InlineData("1_01")>]
[<InlineData("1,01")>]
[<InlineData("1.01.01")>]
let shouldBeInvalid (value: obj) =
    Assert.False(ServiceItem.IsValid value)

[<Theory>]
[<InlineData("1.01")>]
[<InlineData("17.25")>]
[<InlineData("40.01")>]
[<InlineData("01.01")>]
[<InlineData("0101")>]
[<InlineData(101)>]
[<InlineData("101")>]
[<InlineData("1-01")>]
[<InlineData("  1.01\n")>]
[<InlineData("11.05")>]
[<InlineData("1 01")>]
[<InlineData("1..01")>]
[<InlineData("1/01")>]
let shouldBeValid (value: obj) =
    Assert.True(ServiceItem.IsValid value)

[<Theory>]
[<InlineData("1.01", "1.01", "Análise e desenvolvimento de sistemas.")>]
[<InlineData("0101", "1.01", "Análise e desenvolvimento de sistemas.")>]
[<InlineData("1.02", "1.02", "Programação.")>]
[<InlineData("01.01", "1.01", "Análise e desenvolvimento de sistemas.")>]
[<InlineData("101", "1.01", "Análise e desenvolvimento de sistemas.")>]
[<InlineData(101, "1.01", "Análise e desenvolvimento de sistemas.")>]
[<InlineData("40.01", "40.01", "Obras de arte sob encomenda.")>]
[<InlineData(4001, "40.01", "Obras de arte sob encomenda.")>]
[<InlineData("10.04", "10.04", "Agenciamento, corretagem ou intermediação de contratos de arrendamento mercantil (leasing), de franquia (franchising) e de faturização (factoring).")>]
[<InlineData("11.05", "11.05", "Serviços relacionados ao monitoramento e rastreamento a distância, em qualquer via ou local, de veículos, cargas, pessoas e semoventes em circulação ou movimento, realizados por meio de telefonia móvel, transmissão de satélites, rádio ou qualquer outro meio, inclusive pelas empresas de Tecnologia da Informação Veicular, independentemente de o prestador de serviços ser proprietário ou não da infraestrutura de telecomunicações que utiliza.")>]
[<InlineData(" 1.01\n", "1.01", "Análise e desenvolvimento de sistemas.")>]
[<InlineData("17.14", "17.14", "Advocacia")>]
[<InlineData("1-01", "1.01", "Análise e desenvolvimento de sistemas.")>]
[<InlineData("1 01", "1.01", "Análise e desenvolvimento de sistemas.")>]
[<InlineData("1..01", "1.01", "Análise e desenvolvimento de sistemas.")>]
let shouldGet (value: obj) (code: string) (description: string) =
    let esperado : ServiceItem.ServiceItemInfo option =
        Some
            { Code = code
              Description = description }
    Assert.Equal(esperado, ServiceItem.Get value)

[<Theory>]
[<InlineData("3.01")>]
[<InlineData("7.14")>]
[<InlineData("7.15")>]
[<InlineData("13.01")>]
[<InlineData("17.07")>]
[<InlineData("99.01")>]
[<InlineData("1")>]
[<InlineData("010101")>]
[<InlineData("1.01.01")>]
[<InlineData("1.10")>]
[<InlineData("41.01")>]
[<InlineData("1.1")>]
[<InlineData("1,01")>]
[<InlineData("001.01")>]
[<InlineData("")>]
[<InlineData(1.01)>]
[<InlineData(-101)>]
[<InlineData("1_01")>]
let shouldGetReturnNone (value: obj) =
    Assert.Equal(None, ServiceItem.Get value)
