module BrazilianUtils.Tests.BoletoTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("0019000009 01149.718601 68524.522114 6 75860000102656")>]
[<InlineData("42297 03006 00002 695286 85088 140422 1 75840000044415")>]
[<InlineData("34191000000000000001753980229122525005423000")>]
[<InlineData("00198.10001 00030.212237 00217.236553 1 35742800321323")>]
[<InlineData("00191357428003213238100000030212230021723655")>]
// Teste de regressão: cálculo do dígito verificador parcial resultava em 10 em vez de 0
// quando o resto da divisão por 10 era 0 (ver issue #11 do GitHub).
[<InlineData("61097350405320676373193781366914363387641647256")>]
let shouldBeValid boleto =
    boleto
    |> Boleto.IsValid
    |> Assert.True

[<Theory>]
[<InlineData("846100000005246100291102005460339004695895061080")>]
[<InlineData("98800000060114971860168524522114100000018236120")>]
let shouldBeValidOutsideBankSlips (boleto: string) = Assert.True(Boleto.IsValid boleto)

[<Theory>]
[<InlineData("")>]
[<InlineData(null)>]
[<InlineData("0019000009 01149.718601 68524.522112 6 75860000102656")>]
[<InlineData("42297 03006 00002 695286 85088 140422 9 75840000044415")>]
[<InlineData("4191000000000000001753980229122525005423000")>]
[<InlineData("00198.10005 00030.212237 00217.236553 1 35742800321323")>]
[<InlineData("97371333807262473178110801326777363116566701065")>] // moeda 7
[<InlineData("Boleto 0019000009 01149.718601 68524.522114 6 75860000102656")>]
let shouldBeInvalid boleto =
    boleto
    |> Boleto.IsValid
    |> Assert.False

[<Theory>]
[<InlineData("98800000060114971860168524522114100000018236120", 0, "988", "18236120")>]
[<InlineData("00191000000001026560000001149718606852452211", 102656, "001", null)>]
[<InlineData("98801000000182361200000001149718606852452211", 0, "988", "18236120")>]
let shouldGetInfo (value: string) (amount: int64) (bankCode: string) (ispb: string) =
    let esperado : Boleto.BoletoInfo option =
        Some
            { Amount = amount
              ExpirationDate = None
              BankCode = bankCode
              Ispb = Option.ofObj ispb
              Type = None
              Segment = None
              Value = None
              HasEffectiveValue = None }
    Assert.Equal(esperado, Boleto.GetInfo value None)

[<Theory>]
[<InlineData("846100000005246100291102005460339004695895061080", true)>]
[<InlineData("84610000000246100291100054603390069589506108", true)>]
[<InlineData("84610000000-5 24610029110-2 00546033900-4 69589506108-0", true)>]
[<InlineData("847900000005246100291102005460339004695895061080", false)>]
let shouldGetInfoOfArrecadacao (value: string) (valorEfetivo: bool) =
    let esperado : Boleto.BoletoInfo option =
        Some
            { Amount = 2461L
              ExpirationDate = None
              BankCode = ""
              Ispb = None
              Type = Some "arrecadacao"
              Segment = Some 4
              Value = Some 24.61M
              HasEffectiveValue = Some valorEfetivo }
    Assert.Equal(esperado, Boleto.GetInfo value None)

[<Theory>]
[<InlineData("")>]
[<InlineData("00190000090114971860168524522114775860000102656")>]
[<InlineData("00170000010114971860168524522114275860000102656")>]
[<InlineData("abc")>]
[<InlineData("80491758600001026560000001149718606852452211")>]
[<InlineData("84610000000246100291100054603390069589506109")>]
[<InlineData("abc00190000090114971860168524522114675860000102656zzz")>]
[<InlineData(null)>]
let shouldGetInfoReturnNone (value: string) =
    Assert.Equal(None, Boleto.GetInfo value None)

// O fator de vencimento voltou a 1000 em 22/02/2025: o mesmo fator serve a uma
// data a cada 9000 dias, e a data de referência decide qual.
[<Theory>]
[<InlineData("00190000090114971860168524522114100000000102656", "2025-06-15", null)>]
[<InlineData("00190000090114971860168524522114209990000102656", "2025-06-15", null)>]
[<InlineData("00190000090114971860168524522114210000000102656", "2025-06-15", "2025-02-22")>]
[<InlineData("00190000090114971860168524522114810010000102656", "2025-06-15", "2025-02-23")>]
[<InlineData("00190000090114971860168524522114799990000102656", "2025-06-15", "2025-02-21")>]
[<InlineData("00190000090114971860168524522114675860000102656", "2025-06-15", "2018-07-15")>]
[<InlineData("00190000090114971860168524522114576540000102656", "2025-06-15", "2018-09-21")>]
[<InlineData("00190000090114971860168524522114489990000102656", "2025-06-15", "2022-05-28")>]
[<InlineData("00190000090114971860168524522114350000000102656", "2025-06-15", "2036-02-05")>]
[<InlineData("00190000090114971860168524522114210000000102656", "2000-07-01", "2000-07-03")>]
[<InlineData("00190000090114971860168524522114466140000102656", "2025-06-15", "2015-11-16")>]
[<InlineData("00190000090114971860168524522114210000000102656", "2011-06-16", "2025-02-22")>]
[<InlineData("00190000090114971860168524522114210000000102656", "1985-06-12", "2000-07-03")>]
[<InlineData("00190000090114971860168524522114970000000102656", "2000-01-01", "2016-12-06")>]
[<InlineData("00190000090114971860168524522114488410000102656", "2000-01-01", "2021-12-21")>]
[<InlineData("00190000090114971860168524522114799990000102656", "2000-01-01", "2025-02-21")>]
[<InlineData("00190000090114971860168524522114488410000102656", "2003-01-01", "2021-12-21")>]
[<InlineData("00190000090114971860168524522114350000000102656", "2026-09-29", "2036-02-05")>]
[<InlineData("00190000090114971860168524522114350000000102656", "2015-01-01", "2011-06-16")>]
let shouldGetInfoResolveExpirationDate (value: string) (referencia: string) (vencimento: string) =
    let data (texto: string) = System.DateTime.Parse(texto, System.Globalization.CultureInfo.InvariantCulture)
    let info = Boleto.GetInfo value (Some (data referencia))
    Assert.Equal(Option.ofObj vencimento |> Option.map data, info.Value.ExpirationDate)

[<Theory>]
[<InlineData("0001-01-01", "2018-07-15")>]
[<InlineData("9999-12-31", "9977-08-19")>]
let shouldGetInfoWithExtremeReferenceDate (referencia: string) (vencimento: string) =
    let data (texto: string) = System.DateTime.Parse(texto, System.Globalization.CultureInfo.InvariantCulture)
    let info = Boleto.GetInfo "00190000090114971860168524522114675860000102656" (Some (data referencia))
    Assert.Equal(Some (data vencimento), info.Value.ExpirationDate)
