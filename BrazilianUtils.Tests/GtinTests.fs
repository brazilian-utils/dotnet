module BrazilianUtils.Tests.GtinTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("7890000000017")>]
[<InlineData("78912342")>]
[<InlineData("061414112345")>]
[<InlineData("7901234567891")>]
[<InlineData("17890000000014")>]
[<InlineData("6291041500213")>]
[<InlineData("09524141234564")>]
[<InlineData("7880000000018")>]
[<InlineData("2000000000015")>]
[<InlineData("9771234567003")>]
[<InlineData("9780000000019")>]
[<InlineData(" 7890000000017\t")>]
let shouldBeValid (value: string) =
    Assert.True(Gtin.IsValid value None)

[<Theory>]
[<InlineData("17890000000014")>]
let shouldBeInvalidWithLengths_8_12_13 (value: string) =
    Assert.False(Gtin.IsValid value (Some [ 8; 12; 13 ]))

[<Theory>]
[<InlineData("")>]
[<InlineData("SEM GTIN")>]
[<InlineData("78912343")>]
[<InlineData("061414112346")>]
[<InlineData("7890000000018")>]
[<InlineData("17890000000015")>]
[<InlineData("789000017")>]
[<InlineData("78900000017")>]
[<InlineData("376104250021234569")>]
[<InlineData("7 890000 000017")>]
[<InlineData("789000000001X")>]
[<InlineData("0000000000000")>]
[<InlineData("00000000")>]
[<InlineData("00000000000000")>]
[<InlineData(null)>]
let shouldBeInvalid (value: string) =
    Assert.False(Gtin.IsValid value None)

[<Theory>]
[<InlineData("7890000000017")>]
let shouldBeValidWithLengths_13 (value: string) =
    Assert.True(Gtin.IsValid value (Some [ 13 ]))

[<Theory>]
[<InlineData("78912342")>]
[<InlineData("7890000000018")>]
let shouldBeInvalidWithLengths_13 (value: string) =
    Assert.False(Gtin.IsValid value (Some [ 13 ]))

[<Theory>]
[<InlineData("78912342")>]
[<InlineData("17890000000014")>]
let shouldBeValidWithLengths_8_14 (value: string) =
    Assert.True(Gtin.IsValid value (Some [ 8; 14 ]))

[<Theory>]
[<InlineData("7890000000017")>]
let shouldBeInvalidWithLengths (value: string) =
    Assert.False(Gtin.IsValid value (Some []))

[<Theory>]
[<InlineData("17890000000014", "GTIN-14", 14, "789", true, false, 4)>]
[<InlineData("2000000000015", "GTIN-13", 13, "200", false, true, 5)>]
[<InlineData("10000078912349", "GTIN-14", 14, "789", true, false, 9)>]
[<InlineData("7890000000017", "GTIN-13", 13, "789", true, false, 7)>]
[<InlineData("7901234567891", "GTIN-13", 13, "790", true, false, 1)>]
[<InlineData("6291041500213", "GTIN-13", 13, "629", false, false, 3)>]
[<InlineData("78912342", "GTIN-8", 8, "789", true, false, 2)>]
[<InlineData("061414112345", "GTIN-12", 12, "006", false, false, 5)>]
[<InlineData("09524141234564", "GTIN-14", 14, "952", false, false, 4)>]
[<InlineData("00000078912342", "GTIN-14", 14, "789", true, false, 2)>]
[<InlineData("  7890000000017\n", "GTIN-13", 13, "789", true, false, 7)>]
[<InlineData("12345670", "GTIN-8", 8, "123", false, false, 0)>]
[<InlineData("7880000000018", "GTIN-13", 13, "788", false, false, 8)>]
[<InlineData("0789000000004", "GTIN-13", 13, "078", false, false, 4)>]
[<InlineData("0200000000011", "GTIN-13", 13, "020", false, true, 1)>]
[<InlineData("0400000000015", "GTIN-13", 13, "040", false, true, 5)>]
[<InlineData("12000000000012", "GTIN-14", 14, "200", false, true, 2)>]
[<InlineData("200000000004", "GTIN-12", 12, "020", false, true, 4)>]
[<InlineData("01234565", "GTIN-8", 8, "012", false, true, 5)>]
[<InlineData("20000004", "GTIN-8", 8, "200", false, true, 4)>]
[<InlineData("10000008912340", "GTIN-14", 14, "089", false, true, 0)>]
[<InlineData("0000000123457", "GTIN-13", 13, "001", false, true, 7)>]
let shouldGetInfo (value: string) (tipo: string) (length: int) (prefix: string) (isBrazilian: bool) (isRestrictedCirculation: bool) (checkDigit: int) =
    let esperado : Gtin.GtinInfo option =
        Some
            { Type = tipo
              Length = length
              Prefix = prefix
              IsBrazilian = isBrazilian
              IsRestrictedCirculation = isRestrictedCirculation
              CheckDigit = checkDigit }
    Assert.Equal(esperado, Gtin.GetInfo value)

[<Theory>]
[<InlineData("")>]
[<InlineData("   ")>]
[<InlineData("SEM GTIN")>]
[<InlineData("7 890000 000017")>]
[<InlineData("789-0000-000017")>]
[<InlineData("+7890000000017")>]
[<InlineData("78900000000:0")>]
[<InlineData("789123457")>]
[<InlineData("178900000000143")>]
[<InlineData("7890000000018")>]
[<InlineData("17890000000013")>]
[<InlineData("9521234500011")>]
[<InlineData("0000000000000")>]
let shouldGetInfoReturnNone (value: string) =
    Assert.Equal(None, Gtin.GetInfo value)
