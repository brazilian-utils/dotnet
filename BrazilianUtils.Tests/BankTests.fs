module BrazilianUtils.Tests.BankTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("001", "00000000", "Banco do Brasil S.A.")>]
[<InlineData("007", "33657248", "BANCO NACIONAL DE DESENVOLVIMENTO ECONOMICO E SOCIAL")>]
[<InlineData("009", "00394460", "Secretaria do Tesouro Nacional - STN")>]
[<InlineData("260", "18236120", "NU PAGAMENTOS S.A. - INSTITUIÇÃO DE PAGAMENTO")>]
let shouldGetBank (code: string) (ispb: string) (name: string) =
    let esperado : Bank.BankInfo option = Some { Code = code; Ispb = ispb; Name = name }
    Assert.Equal(esperado, Bank.GetByCode code)
    Assert.Equal(esperado, Bank.GetByIspb ispb)

// Saíram do STR em dezembro de 2026.
[<Theory>]
[<InlineData("088")>]
[<InlineData("387")>]
let shouldNotGetFormerBank (code: string) =
    Assert.Equal(None, Bank.GetByCode code)

[<Fact>]
let shouldListBanksOnceInCodeOrder () =
    let codigos = Bank.List () |> List.map (fun b -> b.Code)
    Assert.Equal(463, codigos.Length)
    Assert.Equal<string list>(codigos |> List.distinct |> List.sort, codigos)

[<Fact>]
let shouldFindEveryListedBank () =
    for banco in Bank.List() do
        Assert.Equal(Some banco, Bank.GetByCode banco.Code)
        Assert.Equal(Some banco.Ispb, Bank.GetByIspb banco.Ispb |> Option.map (fun b -> b.Ispb))
        // Zeros à esquerda são opcionais.
        Assert.Equal(Some banco, Bank.GetByCode (int banco.Code))

[<Theory>]
[<InlineData("60.701.190", "341")>]
[<InlineData("ISPB 60701190", null)>]
let shouldGetByFormattedIspb (value: string) (code: string) =
    Assert.Equal(Option.ofObj code, Bank.GetByIspb value |> Option.map (fun b -> b.Code))

[<Theory>]
[<InlineData("0341")>]
[<InlineData("")>]
[<InlineData(null)>]
let shouldNotGetByInvalidCode (value: string) = Assert.Equal(None, Bank.GetByCode value)
