module BrazilianUtils.Tests.DateTests

open System
open BrazilianUtils
open Xunit

/// Mesmo algoritmo do computus gregoriano usado em `Date.fs`, duplicado
/// aqui só para calcular as datas de Carnaval esperadas; o alvo do teste é
/// `Date.GetHolidays`, não este cálculo.
let private calcularPascoa (ano: int) : DateTime =
    let a = ano % 19
    let b = ano / 100
    let c = ano % 100
    let d = b / 4
    let e = b % 4
    let f = (b + 8) / 25
    let g = (b - f + 1) / 3
    let h = (19 * a + b - d - g + 15) % 30
    let i = c / 4
    let k = c % 4
    let l = (32 + 2 * e + 2 * i - h - k) % 7
    let m = (a + 11 * h + 22 * l) / 451
    let mes = (h + l - 7 * m + 114) / 31
    let dia = ((h + l - 7 * m + 114) % 31) + 1
    DateTime(ano, mes, dia)

[<Fact>]
let holidaysShouldIncludeBothCarnavalDays () =
    // Regressão: só a Terça-feira de Carnaval (Páscoa-47) era retornada;
    // a Segunda-feira de Carnaval (Páscoa-48), facultativa como a terça,
    // não existia na lista.
    let ano = 2026
    let pascoa = calcularPascoa ano
    let segundaCarnaval = pascoa.AddDays(-48.0).Date
    let tercaCarnaval = pascoa.AddDays(-47.0).Date

    let feriados = Date.GetHolidays ano

    Assert.Contains(feriados, (fun f -> f.Date.Date = segundaCarnaval && f.Type = "optional"))
    Assert.Contains(feriados, (fun f -> f.Date.Date = tercaCarnaval && f.Type = "optional"))

[<Fact>]
let holidayCountShouldBeFifteen () =
    Date.GetHolidays 2026
    |> List.length
    |> fun total -> Assert.Equal(15, total)

let private opcoes facultativos uf sabado : Date.BusinessDayOptions option =
    Some { IncludeOptionalHolidays = facultativos; State = uf; IncludeSaturday = sabado }

[<Fact>]
let isHolidayShouldReadTheState () =
    let data = DateTime(2024, 7, 9, 15, 30, 0)
    Assert.False(Date.IsHoliday(Some { Date = data; State = None }))
    Assert.True(Date.IsHoliday(Some { Date = data; State = Some "SP" }))
    Assert.False(Date.IsHoliday(Some { Date = DateTime(2024, 12, 25); State = Some "XX" }))

[<Fact>]
let isBusinessDayShouldReadEveryOption () =
    let sabado = DateTime(2024, 7, 13)
    Assert.False(Date.IsBusinessDay sabado None)
    Assert.True(Date.IsBusinessDay sabado (opcoes None None (Some true)))
    Assert.False(Date.IsBusinessDay (DateTime(2024, 7, 14)) (opcoes None None (Some true)))
    Assert.True(Date.IsBusinessDay (DateTime(2024, 7, 9)) None)
    Assert.False(Date.IsBusinessDay (DateTime(2024, 7, 9)) (opcoes None (Some "SP") None))
    Assert.False(Date.IsBusinessDay (DateTime(2024, 2, 13)) None)
    Assert.True(Date.IsBusinessDay (DateTime(2024, 2, 13)) (opcoes (Some false) None None))

[<Fact>]
let unknownStateShouldNotHaveBusinessDays () =
    let data = DateTime(2024, 7, 10)
    let desconhecido = opcoes None (Some "XX") None
    Assert.False(Date.IsBusinessDay data desconhecido)
    Assert.Equal(None, Date.AddBusinessDays data 0 desconhecido)
    Assert.Equal(None, Date.DifferenceInBusinessDays data data desconhecido)

[<Fact>]
let businessDaysShouldStopAtTheSupportedYears () =
    Assert.Equal(None, Date.AddBusinessDays (DateTime(2099, 12, 31)) 1 None)
    Assert.Equal(None, Date.SubBusinessDays (DateTime(1900, 1, 1)) 1 None)
    Assert.Equal(None, Date.AddBusinessDays (DateTime(2024, 1, 1)) Int32.MaxValue None)
    // O oposto de Int32.MinValue não cabe em um int.
    Assert.Equal(None, Date.SubBusinessDays (DateTime(2024, 1, 1)) Int32.MinValue None)
    Assert.Equal(None, Date.AddBusinessDays (DateTime(2024, 1, 1)) Int32.MinValue None)

[<Fact>]
let addBusinessDaysShouldKeepTheTime () =
    let esperado = Some(DateTime(2024, 7, 15, 10, 20, 30))
    Assert.Equal(esperado, Date.AddBusinessDays (DateTime(2024, 7, 12, 10, 20, 30)) 1 None)

[<Theory>]
[<InlineData("01/01/2024", "primeiro de janeiro de dois mil e vinte e quatro")>]
[<InlineData("2100-03-02", "dois de março de dois mil e cem")>]
[<InlineData(" 01/01/2024", "")>]
[<InlineData("29/02/2023", "")>]
[<InlineData("1/1/2024", "")>]
[<InlineData("01/01/2024\n", "")>]
let convertToWordsShouldReadOnlyTheTwoFormats (valor: string) (esperado: string) =
    Assert.Equal(esperado, Date.ConvertToWords valor)

[<Fact>]
let convertToWordsShouldReadDates () =
    Assert.Equal("dois de março de dois mil e cem", Date.ConvertToWords(DateTime(2100, 3, 2)))
    Assert.Equal("dois de março de dois mil e cem", Date.ConvertToWords(DateOnly(2100, 3, 2)))
    Assert.Equal("", Date.ConvertToWords null)
