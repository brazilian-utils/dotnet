module BrazilianUtils.Tests.Cid10Tests

open BrazilianUtils
open Xunit

[<Theory>]
[<InlineData("I10.0")>]
[<InlineData("A00.2")>]
[<InlineData("A00.5")>]
[<InlineData("I109")>]
[<InlineData("U07.3")>]
[<InlineData("A10")>]
[<InlineData("U09.9")>]
[<InlineData("")>]
[<InlineData("   ")>]
[<InlineData("A0")>]
[<InlineData("A00-0")>]
[<InlineData("A00.00")>]
[<InlineData("A00.0 Cólera")>]
[<InlineData("constructor")>]
let shouldBeInvalid (value: string) =
    Assert.False(Cid10.IsValid value)

[<Theory>]
[<InlineData("A00.0")>]
[<InlineData("A00.9")>]
[<InlineData("A000")>]
[<InlineData("F322")>]
[<InlineData("A00")>]
[<InlineData("I10")>]
[<InlineData("Z99.9")>]
[<InlineData("m54.5")>]
[<InlineData(" M545 ")>]
[<InlineData("U07")>]
[<InlineData("U07.1")>]
[<InlineData("u072")>]
let shouldBeValid (value: string) =
    Assert.True(Cid10.IsValid value)

[<Theory>]
[<InlineData("A00.0", "A000", "Cólera devida a Vibrio cholerae 01, biótipo cholerae")>]
[<InlineData("a000", "A000", "Cólera devida a Vibrio cholerae 01, biótipo cholerae")>]
[<InlineData("F322", "F322", "Episódio depressivo grave sem sintomas psicóticos")>]
[<InlineData("A00", "A00", "Cólera")>]
[<InlineData("F32", "F32", "Episódios depressivos")>]
[<InlineData("I10", "I10", "Hipertensão essencial (primária)")>]
[<InlineData("Z99.9", "Z999", "Dependência de máquina e aparelho capacitante não especificado")>]
[<InlineData("F43.0", "F430", "Reação aguda ao \"stress\"")>]
[<InlineData("Z76.5", "Z765", "Pessoa fingindo ser doente [simulação consciente]")>]
[<InlineData(" m54.5 ", "M545", "Dor lombar baixa")>]
[<InlineData("U07", "U07", "Uso emergencial do U07")>]
[<InlineData("U07.0", "U070", "Doença por cigarro eletrônico")>]
[<InlineData("U07.1", "U071", "Infecção pelo novo Coronavírus (COVID-19)")>]
[<InlineData("U07.2", "U072", "COVID-19, vírus não identificado")>]
let shouldGet (value: string) (code: string) (description: string) =
    let esperado : Cid10.Cid10Info option =
        Some
            { Code = code
              Description = description }
    Assert.Equal(esperado, Cid10.Get value)

[<Theory>]
[<InlineData("A00.5")>]
[<InlineData("I10.0")>]
[<InlineData("A10")>]
[<InlineData("U09.9")>]
[<InlineData("U10.9")>]
[<InlineData("")>]
[<InlineData("   ")>]
[<InlineData("A00-0")>]
[<InlineData("A00.00")>]
[<InlineData("A00.0 Cólera")>]
[<InlineData("constructor")>]
let shouldGetReturnNone (value: string) =
    Assert.Equal(None, Cid10.Get value)

[<Theory>]
[<InlineData("f322", "F32.2")>]
[<InlineData("A000", "A00.0")>]
[<InlineData("M545", "M54.5")>]
[<InlineData("A00.0", "A00.0")>]
[<InlineData("A00", "A00")>]
[<InlineData("A00.", "A00")>]
[<InlineData("A", "A")>]
[<InlineData("A0", "A0")>]
[<InlineData(" A-00/0 ", "A00.0")>]
[<InlineData("A00.01", "A00.0")>]
[<InlineData("A00012345", "A00.0")>]
[<InlineData("Z999", "Z99.9")>]
[<InlineData("0A9Z", "0A9.Z")>]
[<InlineData("", "")>]
[<InlineData(" . ", "")>]
let shouldFormat (value: string) (esperado: string) =
    Assert.Equal(esperado, Cid10.Format value)

[<Theory>]
[<InlineData("A00.0", "A000")>]
[<InlineData("A000", "A000")>]
[<InlineData("A00", "A00")>]
[<InlineData("f32.2", "F322")>]
[<InlineData(" A-0/0.0 ", "A000")>]
[<InlineData("A", "A")>]
[<InlineData("A00.", "A00")>]
[<InlineData("A00.01", "A000")>]
[<InlineData("A00012345", "A000")>]
[<InlineData("0A.9Z", "0A9Z")>]
[<InlineData("", "")>]
[<InlineData(" . ", "")>]
let shouldParse (value: string) (esperado: string) =
    Assert.Equal(esperado, Cid10.Parse value)
