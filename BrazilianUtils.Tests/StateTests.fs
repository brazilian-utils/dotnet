module BrazilianUtils.Tests.StateTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("SP", "3550308", "São Paulo", "SP")>]
[<InlineData("to", "1721000", "Palmas", "TO")>]
[<InlineData("TO", "1721000", "Palmas", "TO")>]
[<InlineData("RR", "1400100", "Boa Vista", "RR")>]
[<InlineData("DF", "5300108", "Brasília", "DF")>]
[<InlineData(" mg ", "3106200", "Belo Horizonte", "MG")>]
[<InlineData("rj", "3304557", "Rio de Janeiro", "RJ")>]
[<InlineData("PE", "2611606", "Recife", "PE")>]
let shouldGetCapital (stateCode: string) (codigo: string) (nome: string) (uf: string) =
    let esperado : Municipality.MunicipalityInfo option =
        Some { Code = codigo; Name = nome; StateCode = uf }
    Assert.Equal(esperado, State.GetCapital stateCode)

[<Theory>]
[<InlineData(null)>]
[<InlineData("ZZ")>]
[<InlineData("")>]
[<InlineData("   ")>]
[<InlineData("__proto__")>]
[<InlineData("S P")>]
[<InlineData("SPX")>]
let shouldGetCapitalReturnNone (stateCode: string) =
    Assert.Equal(None, State.GetCapital stateCode)

[<Fact>]
let shouldGetCapitalOfEveryState () =
    for estado in State.List () do
        Assert.Equal(Some estado.Code, State.GetCapital estado.Code |> Option.map (fun m -> m.StateCode))

[<Fact>]
let shouldGetRegions () =
    let esperado : State.RegionInfo list =
        [ { Code = "N"; Name = "Norte"; IbgeCode = 1 }
          { Code = "NE"; Name = "Nordeste"; IbgeCode = 2 }
          { Code = "SE"; Name = "Sudeste"; IbgeCode = 3 }
          { Code = "S"; Name = "Sul"; IbgeCode = 4 }
          { Code = "CO"; Name = "Centro-Oeste"; IbgeCode = 5 } ]
    Assert.Equal<State.RegionInfo list>(esperado, State.GetRegions ())

[<Theory>]
[<InlineData("co", "DF GO MT MS")>]
[<InlineData("N", "AC AP AM PA RO RR TO")>]
[<InlineData("NE", "AL BA CE MA PB PE PI RN SE")>]
[<InlineData("SE", "ES MG RJ SP")>]
[<InlineData("S", "PR RS SC")>]
[<InlineData("CO", "DF GO MT MS")>]
[<InlineData(" co ", "DF GO MT MS")>]
[<InlineData("s", "PR RS SC")>]
let shouldListByRegion (regionCode: string) (siglas: string) =
    let resultado = State.ListByRegion regionCode |> List.map (fun e -> e.Code)
    Assert.Equal<string list>(siglas.Split(' ') |> Array.toList, resultado)

[<Theory>]
[<InlineData(null)>]
[<InlineData("X")>]
[<InlineData("")>]
[<InlineData("Norte")>]
[<InlineData("C O")>]
[<InlineData("constructor")>]
let shouldListByRegionBeEmpty (regionCode: string) =
    Assert.Empty(State.ListByRegion regionCode)
