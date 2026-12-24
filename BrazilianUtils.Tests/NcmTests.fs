module BrazilianUtils.Tests.NcmTests

open BrazilianUtils
open Xunit

[<Fact>]
let shouldAcceptNewNcm () = Assert.True(Ncm.IsValid "8518.10.20")
