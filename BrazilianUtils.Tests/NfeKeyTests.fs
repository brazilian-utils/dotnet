module BrazilianUtils.Tests.NfeKeyTests

open BrazilianUtils
open Xunit

// Todas as chaves abaixo têm 44 dígitos, dígito verificador correto e demais
// campos estruturalmente válidos; só o código numérico (`cNF`, os 8 dígitos
// antes do DV) e/ou o modelo variam, para exercitar isoladamente a regra
// B03-10 do MOC.

[<Theory>]
// Modelo 55 (NF-e): cNF todo repetido.
[<InlineData("35240912345678000199550010000000011111111117")>]
// Modelo 55 (NF-e): cNF sequencial crescente.
[<InlineData("35240912345678000199550010000000091012345673")>]
// Modelo 65 (NFC-e): cNF sequencial crescente que passa do 9 para o 0.
[<InlineData("35240912345678000199650010000000091890123451")>]
// Modelo 55 (NF-e): cNF igual ao nNF (mesmo valor numérico).
[<InlineData("35240912345678000199550010000001231000001235")>]
let shouldBeInvalidByCodigoNumericoRule (chave: string) =
    NfeKey.IsValid chave
    |> Assert.False

[<Fact>]
let shouldStillBeValidForModelOutsideNfeAndNfce () =
    // Regressão: a regra B03-10 só vale para os modelos 55 (NF-e) e 65
    // (NFC-e). Uma chave de CT-e (modelo 57) com cNF todo repetido continua
    // válida.
    NfeKey.IsValid "35240912345678000199570010000000011111111114"
    |> Assert.True

[<Theory>]
[<InlineData("35240912345678000199550010000001231102030404")>]
// CNPJ alfanumérico, em maiúsculas ou minúsculas, com grupos ou prefixo.
[<InlineData("35240912ABC34501DE35550010000001231102030407")>]
[<InlineData("35240912abc34501de35550010000001231102030407")>]
[<InlineData("NFe35240912ABC34501DE35550010000001231102030407")>]
[<InlineData("3524 0912 3456 7800 0199 5500 1000 0001 2311 0203 0404")>]
let shouldBeValid (chave: string) = Assert.True(NfeKey.IsValid chave)

[<Theory>]
[<InlineData("35240012345678000199550010000001231102030401")>] // mês
[<InlineData("35241312345678000199550010000001231102030405")>]
[<InlineData("99240912345678000199550010000001231102030401")>] // estado
[<InlineData("35240912345678000199590010000001231102030409")>] // modelo
[<InlineData("35240912345678000199550010000001238102030401")>] // tipo de emissão que a NF-e não tem
[<InlineData("35240912345678000199550010000000001102030404")>] // número do documento
[<InlineData("352 40912345678000199550010000001231102030404")>] // separador fora dos grupos de 4
[<InlineData(null)>]
let shouldBeInvalid (chave: string) = Assert.False(NfeKey.IsValid chave)

[<Fact>]
let shouldReadTheAuthorizationSite () =
    let info = (NfeKey.GetInfo "35240912345678000199620010000001231300123451").Value
    Assert.Equal(Some 3, info.AuthorizationSite)
    Assert.Equal("0012345", info.Code)
