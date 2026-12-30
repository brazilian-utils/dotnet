module BrazilianUtils.Tests.CestTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("01.001.00")>]
[<InlineData(100100)>]
[<InlineData("0100100")>]
[<InlineData("28.999.00")>]
[<InlineData("100100")>]
[<InlineData("03.021.00")>]
[<InlineData("03.021.06")>]
[<InlineData("05..001.00")>]
[<InlineData("21.046.01")>] // Convênio ICMS 107/26, desde 01/11/2026
let shouldBeValid (value: obj) =
    Assert.True(Cest.IsValid value)

[<Theory>]
[<InlineData("03.001.00")>]
[<InlineData("01.110.00")>]
[<InlineData("03.002.00")>]
[<InlineData("03.004.00")>]
[<InlineData("03.010.03")>]
[<InlineData("03.014.00")>]
[<InlineData("03.016.00")>]
[<InlineData("10.023.00")>]
[<InlineData("17.049.08")>]
[<InlineData("17.049.09")>]
[<InlineData("20.035.01")>]
[<InlineData("27.001.00")>]
[<InlineData("03.021.07")>]
[<InlineData("0000000")>]
[<InlineData("9999999")>]
[<InlineData("")>]
[<InlineData("abc0100100")>]
[<InlineData("01.001.00.")>]
[<InlineData("1.001.00")>]
[<InlineData(-100100)>]
[<InlineData(10010.5)>]
[<InlineData("       ")>]
let shouldBeInvalid (value: obj) =
    Assert.False(Cest.IsValid value)

[<Theory>]
[<InlineData("05.001.00", "0500100", "Cimento", "Cimentos")>]
[<InlineData("0500100", "0500100", "Cimento", "Cimentos")>]
[<InlineData("01.001.00", "0100100", "Catalisadores em colmeia cerâmica ou metálica para conversão catalítica de gases de escape de veículos e outros catalisadores", "Autopeças")>]
[<InlineData(500100, "0500100", "Cimento", "Cimentos")>]
[<InlineData("500100", "0500100", "Cimento", "Cimentos")>]
[<InlineData(2899900, "2899900", "Outros produtos comercializados pelo sistema de marketing direto porta-a-porta a consumidor final não relacionados em outros itens deste anexo", "Venda de mercadorias pelo sistema porta a porta")>]
[<InlineData(" 05.001.00 ", "0500100", "Cimento", "Cimentos")>]
[<InlineData("\t05 001-00\n", "0500100", "Cimento", "Cimentos")>]
[<InlineData("05/00100", "0500100", "Cimento", "Cimentos")>]
[<InlineData("16.001.00", "1600100", "Pneus novos, dos tipos utilizados em automóveis de passageiros (incluídos os veículos de uso misto - camionetas e os automóveis de corrida)", "Pneumáticos, câmaras de ar e protetores de borracha")>]
[<InlineData("09.004.00", "0900400", "“Starter”", "Lâmpadas, reatores e “starter”")>]
[<InlineData("05..001.00", "0500100", "Cimento", "Cimentos")>]
let shouldGet (value: obj) (code: string) (description: string) (segment: string) =
    let esperado : Cest.CestInfo option =
        Some
            { Code = code
              Description = description
              Segment = segment }
    Assert.Equal(esperado, Cest.Get value)

[<Theory>]
[<InlineData("5.001.00")>]
[<InlineData("03.001.00")>]
[<InlineData("17.049.08")>]
[<InlineData("20.035.01")>]
[<InlineData("0000000")>]
[<InlineData("15.001.00")>]
[<InlineData("18.001.00")>]
[<InlineData("05001000")>]
[<InlineData(50010000)>]
[<InlineData("")>]
[<InlineData("abc0500100")>]
[<InlineData("050.01.00")>]
[<InlineData(-500100)>]
[<InlineData(50010.5)>]
[<InlineData(9007199254740992L)>]
let shouldGetReturnNone (value: obj) =
    Assert.Equal(None, Cest.Get value)

[<Theory>]
[<InlineData("01001", "01.001")>]
[<InlineData(-2899900, "")>]
[<InlineData("0100100", "01.001.00")>]
[<InlineData(2899900, "28.999.00")>]
[<InlineData("17.024.05", "17.024.05")>]
[<InlineData("0", "0")>]
[<InlineData("01", "01")>]
[<InlineData("010", "01.0")>]
[<InlineData("010010", "01.001.0")>]
[<InlineData(100100, "10.010.0")>]
[<InlineData("0000000", "00.000.00")>]
[<InlineData("01001009999", "01.001.00")>]
[<InlineData("", "")>]
[<InlineData("abc0100100", "01.001.00")>]
[<InlineData("01-001/00", "01.001.00")>]
[<InlineData(289990.1, "")>]
[<InlineData(9007199254740992L, "")>]
[<InlineData(null, "")>]
let shouldFormat (value: obj) (esperado: string) =
    Assert.Equal(esperado, Cest.Format value None)

[<Theory>]
[<InlineData("", "")>]
[<InlineData("1", "00.000.01")>]
[<InlineData("100100", "01.001.00")>]
[<InlineData("2899900", "28.999.00")>]
[<InlineData(100100, "01.001.00")>]
[<InlineData(-2899900, "")>]
[<InlineData(null, "")>]
[<InlineData("abc", "")>]
let shouldFormatWithPad (value: obj) (esperado: string) =
    Assert.Equal(esperado, Cest.Format value (Some true))

[<Theory>]
[<InlineData("01001", "01.001")>]
let shouldFormatWithoutPad (value: obj) (esperado: string) =
    Assert.Equal(esperado, Cest.Format value (Some false))

[<Theory>]
[<InlineData("01.001.00", "0100100")>]
[<InlineData("CEST 28-999/00 ", "2899900")>]
[<InlineData("01001009876", "0100100")>]
[<InlineData(2899900, "2899900")>]
[<InlineData(100100, "100100")>]
[<InlineData("28.999", "28999")>]
[<InlineData("", "")>]
[<InlineData(28999.00001, "")>]
[<InlineData(-1, "")>]
[<InlineData(9007199254740992L, "")>]
let shouldParse (value: obj) (esperado: string) =
    Assert.Equal(esperado, Cest.Parse value)
