module BrazilianUtils.Tests.PassportTests

open BrazilianUtils
open Xunit

[<Fact>]
let shouldBeValid () =
    Assert.True(Passport.IsValid "fz-123456")
    Assert.False(Passport.IsValid "FZ12345")
    Assert.False(Passport.IsValid 12345678)

// Algarismos árabes e letras acentuadas não fazem parte do número.
[<Fact>]
let shouldReadOnlyAsciiLettersAndDigits () =
    Assert.False(Passport.IsValid "FZ\u0661\u0662\u0663\u0664\u0665\u0666")
    Assert.Equal("FZ123456", Passport.Parse "é FZ\u0661-123.4567")
    Assert.Equal("FZ12", Passport.Format "fzç12")
