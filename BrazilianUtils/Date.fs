module BrazilianUtils.Date

open System
open System.Globalization
open BrazilianUtils
open Helpers

/// Um feriado brasileiro: nome, data e tipo (nacional, estadual, facultativo
/// ou religioso).
type Holiday =
    { Name: string
      Date: DateTime
      Type: string }

/// Opções para as funções de dia útil: se os feriados facultativos
/// (Carnaval, Corpus Christi) contam (por padrão sim) e um estado cujos
/// feriados também devem contar.
type BusinessDayOptions =
    { IncludeOptionalHolidays: bool option
      State: string option }

/// Parâmetros para verificar se uma data é feriado.
type IsHolidayParams =
    { Date: DateTime
      State: string option }

/// Calcula a data da Páscoa pelo algoritmo do computus gregoriano
/// (algoritmo anônimo/Meeus).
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

let private anoValido (ano: int) : bool = ano >= 1900 && ano <= 2099

let private anoMinimo = 1900
let private anoMaximo = 2099

/// Como a data de um feriado é calculada em cada ano.
type private RegraDeData =
    /// Dia e mês fixos.
    | Fixo of dia: int * mes: int
    /// Dias depois (ou antes, se negativo) da Páscoa.
    | Pascoa of dias: int
    /// Primeiro domingo do mês.
    | PrimeiroDomingo of mes: int
    /// Dia fixo, comemorado no domingo seguinte quando não cai em um domingo.
    | ProximoDomingo of dia: int * mes: int
    /// Dia fixo, antecipado de terça para segunda e adiado de quinta para sexta.
    | PontaDeSemana of dia: int * mes: int

/// Nome, regra, tipo e primeiro e último ano de vigência.
let private feriadosNacionais =
    [ "Ano novo", Fixo(1, 1), "national", anoMinimo, anoMaximo
      "Promulgação da Constituição da República", Fixo(24, 2), "national", anoMinimo, 1930
      "Tiradentes", Fixo(21, 4), "national", anoMinimo, 1930
      "Tiradentes", Fixo(21, 4), "national", 1933, 1948
      "Tiradentes", Fixo(21, 4), "national", 1951, anoMaximo
      "Dia do trabalhador", Fixo(1, 5), "national", 1925, anoMaximo
      "Descobrimento do Brasil", Fixo(3, 5), "national", anoMinimo, 1930
      "Descobrimento do Brasil", Fixo(3, 5), "national", 1936, 1938
      "Fraternidade dos Brasileiros", Fixo(13, 5), "national", anoMinimo, 1930
      "República, Liberdade e Independência dos Povos Americanos", Fixo(14, 7), "national", anoMinimo, 1930
      "Promulgação da Constituição Federal", Fixo(16, 7), "national", 1936, 1937
      "Independência do Brasil", Fixo(7, 9), "national", anoMinimo, anoMaximo
      "Eleições gerais", Fixo(3, 10), "national", 1955, 1955
      "Eleições gerais", Fixo(3, 10), "national", 1958, 1958
      "Eleições (primeiro turno)", Fixo(3, 10), "national", 1990, 1990
      "Eleições (primeiro turno)", Fixo(3, 10), "national", 1994, 1994
      "Descobrimento da América", Fixo(12, 10), "national", anoMinimo, 1930
      "Descobrimento da América", Fixo(12, 10), "national", 1936, 1937
      "Nossa Senhora Aparecida", Fixo(12, 10), "national", 1980, anoMaximo
      "Finados", Fixo(2, 11), "national", anoMinimo, 1948
      "Finados", Fixo(2, 11), "national", 2003, anoMaximo
      "Proclamação da República", Fixo(15, 11), "national", anoMinimo, anoMaximo
      "Dia da Consciência Negra", Fixo(20, 11), "national", 2024, anoMaximo
      "Natal", Fixo(25, 12), "national", 1922, anoMaximo ]

