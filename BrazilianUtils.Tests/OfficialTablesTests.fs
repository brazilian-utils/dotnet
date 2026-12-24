/// Amostras das tabelas oficiais: códigos que faltavam e códigos que já existiam.
module BrazilianUtils.Tests.OfficialTablesTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("001", "00000000", "Banco do Brasil S.A.")>]
[<InlineData("007", "33657248", "BANCO NACIONAL DE DESENVOLVIMENTO ECONOMICO E SOCIAL")>]
[<InlineData("260", "18236120", "NU PAGAMENTOS S.A. - INSTITUIÇÃO DE PAGAMENTO")>]
let shouldGetBank (code: string) (ispb: string) (name: string) =
    let esperado : Bank.BankInfo option = Some { Code = code; Ispb = ispb; Name = name }
    Assert.Equal(esperado, Bank.GetByCode code)
    Assert.Equal(esperado, Bank.GetByIspb ispb)

[<Fact>]
let shouldListBanksOnceInCodeOrder () =
    let codigos = Bank.List () |> List.map (fun b -> b.Code)
    Assert.Equal(463, codigos.Length)
    Assert.Equal<string list>(codigos |> List.distinct |> List.sort, codigos)

[<Theory>]
[<InlineData("212405", "Analista de desenvolvimento de sistemas")>]
[<InlineData("142135", "Oficial de proteção de dados pessoais (dpo)")>]
[<InlineData("322705", "Técnico em acupuntura")>]
let shouldGetCbo (code: string) (description: string) =
    let esperado : Cbo.CboInfo option = Some { Code = code; Description = description }
    Assert.Equal(esperado, Cbo.Get code)

// Um código que saiu da tabela atual continua aceito.
[<Fact>]
let shouldKeepFormerCbo () = Assert.True(Cbo.IsValid "225142")

[<Fact>]
let shouldAcceptNewNcm () = Assert.True(Ncm.IsValid "8518.10.20")

[<Theory>]
[<InlineData("2076", "2070")>]
[<InlineData("5002", "5010")>]
let shouldGetLegacyLegalNature (code: string) (currentCode: string) =
    let natureza = (LegalNature.Get code).Value
    Assert.True natureza.Legacy
    Assert.Equal(Some currentCode, natureza.CurrentCode)
    Assert.False((LegalNature.List None).ContainsKey code)

[<Fact>]
let shouldFindEveryListedBank () =
    for banco in Bank.List() do
        Assert.Equal(Some banco, Bank.GetByCode banco.Code)
        Assert.Equal(Some banco.Ispb, Bank.GetByIspb banco.Ispb |> Option.map (fun b -> b.Ispb))
        // Zeros à esquerda são opcionais.
        Assert.Equal(Some banco, Bank.GetByCode (int banco.Code))
