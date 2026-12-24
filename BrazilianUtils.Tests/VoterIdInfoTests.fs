module BrazilianUtils.Tests.VoterIdInfoTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("1023 8501 06 71", "10238501", "06", "PR", "71")>]
[<InlineData("000000002801", "00000000", "28", null, "01")>]
[<InlineData("102385010671", "10238501", "06", "PR", "71")>]
[<InlineData("123456780191", "12345678", "01", "SP", "91")>]
[<InlineData("1234.5678-01/91", "12345678", "01", "SP", "91")>]
[<InlineData("000123450159", "00012345", "01", "SP", "59")>]
[<InlineData("123450159", "00012345", "01", "SP", "59")>]
[<InlineData("12345 01 59", "00012345", "01", "SP", "59")>]
[<InlineData("12340639", "00001234", "06", "PR", "39")>]
[<InlineData("000000000116", "00000000", "01", "SP", "16")>]
[<InlineData("122844", "00000012", "28", null, "44")>]
let shouldGetInfo (value: string) (sequentialNumber: string) (federativeUnion: string) (stateCode: string) (checkDigits: string) =
    let esperado : VoterId.VoterIdInfo option =
        Some
            { SequentialNumber = sequentialNumber
              FederativeUnion = federativeUnion
              StateCode = Option.ofObj stateCode
              CheckDigits = checkDigits }
    Assert.Equal(esperado, VoterId.GetInfo value)

[<Theory>]
[<InlineData("123456780124")>]
[<InlineData("")>]
[<InlineData("10238501")>]
[<InlineData(" 1234 5678 01 91\\n")>]
[<InlineData("12345678")>]
[<InlineData("00012345")>]
[<InlineData("00001234")>]
[<InlineData("00000000")>]
[<InlineData("00000012")>]
[<InlineData("123456780013")>]
[<InlineData("123456782913")>]
[<InlineData("1234567880191")>]
[<InlineData("0191")>]
[<InlineData("ab102385010671")>]
[<InlineData("1023_8501_06_71")>]
let shouldGetInfoReturnNone (value: string) =
    Assert.Equal(None, VoterId.GetInfo value)