/// Feriados estaduais, com a mesma estrutura dos nacionais.
let private feriadosEstaduais =
    [ "AC",
      [ "Dia do Católico", Fixo(20, 1), "state", 2017, anoMaximo
        "Dia do Evangélico", Fixo(23, 1), "state", 2005, anoMaximo
        "Dia Internacional da Mulher", Fixo(8, 3), "state", 2002, anoMaximo
        "Aniversário do Acre", Fixo(15, 6), "state", 1965, anoMaximo
        "Dia da Amazônia", Fixo(5, 9), "state", 1969, anoMaximo
        "Assinatura do Tratado de Petrópolis", Fixo(17, 11), "state", 1966, anoMaximo ]
      "AL",
      [ "São João", Fixo(24, 6), "state", 1994, anoMaximo
        "São Pedro", Fixo(29, 6), "state", 1994, anoMaximo
        "Dia da Consciência Negra", Fixo(20, 11), "state", 1995, 2023
        "Emancipação Política de Alagoas", Fixo(16, 9), "state", 2011, anoMaximo
        "Dia Estadual do Evangélico", PontaDeSemana(30, 11), "state", 2014, anoMaximo ]
      "AP",
      [ "Dia de São José", Fixo(19, 3), "state", 2003, anoMaximo
        "Dia de Cabralzinho", Fixo(15, 5), "state", 2018, anoMaximo
        "Criação do Território Federal do Amapá", Fixo(13, 9), "state", 1992, anoMaximo
        "Dia Estadual da Consciência Negra", Fixo(20, 11), "state", 2008, 2023 ]
      "AM",
      [ "Elevação do Amazonas à categoria de Província", Fixo(5, 9), "state", 1978, anoMaximo
        "Dia da Consciência Negra", Fixo(20, 11), "state", 2010, 2023
        "Nossa Senhora da Conceição", Fixo(8, 12), "optional", 1999, anoMaximo ]
      "BA",
      [ "Independência da Bahia", Fixo(2, 7), "state", 1990, anoMaximo ]
      "CE",
      [ "Abolição da Escravidão no Ceará", Fixo(25, 3), "state", 2012, anoMaximo ]
      "DF",
      [ "Fundação de Brasília", Fixo(21, 4), "state", 1990, anoMaximo
        "Corpus Christi", Pascoa 60, "state", 1990, anoMaximo
        "Dia do Evangélico", Fixo(30, 11), "state", 1996, anoMaximo ]
      "ES",
      [ "Nossa Senhora da Penha", Pascoa 8, "state", 2020, anoMaximo ]
      "GO",
      [ "Fundação da Cidade de Goiás", Fixo(26, 7), "state", 1986, anoMaximo
        "Lançamento da Pedra Fundamental de Goiânia", Fixo(24, 10), "state", 1986, anoMaximo
        "Dia do Servidor Público", Fixo(28, 10), "state", 1986, anoMaximo
        "Finados", Fixo(2, 11), "state", 1986, 2002 ]
      "MA",
      [ "Adesão do Maranhão à Independência", Fixo(28, 7), "state", 1965, anoMaximo
        "Corpus Christi", Pascoa 60, "state", 2024, anoMaximo
        "Dia Internacional da Mulher", Fixo(8, 3), "state", 2027, anoMaximo ]
      "MT",
      [ "Dia da Consciência Negra", Fixo(20, 11), "state", 2003, 2023 ]
      "MS",
      [ "Criação do Estado de Mato Grosso do Sul", Fixo(11, 10), "state", 1980, anoMaximo ]
      "PA",
      [ "Adesão do Pará à Independência", Fixo(15, 8), "state", 1997, anoMaximo ]
      "PB",
      [ "Data Magna do Estado da Paraíba", Fixo(5, 8), "state", 2016, anoMaximo
        "Fundação da Paraíba", Fixo(5, 8), "state", 1968, 2015
        "Morte de João Pessoa", Fixo(26, 7), "state", 1968, 2015 ]
      "PE",
      [ "Revolução Pernambucana", Fixo(6, 3), "optional", 2008, 2009
        "Revolução Pernambucana", PrimeiroDomingo 3, "state", 2010, 2017
        "Revolução Pernambucana", Fixo(6, 3), "state", 2018, anoMaximo ]
      "PI",
      [ "Dia do Piauí", Fixo(19, 10), "state", 1937, anoMaximo ]
      "PR",
      [ "Emancipação Política do Paraná", Fixo(19, 12), "state", 1963, 2013 ]
      "RJ",
      [ "Carnaval (terça-feira)", Pascoa(-47), "state", 2009, anoMaximo
        "São Jorge", Fixo(23, 4), "state", 2008, anoMaximo
        "Corpus Christi", Pascoa 60, "state", 2026, anoMaximo
        "Dia da Consciência Negra", Fixo(20, 11), "state", 2002, 2023 ]
      "RN",
      [ "Mártires de Cunhaú e Uruaçu", Fixo(3, 10), "state", 2007, anoMaximo ]
      "RS",
      [ "Revolução Farroupilha", Fixo(20, 9), "state", 1995, anoMaximo ]
      "RO",
      [ "Criação do Estado de Rondônia", Fixo(4, 1), "state", 1983, anoMaximo ]
      "RR",
      [ "Criação do Estado de Roraima", Fixo(5, 10), "state", 1992, anoMaximo ]
      "SC",
      [ "Dia do Estado de Santa Catarina", Fixo(11, 8), "state", 2004, 2004
        "Dia do Estado de Santa Catarina", ProximoDomingo(11, 8), "state", 2005, anoMaximo
        "Dia de Santa Catarina de Alexandria", Fixo(25, 11), "state", 1997, 1998
        "Dia de Santa Catarina de Alexandria", ProximoDomingo(25, 11), "state", 1999, anoMaximo ]
      "SP",
      [ "Revolução Constitucionalista", Fixo(9, 7), "state", 1997, anoMaximo
        "Dia da Consciência Negra", Fixo(20, 11), "state", 2023, 2023 ]
      "SE",
      [ "Independência de Sergipe", Fixo(8, 7), "state", 1990, anoMaximo
        "Comemoração Popular da Independência de Sergipe", Fixo(24, 10), "state", 1989, 1999 ]
      "TO",
      [ "Autonomia do Estado do Tocantins", Fixo(18, 3), "state", 1998, 2008
        "Padroeira do Estado (Nossa Senhora da Natividade)", Fixo(8, 9), "state", 1994, anoMaximo
        "Criação do Estado do Tocantins", Fixo(5, 10), "state", 1990, anoMaximo ] ]
    |> Map.ofList

