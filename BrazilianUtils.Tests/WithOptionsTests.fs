module BrazilianUtils.Tests.WithOptionsTests

open System
open System.Text.RegularExpressions
open Xunit
open BrazilianUtils

let private sempre (vezes: int) (teste: unit -> bool) =
    Assert.True(Seq.forall (fun _ -> teste ()) (seq { 1..vezes }))

[<Fact>]
let shouldPadOnlyWhenAsked () =
    Assert.Equal("123.456.789", Cpf.FormatWithOptions "123456789" None None)
    Assert.Equal("001.234.567-89", Cpf.FormatWithOptions "123456789" (Some true) None)
    Assert.Equal("001.234.567-89", Cpf.FormatWithOptions 123456789 (Some true) None)

[<Fact>]
let shouldObfuscateAfterPadding () =
    Assert.Equal("***.234.567-**", Cpf.FormatWithOptions "123456789" (Some true) (Some true))
    Assert.Equal("**.886.541/0001-**", Cnpj.FormatWithOptions "11886541000185" None None (Some true))

[<Fact>]
let shouldReturnEmptyForUnsafeNumbers () =
    for valor in [ box -1; box -1L; box 9007199254740992L; box 1.5; null ] do
        Assert.Equal("", Cpf.FormatWithOptions valor (Some true) None)
        Assert.Equal("", LegalProcess.FormatWithOptions valor (Some true))

[<Fact>]
let shouldGenerateCpfOfTheFiscalRegion () =
    sempre 100 (fun () ->
        let cpf = Cpf.GenerateWithOptions(Some "SP")
        Cpf.IsValid cpf && cpf.[8] = '8')

[<Fact>]
let shouldGenerateCnpjOfTheBranch () =
    sempre 100 (fun () ->
        let numerico = Cnpj.GenerateWithOptions (Some 1) (Some 2)
        let alfanumerico = Cnpj.GenerateWithOptions (Some 2) None
        numerico.Substring(8, 4) = "0002"
        && Cnpj.IsValidWithOptions numerico (Some 1)
        && Cnpj.IsValidWithOptions alfanumerico (Some 2))

[<Fact>]
let shouldGenerateValidDocuments () =
    sempre 200 (fun () ->
        Pis.IsValid(Pis.Generate())
        && VoterId.IsValid(VoterId.Generate(Some "SP"))
        && VoterId.IsValid(VoterId.Generate None)
        && LegalProcess.IsValid((LegalProcess.Generate None).Value))

[<Fact>]
let shouldGenerateLegalProcessWithYearAndCourt () =
    let ano = DateTime.Now.Year + 1
    let processo = (LegalProcess.Generate(Some { Year = Some ano; Court = Some 8 })).Value
    let info = (LegalProcess.GetInfo processo).Value
    Assert.Equal(ano, info.Year)
    Assert.Equal("8", info.SegmentCode)

[<Theory>]
[<InlineData(2000, 8)>]
[<InlineData(10000, 8)>]
[<InlineData(9999, 0)>]
[<InlineData(9999, 10)>]
let shouldNotGenerateLegalProcessOutOfRange (ano: int) (segmento: int) =
    Assert.Equal(None, LegalProcess.Generate(Some { Year = Some ano; Court = Some segmento }))

[<Fact>]
let shouldGenerateLicensePlateInTheFormat () =
    sempre 200 (fun () ->
        Regex.IsMatch(LicensePlate.Generate None, @"\A[A-Z]{3}\d[K-Z]\d{2}\z")
        && LicensePlate.GetFormat(LicensePlate.Generate(Some "LLLNNNN")) = Some "LLLNNNN")

[<Fact>]
let shouldGenerateBothKindsOfBoleto () =
    sempre 200 (fun () ->
        let arrecadacao = Boleto.GenerateWithOptions(Some "arrecadacao")
        arrecadacao.Length = 48
        && (Boleto.GetInfo arrecadacao None).IsSome
        && Boleto.IsValid(Boleto.GenerateWithOptions None))

[<Fact>]
let shouldRoundHalfAwayFromZero () =
    // 1.005 em binário é menor que 1,005: o arredondamento usa a forma decimal.
    Assert.Equal("1,01", Currency.FormatWithOptions 1.005 None None)
    Assert.Equal("1,01", Currency.FormatWithOptions 1.005M None None)
    Assert.Equal("-R$ 1.235", Currency.FormatWithOptions -1234.5 (Some true) (Some 0))
    Assert.Equal("", Currency.FormatWithOptions nan None None)

[<Fact>]
let shouldNotSignAmountsThatRoundToZero () =
    Assert.Equal("0,00", Currency.FormatWithOptions -0.0 None None)
    Assert.Equal("0,00", Currency.FormatWithOptions -0.001 None None)
    Assert.Equal("R$ 0", Currency.FormatWithOptions -0.4M (Some true) (Some 0))
    Assert.Equal("-0,001", Currency.FormatWithOptions -0.001 None (Some 3))
    Assert.Equal("-0,01", Currency.FormatWithOptions "-0,01" None None)

[<Fact>]
let shouldRejectVinWithNonAsciiLetter () =
    // "ſ" (U+017F) vira "S" em maiúsculas.
    Assert.False(Vin.IsValidWithOptions "1HGCM8263ſA004352" None)
    Assert.True(Vin.IsValidWithOptions "1HGCM8263sA004352" None)

