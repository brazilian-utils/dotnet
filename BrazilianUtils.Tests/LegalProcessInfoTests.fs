module BrazilianUtils.Tests.LegalProcessInfoTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("0002080-25.2012.5.15.0049", "0002080", "25", 2012, "labor", "5", "15", "0049")>]
[<InlineData("0000100-85.2008.1.00.0000", "0000100", "85", 2008, "supreme-federal-court", "1", "00", "0000")>]
[<InlineData("0000100-04.2008.2.00.0000", "0000100", "04", 2008, "national-council-of-justice", "2", "00", "0000")>]
[<InlineData("0000100-20.2008.3.00.0000", "0000100", "20", 2008, "superior-court-of-justice", "3", "00", "0000")>]
[<InlineData("0000100-09.2008.4.01.0000", "0000100", "09", 2008, "federal", "4", "01", "0000")>]
[<InlineData("0000100-18.2008.6.27.0000", "0000100", "18", 2008, "electoral", "6", "27", "0000")>]
[<InlineData("0000100-51.2008.7.12.0000", "0000100", "51", 2008, "military", "7", "12", "0000")>]
[<InlineData("0000100-73.2008.8.01.0000", "0000100", "73", 2008, "state", "8", "01", "0000")>]
[<InlineData("0000100-93.2008.9.26.0000", "0000100", "93", 2008, "state-military", "9", "26", "0000")>]
[<InlineData("00020802520125150049", "0002080", "25", 2012, "labor", "5", "15", "0049")>]
[<InlineData("0002080/25.2012.5.15.0049", "0002080", "25", 2012, "labor", "5", "15", "0049")>]
[<InlineData("0002080-25.2012.515.0049", "0002080", "25", 2012, "labor", "5", "15", "0049")>]
[<InlineData("0000100-68.2008.4.06.0000", "0000100", "68", 2008, "federal", "4", "06", "0000")>]
[<InlineData("0000100-31.2008.4.90.0000", "0000100", "31", 2008, "federal", "4", "90", "0000")>]
[<InlineData("0000100-47.2008.5.90.0000", "0000100", "47", 2008, "labor", "5", "90", "0000")>]
[<InlineData("0000100-52.2008.5.00.0000", "0000100", "52", 2008, "labor", "5", "00", "0000")>]
[<InlineData("0000100-68.2008.6.00.0000", "0000100", "68", 2008, "electoral", "6", "00", "0000")>]
[<InlineData("0000100-84.2008.7.00.0000", "0000100", "84", 2008, "military", "7", "00", "0000")>]
[<InlineData("0000100-56.2008.9.13.0000", "0000100", "56", 2008, "state-military", "9", "13", "0000")>]
[<InlineData("0000100-34.2008.9.21.0000", "0000100", "34", 2008, "state-military", "9", "21", "0000")>]
let shouldGetInfo (value: string) (sequentialNumber: string) (checkDigits: string) (year: int) (segment: string) (segmentCode: string) (tribunalCode: string) (originUnit: string) =
    let esperado : LegalProcess.LegalProcessInfo option =
        Some
            { SequentialNumber = sequentialNumber
              CheckDigits = checkDigits
              Year = year
              Segment = segment
              SegmentCode = segmentCode
              TribunalCode = tribunalCode
              OriginUnit = originUnit }
    Assert.Equal(esperado, LegalProcess.GetInfo value)

[<Theory>]
[<InlineData("0000100-23.2008.8.28.0000")>]
[<InlineData("")>]
[<InlineData("0000100")>]
[<InlineData("0000")>]
[<InlineData("0002080")>]
[<InlineData("0049")>]
[<InlineData(" 0002080-25.2012.5.15.0049\\n")>]
[<InlineData("0002080-26.2012.5.15.0049")>]
[<InlineData("0000100-68.2008.4.07.0000")>]
[<InlineData("0002080252012515004")>]
[<InlineData("000208025201251500490")>]
[<InlineData("ab00020802520125150049")>]
[<InlineData("0002080_25.2012.5.15.0049")>]
[<InlineData(" ")>]
let shouldGetInfoReturnNone (value: string) =
    Assert.Equal(None, LegalProcess.GetInfo value)