/// O próprio dia, quando é domingo, ou o domingo seguinte.
let private domingoAPartirDe (data: DateTime) : DateTime =
    data.AddDays(float ((7 - int data.DayOfWeek) % 7))

let private resolverData (ano: int) (regra: RegraDeData) : DateTime =
    match regra with
    | Fixo(dia, mes) -> DateTime(ano, mes, dia)
    | Pascoa dias -> (calcularPascoa ano).AddDays(float dias)
    | PrimeiroDomingo mes -> domingoAPartirDe (DateTime(ano, mes, 1))
    | ProximoDomingo(dia, mes) -> domingoAPartirDe (DateTime(ano, mes, dia))
    | PontaDeSemana(dia, mes) ->
        let data = DateTime(ano, mes, dia)
        match data.DayOfWeek with
        | DayOfWeek.Tuesday -> data.AddDays(-1.0)
        | DayOfWeek.Thursday -> data.AddDays(1.0)
        | _ -> data

/// Primeiro turno das eleições: o primeiro domingo de outubro dos anos pares
/// desde 1998, menos em 2020, adiado para 15 de novembro pela pandemia.
let private eleicoes (ano: int) =
    if ano < 1998 || ano % 2 <> 0 then []
    else [ "Eleições (primeiro turno)", (if ano = 2020 then Fixo(15, 11) else PrimeiroDomingo 10), "national" ]

let private datasMoveis =
    [ "Carnaval (segunda-feira)", Pascoa(-48), "optional"
      "Carnaval (terça-feira)", Pascoa(-47), "optional"
      "Sexta-feira Santa", Pascoa(-2), "national"
      "Páscoa", Pascoa 0, "religious"
      "Corpus Christi", Pascoa 60, "optional" ]

let private calcularFeriados (ano: int, uf: string) : Holiday list =
    let vigentes =
        List.choose (fun (nome, regra, tipo, desde, ate) ->
            if ano >= desde && ano <= ate then Some(nome, regra, tipo) else None)
    let resolver =
        List.map (fun (nome, regra, tipo) -> { Name = nome; Date = resolverData ano regra; Type = tipo })
    let nacionais = vigentes feriadosNacionais @ eleicoes ano @ datasMoveis |> resolver
    let estaduais = feriadosEstaduais |> Map.tryFind uf |> Option.defaultValue [] |> vigentes |> resolver

    // Um feriado nacional que o estado também decreta vale com o tipo do estado.
    let mesmo (a: Holiday) (b: Holiday) = a.Name = b.Name && a.Date = b.Date
    let trocados =
        nacionais |> List.map (fun n -> estaduais |> List.tryFind (mesmo n) |> Option.defaultValue n)
    let novos = estaduais |> List.filter (fun e -> not (List.exists (mesmo e) nacionais))
    trocados @ novos |> List.sortBy (fun feriado -> feriado.Date)

let private feriadosPorAno = System.Collections.Concurrent.ConcurrentDictionary<struct (int * string), Holiday list>()

