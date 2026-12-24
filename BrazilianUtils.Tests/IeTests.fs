module BrazilianUtils.Tests.IeTests

open BrazilianUtils
open Xunit

/// Troca o dígito de uma posição por todos os outros.
let private trocarDigito (posicao: int) (ie: string) =
    [ for d in '0'..'9' do
          if d <> ie.[posicao] then ie.Remove(posicao, 1).Insert(posicao, string d) ]

[<Theory>]
[<InlineData("AC", "0113454416197")>]
[<InlineData("AL", "247133906")>]
[<InlineData("AM", "579478009")>]
[<InlineData("AP", "030956706")>]
[<InlineData("BA", "13321019")>]
[<InlineData("BA", "547219921")>]
[<InlineData("CE", "185754104")>]
[<InlineData("DF", "0817136569108")>]
[<InlineData("ES", "242042309")>]
[<InlineData("GO", "114660506")>]
[<InlineData("MA", "129340200")>]
[<InlineData("MG", "9386186390632")>]
[<InlineData("MS", "287178404")>]
[<InlineData("MT", "39584945200")>]
[<InlineData("MT", "436036509")>]
[<InlineData("PA", "755674200")>]
[<InlineData("PB", "075945703")>]
[<InlineData("PE", "36101646551508")>]
[<InlineData("PE", "722165579")>]
[<InlineData("PI", "807313009")>]
[<InlineData("PR", "0946768359")>]
[<InlineData("RJ", "29993009")>]
[<InlineData("RN", "2025129807")>]
[<InlineData("RN", "201614200")>]
[<InlineData("RO", "83031811183303")>]
[<InlineData("RR", "240263208")>]
[<InlineData("RS", "7724792306")>]
[<InlineData("SC", "555557200")>]
[<InlineData("SE", "797547703")>]
[<InlineData("SP", "553534272046")>]
[<InlineData("SP", "P098821053900")>]
[<InlineData("TO", "33017007608")>]
[<InlineData("TO", "371411408")>]
let shouldCheckTheDigitsOfEachState (state: string) (value: string) =
    Assert.True(Ie.IsValid value state)
    Assert.False(Ie.IsValid (value + "0") state)
    // Na inscrição de produtor rural, o único verificador é o décimo caractere.
    let posicao = if value.StartsWith "P" then 9 else value.Length - 1
    for errada in trocarDigito posicao value do
        Assert.False(Ie.IsValid errada state, errada)

[<Theory>]
[<InlineData("110.042.490.114", "SP")>]
[<InlineData("P-01100424.3/002", "sp")>]
[<InlineData("p011004243002", " SP ")>]
[<InlineData("110944020", "GO")>] // este número tem dois verificadores aceitos
[<InlineData("110944021", "GO")>]
let shouldBeValid (value: string) (state: string) = Assert.True(Ie.IsValid value state)

[<Theory>]
[<InlineData("110042490114", "XX")>] // estado desconhecido
[<InlineData("110042490114", null)>]
[<InlineData("", "SP")>]
[<InlineData(null, "SP")>]
[<InlineData("P111004243002", "SP")>] // depois do P vem um 0
[<InlineData("257133904", "AL")>] // prefixo
[<InlineData("33047007608", "TO")>] // tipo de empresa
let shouldBeInvalid (value: string) (state: string) = Assert.False(Ie.IsValid value state)
