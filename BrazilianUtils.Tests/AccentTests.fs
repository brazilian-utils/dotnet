module BrazilianUtils.Tests.AccentTests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("São João del-Rei", "Sao Joao del-Rei")>]
[<InlineData("ÀÁÂÃÇÉÊÍÓÔÕÚÜ àáâãçéêíóôõúü", "AAAACEEIOOOUU aaaaceeiooouu")>]
[<InlineData("Sa\u0303o", "Sao")>]
let shouldRemoveAccents (value: string) (esperado: string) =
    Assert.Equal(esperado, Text.RemoveAccents value)

// Um emoji cortado ao meio, por exemplo por `Substring`, não é um texto Unicode
// válido.
[<Fact>]
let shouldRemoveAccentsFromInvalidUnicode () =
    Assert.Equal("Joao \uD83D", Text.RemoveAccents "João \uD83D")

[<Fact>]
let shouldListMunicipalitiesInAlphabeticalOrder () =
    let nomes = Municipality.List(Some "AC") |> List.map (fun m -> m.Name) |> List.truncate 3
    Assert.Equal<string list>([ "Acrelândia"; "Assis Brasil"; "Brasiléia" ], nomes)
    Assert.Equal("Abadia de Goiás", (Municipality.List None).Head.Name)