/// Feriados de um ano, ou None quando o ano está fora de 1900 a 2099 ou a UF não
/// existe. Sem UF, só os nacionais.
let private lerFeriados (ano: int) (uf: string option) : Holiday list option =
    let sigla = uf |> Option.map (fun s -> if isNull s then "?" else s.Trim().ToUpperInvariant()) |> Option.defaultValue ""
    if not (anoValido ano) || uf.IsSome && not (siglasDosEstados.Contains sigla) then
        None
    else
        Some(feriadosPorAno.GetOrAdd(struct (ano, sigla), fun (struct (ano, sigla)) -> calcularFeriados (ano, sigla)))

/// Lista os feriados nacionais de um ano, de 1900 a 2099, em ordem de data, com os
/// pontos facultativos ("optional") e as datas religiosas ("religious").
/// `stateCode` inclui os feriados da UF ("state"). Cada feriado só aparece nos
/// anos em que a lei dele vale. Devolve a lista vazia quando o ano está fora do
/// limite ou a UF não existe.
///
/// Examples:
///     GetHolidaysWithOptions 2024 (Some "SP") // inclui 9 de julho
let GetHolidaysWithOptions (year: int) (stateCode: string option) : Holiday list =
    lerFeriados year stateCode |> Option.defaultValue []

/// Retorna os feriados nacionais brasileiros de um ano, ordenados por data.
/// "Dia da Consciência Negra" (20 de novembro) é nacional a partir de 2024.
/// Devolve uma lista vazia para um ano fora do intervalo 1900-2099.
let GetHolidays (year: int) : Holiday list =
    if not (anoValido year) then
        []
    else
        let pascoa = calcularPascoa year
        let fixos =
            [ "Confraternização Universal", DateTime(year, 1, 1), "national"
              "Tiradentes", DateTime(year, 4, 21), "national"
              "Dia do Trabalho", DateTime(year, 5, 1), "national"
              "Independência do Brasil", DateTime(year, 9, 7), "national"
              "Nossa Senhora Aparecida", DateTime(year, 10, 12), "national"
              "Finados", DateTime(year, 11, 2), "national"
              "Proclamação da República", DateTime(year, 11, 15), "national"
              "Natal", DateTime(year, 12, 25), "national" ]

        let consciênciaNegra =
            if year >= 2024 then
                [ "Dia da Consciência Negra", DateTime(year, 11, 20), "national" ]
            else
                []

        let moveis =
            [ "Carnaval", pascoa.AddDays(-48.0), "optional"
              "Carnaval", pascoa.AddDays(-47.0), "optional"
              "Sexta-feira Santa", pascoa.AddDays(-2.0), "national"
              "Corpus Christi", pascoa.AddDays(60.0), "optional" ]

        (fixos @ consciênciaNegra @ moveis)
        |> List.map (fun (nome, data, tipo) -> { Name = nome; Date = data; Type = tipo })
        |> List.sortBy (fun feriado -> feriado.Date)

/// Verifica se uma data é feriado brasileiro (pela data local do calendário).
/// Um estado desconhecido é ignorado; não há tabela de feriados estaduais
/// nesta versão, então apenas feriados nacionais e facultativos são
/// considerados.
let IsHoliday (options: IsHolidayParams option) : bool =
    match options with
    | None -> false
    | Some parametros ->
        if not (anoValido parametros.Date.Year) then
            false
        else
            GetHolidays parametros.Date.Year
            |> List.exists (fun feriado -> feriado.Date.Date = parametros.Date.Date)

/// Verifica se uma data é dia útil brasileiro: não é sábado, domingo, nem um
/// feriado de `GetHolidays`.
let IsBusinessDay (value: DateTime) (options: BusinessDayOptions option) : bool =
    if not (anoValido value.Year) then
        false
    elif value.DayOfWeek = DayOfWeek.Saturday || value.DayOfWeek = DayOfWeek.Sunday then
        false
    else
        let incluirFacultativos =
            options |> Option.bind (fun o -> o.IncludeOptionalHolidays) |> Option.defaultValue true

        GetHolidays value.Year
        |> List.filter (fun feriado -> incluirFacultativos || feriado.Type <> "optional")
        |> List.forall (fun feriado -> feriado.Date.Date <> value.Date)

/// Soma uma quantidade de dias úteis brasileiros a uma data, pulando fins de
/// semana e feriados. Um `amount` de 0 devolve a mesma data, mesmo que não
/// seja dia útil; `amount` negativo anda para trás.
let AddBusinessDays (date: DateTime) (amount: int) (options: BusinessDayOptions option) : DateTime option =
    if not (anoValido date.Year) then
        None
    else
        let passo = if amount >= 0 then 1.0 else -1.0
        let mutable atual = date
        let mutable restante = abs amount
        let mutable valido = true
        while restante > 0 && valido do
            atual <- atual.AddDays(passo)
            if not (anoValido atual.Year) then
                valido <- false
            elif IsBusinessDay atual options then
                restante <- restante - 1
        if valido then Some atual else None