[<Fact>]
let shouldFormatNumbersBeyondDecimal () =
    let texto = Currency.FormatWithOptions 1e30 None (Some 0)
    Assert.Equal("1" + String.replicate 10 ".000", texto)
    // Um texto com tantos dígitos não cabe em um número.
    Assert.Equal("", Currency.FormatWithOptions (String.replicate 400 "9") None None)

[<Fact>]
let shouldFormatSinglePrecisionWithEveryDigit () =
    Assert.Equal("1.234.567,90", Currency.FormatWithOptions 1234567.9f None None)
    Assert.Equal("-0,10", Currency.FormatWithOptions -0.1f None None)
    Assert.Equal("1" + String.replicate 10 ".000", Currency.FormatWithOptions 1e30f None (Some 0))

[<Fact>]
let shouldListHolidaysOnlyWhileTheLawApplies () =
    let nomes ano uf = Date.GetHolidaysWithOptions ano uf |> List.map (fun f -> f.Name)
    Assert.DoesNotContain("Dia da Consciência Negra", nomes 2022 None)
    Assert.Contains("Dia da Consciência Negra", nomes 2024 None)
    Assert.Contains("Revolução Constitucionalista", nomes 2024 (Some "sp"))
    Assert.Empty(nomes 1899 None)
    Assert.Empty(nomes 2100 None)
    Assert.Empty(nomes 2024 (Some "XX"))

[<Fact>]
let shouldReplaceNationalHolidayWithTheOneOfTheState () =
    let corpusChristi uf =
        Date.GetHolidaysWithOptions 2026 uf |> List.filter (fun f -> f.Name = "Corpus Christi") |> List.map (fun f -> f.Type)
    Assert.Equal<string list>([ "optional" ], corpusChristi None)
    Assert.Equal<string list>([ "state" ], corpusChristi (Some "DF"))

[<Fact>]
let shouldListHolidaysInOrderInEveryYearAndState () =
    for uf in None :: [ for estado in State.List() -> Some estado.Code ] do
        for ano in 1900..2099 do
            let datas = Date.GetHolidaysWithOptions ano uf |> List.map (fun f -> f.Date)
            Assert.NotEmpty datas
            Assert.Equal<DateTime list>(List.sort datas, datas)
            Assert.All(datas, fun data -> Assert.Equal(ano, data.Year))

[<Fact>]
let shouldNotInflectMillionsInTheFeminine () =
    Assert.Equal("dois milhões duzentas mil e duas", Number.ConvertToWordsWithOptions 2200002.0 (Some "feminine"))
    Assert.Equal("", Number.ConvertToWordsWithOptions 1e15 None)

// A pontuação depois do último dígito não é o separador decimal.
[<Theory>]
[<InlineData("R$ 1.234,56.", 1234.56, "1.234,56")>]
[<InlineData("R$ 10,00 (dez reais).", 10.0, "10,00")>]
[<InlineData("R$ 10,00...", 10.0, "10,00")>]
[<InlineData("-1.234,56.", -1234.56, "-1.234,56")>]
[<InlineData("1234.", 1234.0, "1.234,00")>]
[<InlineData("1.234,", 1234.0, "1.234,00")>]
[<InlineData("12,", 12.0, "12,00")>]
[<InlineData(",50", 0.5, "0,50")>]
[<InlineData("R$ .", 0.0, "0,00")>]
let shouldReadCurrencyEndingInPunctuation (texto: string) (valor: float) (formatado: string) =
    Assert.Equal(valor, Currency.ParseWithOptions texto None)
    Assert.Equal(formatado, Currency.FormatWithOptions texto None None)
    Assert.Equal(valor, Currency.Parse texto)
    Assert.Equal(formatado, Currency.Format texto)

[<Theory>]
[<InlineData("fulano ltda-me", "Fulano LTDA-ME")>]
[<InlineData("fulano comércio ltda-me", "Fulano Comércio LTDA-ME")>]
[<InlineData("fulano s/a-me", "Fulano S/A-ME")>]
[<InlineData("fulano ltda-me epp", "Fulano LTDA-ME EPP")>]
[<InlineData("fulano ltda-me centro", "Fulano LTDA-Me Centro")>]
[<InlineData("-me", "-Me")>]
[<InlineData("diga-me", "Diga-Me")>]
[<InlineData("não-me-toque", "Não-Me-Toque")>]
let shouldKeepMeAfterDesignation (texto: string) (esperado: string) =
    Assert.Equal(esperado, Text.CapitalizeWithOptions texto None None)
    Assert.Equal(esperado, Text.Capitalize texto)

[<Fact>]
let shouldKeepMeAfterDesignationOutOfTheList () =
    Assert.Equal("Fulano Ltda-ME", Text.CapitalizeWithOptions "fulano ltda-me" None (Some [ "ME" ]))

// Uma versão desconhecida recusa os números de satélite, como a 2; 0 vale o padrão.
[<Theory>]
[<InlineData(0, true)>]
[<InlineData(1, true)>]
[<InlineData(2, false)>]
[<InlineData(3, false)>]
[<InlineData(-1, false)>]
let shouldAcceptSatellitePhonesOnlyInVersion1 (version: int) (esperado: bool) =
    Assert.Equal(esperado, Phone.IsValidWithOptions "11700123456" (Some version) None)
    Assert.Equal(esperado, Phone.IsValidMobileWithOptions "11700123456" (Some version))
    Assert.True(Phone.IsValidMobileWithOptions "11987654321" (Some version))
