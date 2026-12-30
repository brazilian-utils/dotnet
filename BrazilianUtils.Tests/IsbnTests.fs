module BrazilianUtils.Tests.IsbnTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("ISBN 978-65-89999-01-0")>]
[<InlineData("8533302274")>]
[<InlineData("9790260000438")>]
[<InlineData("978-65-89999-01-3")>]
[<InlineData("9776589999014")>]
[<InlineData("979-0-2600-0043-8")>]
[<InlineData("979 0 2600 0043 8")>]
[<InlineData("ISBN-13: 978-85-333-0227-3")>]
[<InlineData("isbn 9788533302273")>]
[<InlineData(" ISBN:9788533302273 ")>]
[<InlineData("9x788533302273")>]
[<InlineData("978-85-333-0227-4")>]
[<InlineData("85-333-0227-6")>]
[<InlineData("030640615X")>]
[<InlineData("-978-85-333-0227-3")>]
[<InlineData("978-85-333-0227-3-")>]
[<InlineData("978853330227")>]
[<InlineData("97885333022730")>]
[<InlineData("")>]
[<InlineData("ISBN")>]
[<InlineData("97x88533302273")>]
[<InlineData("978_85_333_0227_3")>]
[<InlineData("0306406152")>]
[<InlineData(null)>]
let shouldBeInvalid (value: string) =
    Assert.False(Isbn.IsValid value)

[<Theory>]
[<InlineData("9798886450026")>]
[<InlineData("9789295055124")>]
[<InlineData("978-92-95055-12-4")>]
[<InlineData("978-85-333-0227-3")>]
[<InlineData("979-10-90636-07-1")>]
[<InlineData("978 85 333 0227 3")>]
[<InlineData("9-7-8-8-5-3-3-3-0-2-2-7-3")>]
[<InlineData("978--85-333-0227-3")>]
[<InlineData("978.85.333.0227.3")>]
[<InlineData("9786503000006")>]
[<InlineData(" 9788533302273 ")>]
[<InlineData("9 788533302273")>]
[<InlineData("978/8533302273")>]
let shouldBeValid (value: string) =
    Assert.True(Isbn.IsValid value)

[<Theory>]
[<InlineData("ISBN 978-65-89999-01-0")>]
[<InlineData("9790000000001")>]
[<InlineData("9786503000006")>]
[<InlineData("9789680000005")>]
[<InlineData("9788533302274")>]
[<InlineData("8533302276")>]
[<InlineData("")>]
let shouldGetInfoReturnNone (value: string) =
    Assert.Equal(None, Isbn.GetInfo value)

[<Theory>]
[<InlineData("9788533302273", "9788533302273", "978", "85", "333", "0227", 3, "Brazil", true)>]
[<InlineData("9788519999992", "9788519999992", "978", "85", "19", "99999", 2, "Brazil", true)>]
[<InlineData("9788520000007", "9788520000007", "978", "85", "200", "0000", 7, "Brazil", true)>]
[<InlineData("9789295055124", "9789295055124", "978", "92", "95055", "12", 4, "International NGO Publishers and EU Organizations", false)>]
[<InlineData("9780306406157", "9780306406157", "978", "0", "306", "40615", 7, "English language", false)>]
[<InlineData("979-10-90636-07-1", "9791090636071", "979", "10", "90636", "07", 1, "France", false)>]
[<InlineData("9789680100002", "9789680100002", "978", "968", "01", "0000", 2, "Mexico", false)>]
[<InlineData("978-65-89999-01-0", "9786589999010", "978", "65", "89999", "01", 0, "Brazil", true)>]
let shouldGetInfo (value: string) (isbn: string) (prefix: string) (registrationGroup: string) (registrant: string) (publication: string) (checkDigit: int) (agency: string) (isBrazilian: bool) =
    let esperado : Isbn.IsbnInfo option =
        Some
            { Isbn = isbn
              Prefix = prefix
              RegistrationGroup = registrationGroup
              Registrant = registrant
              Publication = publication
              CheckDigit = checkDigit
              Agency = agency
              IsBrazilian = isBrazilian }
    Assert.Equal(esperado, Isbn.GetInfo value)

[<Theory>]
[<InlineData("9788533302273", "978-85-333-0227-3")>]
[<InlineData("9786589999010", "978-65-89999-01-0")>]
[<InlineData("9780306406157", "978-0-306-40615-7")>]
[<InlineData("9786597000005", "978-65-970000-0-5")>]
[<InlineData("9789295055124", "978-92-95055-12-4")>]
[<InlineData("978853330227", "")>]
[<InlineData("9788533302274", "")>]
[<InlineData("", "")>]
[<InlineData("9786503000006", "")>]
[<InlineData("979-10-90636-07-1", "979-10-90636-07-1")>]
[<InlineData("ISBN 978 85 333 0227 3", "")>]
[<InlineData("978 85 333 0227 3", "978-85-333-0227-3")>]
[<InlineData("978.85.333.0227.3", "978-85-333-0227-3")>]
let shouldFormat (value: string) (esperado: string) =
    Assert.Equal(esperado, Isbn.Format value)

[<Theory>]
[<InlineData("ISBN-13: 978-85-333-0227-3", "1397885333022")>]
[<InlineData("978-85-333-0227-3", "9788533302273")>]
[<InlineData("978 85 333 0227 3", "9788533302273")>]
[<InlineData("ISBN 978-85-333-0227-3", "9788533302273")>]
[<InlineData("isbn-13 9788533302273", "1397885333022")>]
[<InlineData("97885333022731234", "9788533302273")>]
[<InlineData("978-85", "97885")>]
[<InlineData("", "")>]
[<InlineData(null, "")>]
let shouldParse (value: string) (esperado: string) =
    Assert.Equal(esperado, Isbn.Parse value)