/// Subtrai uma quantidade de dias úteis brasileiros de uma data (o mesmo que
/// `AddBusinessDays` com o `amount` invertido).
let SubBusinessDays (date: DateTime) (amount: int) (options: BusinessDayOptions option) : DateTime option =
    AddBusinessDays date (-amount) options

/// Conta os dias úteis brasileiros entre duas datas: conta `earlierDate`
/// quando é dia útil e todo dia útil estritamente entre as duas;
/// `laterDate` nunca é contado. Negativo quando `laterDate` é anterior a
/// `earlierDate`.
let DifferenceInBusinessDays (laterDate: DateTime) (earlierDate: DateTime) (options: BusinessDayOptions option) : int option =
    if not (anoValido laterDate.Year) || not (anoValido earlierDate.Year) then
        None
    else
        let inicio = earlierDate.Date
        let fim = laterDate.Date
        if inicio = fim then
            Some 0
        else
            let de, ate, sinal = if inicio < fim then inicio, fim, 1 else fim, inicio, -1
            let mutable contagem = 0
            let mutable atual = de
            while atual < ate do
                if IsBusinessDay atual options then
                    contagem <- contagem + 1
                atual <- atual.AddDays(1.0)
            Some (sinal * contagem)

let private mesesPorExtenso =
    [| ""; "janeiro"; "fevereiro"; "março"; "abril"; "maio"; "junho"
       "julho"; "agosto"; "setembro"; "outubro"; "novembro"; "dezembro" |]

let private tentarAnalisarData (texto: string) : DateTime option =
    let formatos = [| "dd/MM/yyyy"; "yyyy-MM-dd" |]
    match DateTime.TryParseExact(texto, formatos, CultureInfo.InvariantCulture, DateTimeStyles.None) with
    | true, data -> Some data
    | false, _ -> None

let private diasDaSemana =
    [| "domingo"; "segunda-feira"; "terça-feira"; "quarta-feira"; "quinta-feira"; "sexta-feira"; "sábado" |]

/// Escreve uma data por extenso. Aceita `DateTime`, `DateOnly` ou texto
/// `dd/mm/aaaa` ou `aaaa-mm-dd`. `style` "month" escreve só o mês por extenso; o
/// padrão, "full", escreve tudo. `weekday` começa pelo dia da semana. Devolve ""
/// quando a data é inválida.
///
/// Examples:
///     ConvertToWordsWithOptions "01/03/2024" None None = "primeiro de março de dois mil e vinte e quatro"
///     ConvertToWordsWithOptions "01/03/2024" (Some "month") (Some true) = "sexta-feira, 1º de março de 2024"
let ConvertToWordsWithOptions (value: obj) (style: string option) (weekday: bool option) : string =
    let data =
        match value with
        | :? DateTime as d -> Some d
        | :? DateOnly as d -> Some(d.ToDateTime TimeOnly.MinValue)
        | :? string as s -> tentarAnalisarData s
        | _ -> None

    match data with
    | None -> ""
    | Some data ->
        let mes = mesesPorExtenso.[data.Month]
        let texto =
            if style = Some "month" then
                let dia = if data.Day = 1 then "1º" else string data.Day
                $"{dia} de {mes} de {data.Year}"
            else
                let dia = if data.Day = 1 then "primeiro" else Number.inteiroPorExtenso false (int64 data.Day)
                $"{dia} de {mes} de {Number.inteiroPorExtenso false (int64 data.Year)}"
        if weekday = Some true then $"{diasDaSemana.[int data.DayOfWeek]}, {texto}" else texto

/// Escreve uma data por extenso, em português brasileiro, minúsculo (ex.:
/// "primeiro de janeiro de dois mil e vinte e quatro").
///
/// `value` é `dd/mm/yyyy` ou ISO `yyyy-mm-dd`. Retorna uma string vazia para
/// uma data inválida ou malformada.
let ConvertToWords (value: string) : string =
    if isNull value then
        ""
    else
        match tentarAnalisarData (value.Trim()) with
        | None -> ""
        | Some data ->
            let diaTexto =
                if data.Day = 1 then "primeiro" else Number.ConvertToWords (float data.Day)
            sprintf "%s de %s de %s" diaTexto mesesPorExtenso.[data.Month] (Number.ConvertToWords (float data.Year))
