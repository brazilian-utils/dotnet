module BrazilianUtils.Tests.ClassTribTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("220001")>]
[<InlineData("220003")>]
[<InlineData("999999")>]
[<InlineData(0)>]
[<InlineData("0200001")>]
[<InlineData("200")>]
[<InlineData("c200001")>]
[<InlineData("200 001")>]
[<InlineData("")>]
[<InlineData(-200001)>]
[<InlineData(200001.5)>]
let shouldBeInvalid (value: obj) =
    Assert.False(ClassTrib.IsValid value None)

[<Theory>]
[<InlineData("000001")>]
[<InlineData("200001")>]
[<InlineData("410999")>]
[<InlineData("830001")>]
[<InlineData(200001)>]
[<InlineData(1)>]
[<InlineData("11001")>]
[<InlineData(" 200001 ")>]
[<InlineData("221004")>]
[<InlineData("000006")>]
[<InlineData("820010")>]
let shouldBeValid (value: obj) =
    Assert.True(ClassTrib.IsValid value None)

[<Theory>]
[<InlineData("000002", "000002", "000", "Exploração de via", "Exploração de via, observado o art. 11 da Lei Complementar nº 214, de 2025.")>]
[<InlineData("410999", "410999", "410", "Operações não onerosas sem previsão de tributação, não especificadas anteriormente", "Operações não onerosas sem previsão de tributação, não especificadas anteriormente, observado o art. 4º da Lei Complementar nº 214, de 2025.")>]
[<InlineData(811001, "811001", "811", "Anulação de Crédito por Saídas Imunes/Isentas", "Anulação de crédito proporcional ao valor das operações imunes e isentas, observado o art. 51 da Lei Complementar nº 214, de 2025.")>]
[<InlineData(1, "000001", "000", "Situações tributadas integralmente pelo IBS e CBS.", "Situações tributadas integralmente pelo IBS e CBS.")>]
[<InlineData("1", "000001", "000", "Situações tributadas integralmente pelo IBS e CBS.", "Situações tributadas integralmente pelo IBS e CBS.")>]
[<InlineData(" 000001 ", "000001", "000", "Situações tributadas integralmente pelo IBS e CBS.", "Situações tributadas integralmente pelo IBS e CBS.")>]
[<InlineData(10002, "010002", "010", "Operações do serviço financeiro", "Operações do serviço financeiro")>]
[<InlineData("620007", "620007", "620", "Perecimento, deterioração, roubo, furto ou extravio no regime monofásico", "Perecimento, deterioração, roubo, furto ou extravio no regime monofásico sem estorno de crédito, observado o art. 47 da Lei Complementar nº 214, de 2025.")>]
[<InlineData("830001", "830001", "830", "Documento com exclusão da BC da CBS e do IBS de energia elétrica fornecida pela distribuidora à UC", "Documento com exclusão da base de cálculo da CBS e do IBS referente à energia elétrica fornecida pela distribuidora à unidade consumidora, conforme Art. 28, parágrafos 3° e 4°.")>]
let shouldGet (value: obj) (code: string) (cst: string) (name: string) (description: string) =
    let esperado : ClassTrib.ClassTribInfo option =
        Some
            { Code = code
              Cst = cst
              Name = name
              Description = description }
    Assert.Equal(esperado, ClassTrib.Get value)

[<Theory>]
[<InlineData("220001")>]
[<InlineData("220002")>]
[<InlineData("220003")>]
[<InlineData("999999")>]
[<InlineData("000000")>]
[<InlineData("2000010")>]
[<InlineData("200")>]
[<InlineData("c200001")>]
[<InlineData("200.001")>]
[<InlineData("")>]
[<InlineData("__proto__")>]
[<InlineData(-200001)>]
[<InlineData(200001.5)>]
let shouldGetReturnNone (value: obj) =
    Assert.Equal(None, ClassTrib.Get value)

[<Theory>]
[<InlineData("200001", "200")>]
[<InlineData("410999", 410)>]
[<InlineData("620007", " 620 ")>]
[<InlineData(1, 0)>]
[<InlineData("011001", "11")>]
let shouldBeValidForCst (value: obj) (cst: obj) =
    Assert.True(ClassTrib.IsValid value (Some cst))

[<Theory>]
[<InlineData("200001", "000")>]
[<InlineData("010001", "011")>]
[<InlineData("220001", "220")>]
[<InlineData("200001", "")>]
[<InlineData("200001", "200001")>]
[<InlineData("200001", -200)>]
[<InlineData("200001", null)>]
let shouldBeInvalidForCst (value: obj) (cst: obj) =
    Assert.False(ClassTrib.IsValid value (Some cst))
