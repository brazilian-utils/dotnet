module BrazilianUtils.Tests.CboTests

open BrazilianUtils
open Xunit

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
