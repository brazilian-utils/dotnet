/// Runs the shared brazilian-utils conformance suite (vendored in `api-contract/`, never edited
/// here) against this lib. The registry below is the only hand-maintained part: one line per
/// contract function this lib implements. See api-contract/README.md.
///
///   dotnet test BrazilianUtils.Tests --filter "FullyQualifiedName~ApiContractTests"
///
/// Env vars: API_CONTRACT_NETWORK=1 runs the network functions; API_CONTRACT_NO_SKIP=1 ignores
/// skip.json (to see which listed cases fail today and which ones got fixed).
module BrazilianUtils.Tests.ApiContractTests

#nowarn "44" // xUnit's de-serialization constructors are [<Obsolete>] (see ContractTestCase)

open System
open System.Collections
open System.Collections.Generic
open System.Globalization
open System.IO
open System.Text.Json.Nodes
open System.Text.RegularExpressions
open Microsoft.FSharp.Reflection
open Xunit
open Xunit.Abstractions
open Xunit.Sdk
open BrazilianUtils

// ---------------------------------------------------------------------------------------------
// Registry: contract function id -> this lib's function. It takes the case's JSON args and
// returns the lib's result (option -> None is the contract's null); failing = throwing.

/// O argumento `i` como texto; null se omitido. Outro tipo de valor é um erro: a
/// função recebe `string`, e um caso assim não se escreve em F#.
let private str i (args: JsonNode[]) : string =
    if i >= args.Length || isNull args.[i] then null else args.[i].GetValue<string>()

/// Uma data nos casos: `{ "$date": "aaaa-mm-dd" }`.
let private (|Data|_|) (n: JsonNode) : DateTime option =
    match n with
    | :? JsonObject as o when o.ContainsKey "$date" ->
        Some(DateTime.Parse(o.["$date"].GetValue<string>(), CultureInfo.InvariantCulture))
    | _ -> None

/// O valor .NET equivalente a um valor JSON, para as funções que recebem `obj`.
let private paraObj (n: JsonNode) : obj =
    match n with
    | null -> null
    | Data dia -> box dia
    | n when n.GetValueKind() = Text.Json.JsonValueKind.String -> box (n.GetValue<string>())
    | n when n.GetValueKind() = Text.Json.JsonValueKind.Number ->
        match Int64.TryParse(n.ToJsonString(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture) with
        | true, inteiro -> box inteiro
        | _ -> box (Double.Parse(n.ToJsonString(), CultureInfo.InvariantCulture))
    | n -> box n

let private valor i (args: JsonNode[]) : obj = if i >= args.Length then null else paraObj args.[i]

let private num i (args: JsonNode[]) : float = Convert.ToDouble(valor i args, CultureInfo.InvariantCulture)

/// Um argumento opcional: None quando omitido ou null.
let private opt i (args: JsonNode[]) : string option = Option.ofObj (str i args)

/// Um campo do objeto de opções ou de parâmetros do argumento `i`.
let private opcao (nome: string) i (args: JsonNode[]) : JsonNode option =
    if i >= args.Length || isNull args.[i] then None else Option.ofObj args.[i].[nome]

let private ler<'T> nome i args : 'T option = opcao nome i args |> Option.map (fun n -> n.GetValue<'T>())
let private texto nome i args : string option = ler nome i args
let private logico nome i args : bool option = ler nome i args
let private inteiro nome i args : int option = ler nome i args
let private qualquer nome i (args: JsonNode[]) : obj option =
    // Um campo presente com `null` é diferente de um campo omitido.
    if i < args.Length && not (isNull args.[i]) && args.[i].AsObject().ContainsKey nome then Some(paraObj args.[i].[nome]) else None
let private campo nome i args : string = texto nome i args |> Option.toObj

let private lista<'T> nome i args : 'T list option =
    opcao nome i args |> Option.map (fun n -> [ for item in n.AsArray() -> item.GetValue<'T>() ])

let private textos nome i args : string list option = lista nome i args
let private inteiros nome i args : int list option = lista nome i args

/// Uma data. Outro tipo de valor é um erro, como em `str`.
let private paraData (n: JsonNode) : DateTime =
    match n with
    | Data dia -> dia
    | _ -> raise (InvalidOperationException "não é uma data")

let private dia i (args: JsonNode[]) = paraData args.[i]
let private data nome i args = opcao nome i args |> Option.map paraData

/// `date.getHolidays` recebe só o ano ou `{ year, stateCode }`.
let private ano i (args: JsonNode[]) : int =
    match args.[i] with
    | :? JsonObject -> (inteiro "year" i args).Value
    | n -> n.GetValue<int>()

let registry: IDictionary<string, JsonNode[] -> obj> =
    dict [
        "areaCode.getByMunicipalityCode", fun a -> box (AreaCode.GetByMunicipalityCode (valor 0 a))
        "areaCode.getInfo", fun a -> box (AreaCode.GetInfo (valor 0 a))
        "areaCode.listByState", fun a -> box (AreaCode.ListByState (str 0 a))

        "bank.getByCode", fun a -> box (Bank.GetByCode (valor 0 a))
        "bank.getByIspb", fun a -> box (Bank.GetByIspb (valor 0 a))
        "bank.list", fun _ -> box (Bank.List ())

        "bankAccount.isValid",
            fun a ->
                box (
                    BankAccount.IsValid
                        { BankCode = campo "bankCode" 0 a
                          Agency = campo "agency" 0 a
                          Account = campo "account" 0 a
                          Digit = campo "digit" 0 a }
                )

        "boleto.format",
            fun a ->
                if a.Length < 2 then
                    box (Boleto.Format (valor 0 a))
                else
                    box (Boleto.FormatWithOptions (valor 0 a) (logico "pad" 1 a))
        "boleto.generate", fun a -> box (Boleto.GenerateWithOptions (texto "type" 0 a))
        "boleto.getInfo", fun a -> box (Boleto.GetInfo (str 0 a) (data "referenceDate" 1 a))
        "boleto.isValid", fun a -> box (Boleto.IsValid (str 0 a))
        "boleto.parse", fun a -> box (Boleto.Parse (valor 0 a))

        "caepf.format",
            fun a ->
                if a.Length < 2 then
                    box (Caepf.Format (valor 0 a))
                else
                    box (Caepf.FormatWithOptions (valor 0 a) (logico "pad" 1 a))
        "caepf.isValid", fun a -> box (Caepf.IsValid (valor 0 a))
        "caepf.parse", fun a -> box (Caepf.Parse (valor 0 a))

        "cbo.format", fun a -> box (Cbo.Format (valor 0 a) (logico "pad" 1 a))
        "cbo.get", fun a -> box (Cbo.Get (valor 0 a))
        "cbo.isValid", fun a -> box (Cbo.IsValid (valor 0 a))
        "cbo.parse", fun a -> box (Cbo.Parse (valor 0 a))

        "cei.format",
            fun a ->
                if a.Length < 2 then
                    box (Cei.Format (valor 0 a))
                else
                    box (Cei.FormatWithOptions (valor 0 a) (logico "pad" 1 a))
        "cei.isValid", fun a -> box (Cei.IsValid (valor 0 a))
        "cei.parse", fun a -> box (Cei.Parse (valor 0 a))

        "cep.format",
            fun a ->
                if a.Length < 2 then
                    box (Cep.Format (valor 0 a))
                else
                    box (Cep.FormatWithOptions (valor 0 a) (logico "pad" 1 a))
        "cep.generate", fun _ -> box (Cep.Generate ())
        "cep.getAddressInfo",
            fun a ->
                box (Cep.GetAddressInfoWithOptions (valor 0 a) (textos "providers" 1 a) (inteiro "timeoutMs" 1 a) None)
        "cep.getInfoByAddress",
            fun a ->
                box (
                    Cep.GetInfoByAddress
                        { State = campo "federalUnit" 0 a
                          City = campo "city" 0 a
                          Street = campo "street" 0 a }
                )
        "cep.getState", fun a -> box (Cep.GetState (valor 0 a))
        "cep.isValid", fun a -> box (Cep.IsValid (valor 0 a))
        "cep.parse", fun a -> box (Cep.Parse (valor 0 a))

        "certidao.format",
            fun a ->
                if a.Length < 2 then
                    box (Certidao.Format (valor 0 a))
                else
                    box (Certidao.FormatWithOptions (valor 0 a) (logico "pad" 1 a))
        "certidao.getInfo", fun a -> box (Certidao.GetInfo (str 0 a))
        "certidao.isValid", fun a -> box (Certidao.IsValid (str 0 a) (textos "accept" 1 a))
        "certidao.parse", fun a -> box (Certidao.Parse (valor 0 a))

        "cest.format", fun a -> box (Cest.Format (valor 0 a) (logico "pad" 1 a))
        "cest.get", fun a -> box (Cest.Get (valor 0 a))
        "cest.isValid", fun a -> box (Cest.IsValid (valor 0 a))
        "cest.parse", fun a -> box (Cest.Parse (valor 0 a))

        "cfop.format", fun a -> box (Cfop.Format (valor 0 a) (logico "pad" 1 a))
        "cfop.get", fun a -> box (Cfop.Get (valor 0 a))
        "cfop.isValid", fun a -> box (Cfop.IsValid (valor 0 a))
        "cfop.parse", fun a -> box (Cfop.Parse (valor 0 a))

        "cid10.format", fun a -> box (Cid10.Format (str 0 a))
        "cid10.get", fun a -> box (Cid10.Get (str 0 a))
        "cid10.isValid", fun a -> box (Cid10.IsValid (str 0 a))
        "cid10.parse", fun a -> box (Cid10.Parse (str 0 a))

        "classTrib.get", fun a -> box (ClassTrib.Get (valor 0 a))
        "classTrib.isValid", fun a -> box (ClassTrib.IsValid (valor 0 a) (qualquer "cst" 1 a))

        "cnae.format",
            fun a ->
                if a.Length < 2 then
                    box (Cnae.Format (valor 0 a))
                else
                    box (Cnae.FormatWithOptions (valor 0 a) (logico "pad" 1 a))
        "cnae.get", fun a -> box (Cnae.Get (valor 0 a))
        "cnae.isValid", fun a -> box (Cnae.IsValid (valor 0 a))
        "cnae.parse", fun a -> box (Cnae.Parse (valor 0 a))

        "cnh.format",
            fun a ->
                if a.Length < 2 then
                    box (Cnh.Format (valor 0 a))
                else
                    box (Cnh.FormatWithOptions (valor 0 a) (logico "pad" 1 a) (logico "obfuscate" 1 a))
        "cnh.generate", fun _ -> box (Cnh.Generate ())
        "cnh.isValid", fun a -> box (Cnh.IsValid (str 0 a))
        "cnh.parse", fun a -> box (Cnh.Parse (valor 0 a))

        "cno.format",
            fun a ->
                if a.Length < 2 then
                    box (Cno.Format (valor 0 a))
                else
                    box (Cno.FormatWithOptions (valor 0 a) (logico "pad" 1 a))
        "cno.isValid", fun a -> box (Cno.IsValid (valor 0 a))
        "cno.parse", fun a -> box (Cno.Parse (valor 0 a))

        "cnpj.format",
            fun a ->
                if a.Length < 2 then
                    box (Cnpj.Format (valor 0 a))
                else
                    box (Cnpj.FormatWithOptions (valor 0 a) (logico "pad" 1 a) (inteiro "version" 1 a) (logico "obfuscate" 1 a))
        "cnpj.generate",
            fun a ->
                match valor 0 a with
                | null -> box (Cnpj.Generate())
                | :? int64 as versao -> box (Cnpj.GenerateWithOptions (Some(int versao)) None)
                | _ -> box (Cnpj.GenerateWithOptions (inteiro "version" 0 a) (inteiro "branch" 0 a))
        "cnpj.getInfo", fun a -> box (Cnpj.GetInfo (str 0 a) (inteiro "version" 1 a))
        "cnpj.isValid",
            fun a ->
                if a.Length < 2 then
                    box (Cnpj.IsValid (str 0 a))
                else
                    box (Cnpj.IsValidWithOptions (str 0 a) (inteiro "version" 1 a))
        "cnpj.parse",
            fun a ->
                if a.Length < 2 then
                    box (Cnpj.Parse (valor 0 a))
                else
                    box (Cnpj.ParseWithOptions (valor 0 a) (inteiro "version" 1 a))

        "cns.format",
            fun a ->
                if a.Length < 2 then
                    box (Cns.Format (valor 0 a))
                else
                    box (Cns.FormatWithOptions (valor 0 a) (logico "pad" 1 a))
        "cns.isValid", fun a -> box (Cns.IsValid (valor 0 a))
        "cns.parse", fun a -> box (Cns.Parse (valor 0 a))

        "cpf.format",
            fun a ->
                if a.Length < 2 then
                    box (Cpf.Format (valor 0 a))
                else
                    box (Cpf.FormatWithOptions (valor 0 a) (logico "pad" 1 a) (logico "obfuscate" 1 a))
        "cpf.generate",
            fun a ->
                if a.Length = 0 then
                    box (Cpf.Generate())
                else
                    box (Cpf.GenerateWithOptions (Some(str 0 a)))
        "cpf.getInfo", fun a -> box (Cpf.GetInfo (str 0 a))
        "cpf.isValid", fun a -> box (Cpf.IsValid (str 0 a))
        "cpf.parse", fun a -> box (Cpf.Parse (valor 0 a))

        "creditCard.isValid", fun a -> box (CreditCard.IsValid (valor 0 a))

        "csosn.isValid", fun a -> box (Csosn.IsValid (valor 0 a))

        "cst.isValid", fun a -> box (Cst.IsValid (valor 0 a) (texto "tax" 1 a))

        "cstIbsCbs.get", fun a -> box (CstIbsCbs.Get (valor 0 a))
        "cstIbsCbs.isValid", fun a -> box (CstIbsCbs.IsValid (valor 0 a))

        "currency.convertToWords", fun a -> box (Currency.ConvertToWords (a.[0].GetValue<decimal>()))
        "currency.format",
            fun a ->
                if a.Length < 2 then
                    box (Currency.Format (valor 0 a))
                else
                    box (Currency.FormatWithOptions (valor 0 a) (logico "symbol" 1 a) (inteiro "precision" 1 a))
        "currency.parse",
            fun a ->
                if a.Length < 2 then
                    box (Currency.Parse (str 0 a))
                else
                    box (Currency.ParseWithOptions (str 0 a) (inteiro "precision" 1 a))

        "date.addBusinessDays",
            fun a ->
                box (
                    Date.AddBusinessDays (dia 0 a) (a.[1].GetValue<int>())
                        (Some
                            { IncludeOptionalHolidays = logico "includeOptional" 2 a
                              State = texto "stateCode" 2 a
                              IncludeSaturday = logico "includeSaturday" 2 a })
                )
        "date.subBusinessDays",
            fun a ->
                box (
                    Date.SubBusinessDays (dia 0 a) (a.[1].GetValue<int>())
                        (Some
                            { IncludeOptionalHolidays = logico "includeOptional" 2 a
                              State = texto "stateCode" 2 a
                              IncludeSaturday = logico "includeSaturday" 2 a })
                )
        "date.differenceInBusinessDays",
            fun a ->
                box (
                    Date.DifferenceInBusinessDays (dia 0 a) (dia 1 a)
                        (Some
                            { IncludeOptionalHolidays = logico "includeOptional" 2 a
                              State = texto "stateCode" 2 a
                              IncludeSaturday = logico "includeSaturday" 2 a })
                )
        "date.isBusinessDay",
            fun a ->
                box (
                    Date.IsBusinessDay (dia 0 a)
                        (Some
                            { IncludeOptionalHolidays = logico "includeOptional" 1 a
                              State = texto "stateCode" 1 a
                              IncludeSaturday = logico "includeSaturday" 1 a })
                )
        "date.convertToWords",
            fun a ->
                if a.Length < 2 then
                    box (Date.ConvertToWords (valor 0 a))
                else
                    box (Date.ConvertToWordsWithOptions (valor 0 a) (texto "style" 1 a) (logico "weekday" 1 a))
        "date.getHolidays",
            fun a ->
                if a.[0] :? JsonObject then
                    box (Date.GetHolidaysWithOptions (ano 0 a) (texto "stateCode" 0 a))
                else
                    box (Date.GetHolidays (ano 0 a))
        "date.isHoliday",
            fun a ->
                box (Date.IsHoliday(data "targetDate" 0 a |> Option.map (fun d -> { Date = d; State = texto "stateCode" 0 a })))

        "email.isValid", fun a -> box (Email.IsValid (str 0 a))

        "gtin.getInfo", fun a -> box (Gtin.GetInfo (str 0 a))
        "gtin.isValid", fun a -> box (Gtin.IsValid (str 0 a) (inteiros "lengths" 1 a))

        "iban.format", fun a -> box (Iban.Format (str 0 a))
        "iban.getInfo", fun a -> box (Iban.GetInfo (str 0 a))
        "iban.isValid", fun a -> box (Iban.IsValid (str 0 a))
        "iban.parse", fun a -> box (Iban.Parse (valor 0 a))

        "ie.isValid", fun a -> box (Ie.IsValid (campo "value" 0 a) (campo "stateCode" 0 a))

        "isbn.format", fun a -> box (Isbn.Format (str 0 a))
        "isbn.getInfo", fun a -> box (Isbn.GetInfo (str 0 a))
        "isbn.isValid", fun a -> box (Isbn.IsValid (str 0 a))
        "isbn.parse", fun a -> box (Isbn.Parse (str 0 a))

        "legalNature.format",
            fun a ->
                if a.Length < 2 then
                    box (LegalNature.Format (valor 0 a))
                else
                    box (LegalNature.FormatWithOptions (valor 0 a) (logico "pad" 1 a))
        "legalNature.generate", fun _ -> box (LegalNature.Generate ())
        "legalNature.get", fun a -> box (LegalNature.Get (valor 0 a))
        "legalNature.isValid", fun a -> box (LegalNature.IsValid (valor 0 a))
        "legalNature.parse", fun a -> box (LegalNature.Parse (valor 0 a))
        "legalNature.getDescription", fun a -> box (LegalNature.GetDescription (str 0 a))
        "legalNature.list", fun a -> box (LegalNature.List(logico "includeLegacy" 0 a))
        "legalNature.listByCategory", fun a -> box (LegalNature.ListByCategory (valor 0 a) (logico "includeLegacy" 1 a))

        "legalProcess.format",
            fun a ->
                if a.Length < 2 then
                    box (LegalProcess.Format (valor 0 a))
                else
                    box (LegalProcess.FormatWithOptions (valor 0 a) (logico "pad" 1 a))
        "legalProcess.generate",
            fun a ->
                box (LegalProcess.Generate(if a.Length = 0 then None else Some { Year = inteiro "year" 0 a; Court = inteiro "court" 0 a }))
        "legalProcess.getInfo", fun a -> box (LegalProcess.GetInfo (str 0 a))
        "legalProcess.isValid", fun a -> box (LegalProcess.IsValid (str 0 a))
        "legalProcess.parse", fun a -> box (LegalProcess.Parse (valor 0 a))

        "licensePlate.convertToMercosul", fun a -> box (LicensePlate.ConvertToMercosul (str 0 a))
        "licensePlate.format", fun a -> box (LicensePlate.Format (str 0 a))
        "licensePlate.generate", fun a -> box (LicensePlate.Generate(opt 0 a))
        "licensePlate.getFormat", fun a -> box (LicensePlate.GetFormat (str 0 a))
        "licensePlate.isValid",
            fun a ->
                if a.Length < 2 then
                    box (LicensePlate.IsValid (str 0 a))
                else
                    box (LicensePlate.IsValidWithOptions (str 0 a) (texto "format" 1 a))
        "licensePlate.parse", fun a -> box (LicensePlate.Parse (str 0 a))

        "municipality.getByCode", fun a -> box (Municipality.GetByCode (valor 0 a))
        "municipality.getCodeByName",
            fun a ->
                box (Municipality.GetCodeByName (campo "municipalityName" 0 a) (campo "stateCode" 0 a))
        "municipality.list", fun a -> box (Municipality.List(opt 0 a))
        "municipality.listByAreaCode", fun a -> box (Municipality.ListByAreaCode (valor 0 a))

        "nbs.format", fun a -> box (Nbs.Format (valor 0 a) (logico "pad" 1 a))
        "nbs.get", fun a -> box (Nbs.Get (valor 0 a))
        "nbs.isValid", fun a -> box (Nbs.IsValid (valor 0 a))
        "nbs.parse", fun a -> box (Nbs.Parse (valor 0 a))

        "ncm.format",
            fun a ->
                if a.Length < 2 then
                    box (Ncm.Format (valor 0 a))
                else
                    box (Ncm.FormatWithOptions (valor 0 a) (logico "pad" 1 a))
        "ncm.isValid", fun a -> box (Ncm.IsValid (valor 0 a))
        "ncm.parse", fun a -> box (Ncm.Parse (valor 0 a))

        "nfeKey.format",
            fun a ->
                if a.Length < 2 then
                    box (NfeKey.Format (valor 0 a))
                else
                    box (NfeKey.FormatWithOptions (valor 0 a) (logico "pad" 1 a))
        "nfeKey.getInfo", fun a -> box (NfeKey.GetInfo (str 0 a))
        "nfeKey.isValid", fun a -> box (NfeKey.IsValid (str 0 a))
        "nfeKey.parse", fun a -> box (NfeKey.Parse (valor 0 a))

        "nfseKey.getInfo", fun a -> box (NfseKey.GetInfo (str 0 a))
        "nfseKey.isValid", fun a -> box (NfseKey.IsValid (str 0 a))
        "nfseKey.parse", fun a -> box (NfseKey.Parse (valor 0 a))

        "number.convertToWords",
            fun a ->
                if a.Length < 2 then
                    box (Number.ConvertToWords (num 0 a))
                else
                    box (Number.ConvertToWordsWithOptions (num 0 a) (texto "gender" 1 a))

        "passport.format", fun a -> box (Passport.Format (str 0 a))
        "passport.generate", fun _ -> box (Passport.Generate ())
        "passport.isValid", fun a -> box (Passport.IsValid (valor 0 a))
        "passport.parse", fun a -> box (Passport.Parse (str 0 a))

        "phone.format",
            fun a ->
                if a.Length < 2 then
                    box (Phone.Format (valor 0 a))
                else
                    box (Phone.FormatWithOptions (valor 0 a) (texto "mask" 1 a) (logico "obfuscate" 1 a))
        "phone.generate", fun a -> box (Phone.Generate(opt 0 a))
        "phone.isValid",
            fun a ->
                if a.Length < 2 then
                    box (Phone.IsValid (str 0 a))
                else
                    box (Phone.IsValidWithOptions (str 0 a) (inteiro "version" 1 a) (textos "accept" 1 a))
        "phone.isValidLandline", fun a -> box (Phone.IsValidLandline (str 0 a))
        "phone.isValidMobile",
            fun a ->
                if a.Length < 2 then
                    box (Phone.IsValidMobile (str 0 a))
                else
                    box (Phone.IsValidMobileWithOptions (str 0 a) (inteiro "version" 1 a))
        "phone.isValidService", fun a -> box (Phone.IsValidService (str 0 a))
        "phone.parse", fun a -> box (Phone.Parse (valor 0 a))
        "phone.removeInternationalDialingCode", fun a -> box (Phone.RemoveInternationalDialingCode (str 0 a))

        "pis.format",
            fun a ->
                if a.Length < 2 then
                    box (Pis.Format (valor 0 a))
                else
                    box (Pis.FormatWithOptions (valor 0 a) (logico "pad" 1 a) (logico "obfuscate" 1 a))
        "pis.generate", fun _ -> box (Pis.Generate ())
        "pis.isValid", fun a -> box (Pis.IsValid (str 0 a))
        "pis.parse", fun a -> box (Pis.Parse (valor 0 a))

        "pixKey.getInfo", fun a -> box (PixKey.GetInfo (str 0 a))
        "pixKey.isValid", fun a -> box (PixKey.IsValid (str 0 a) (textos "accept" 1 a))

        "pixPayload.generate",
            fun a ->
                box (
                    PixPayload.Generate
                        { Key = texto "key" 0 a
                          Url = texto "url" 0 a
                          MerchantName = campo "merchantName" 0 a
                          MerchantCity = campo "merchantCity" 0 a
                          Amount = opcao "amount" 0 a |> Option.map (fun n -> n.GetValue<decimal>())
                          Txid = texto "txid" 0 a
                          Description = texto "description" 0 a }
                )
        "pixPayload.getInfo", fun a -> box (PixPayload.GetInfo (str 0 a))
        "pixPayload.isValid", fun a -> box (PixPayload.IsValid (str 0 a))

        "registroProfissional.isValid",
            fun a ->
                box (
                    RegistroProfissional.IsValid
                        { Value = campo "value" 0 a
                          Council = campo "council" 0 a
                          State = texto "stateCode" 0 a }
                )

        "renavam.generate", fun _ -> box (Renavam.Generate ())
        "renavam.isValid", fun a -> box (Renavam.IsValid (valor 0 a))

        "serviceItem.get", fun a -> box (ServiceItem.Get (valor 0 a))
        "serviceItem.isValid", fun a -> box (ServiceItem.IsValid (valor 0 a))

        "state.getByIbgeCode", fun a -> box (State.GetByIbgeCode (valor 0 a))
        "state.getCapital", fun a -> box (State.GetCapital (str 0 a))
        "state.getCodeByName", fun a -> box (State.GetCodeByName (str 0 a))
        "state.getNameByCode", fun a -> box (State.GetNameByCode (str 0 a))
        "state.getTimezone", fun a -> box (State.GetTimezone (str 0 a))
        "state.listByRegion", fun a -> box (State.ListByRegion (str 0 a))
        "state.getRegions", fun _ -> box (State.GetRegions ())
        "state.list", fun _ -> box (State.List ())

        "suframa.format", fun a -> box (Suframa.Format (valor 0 a) (logico "pad" 1 a))
        "suframa.generate", fun _ -> box (Suframa.Generate ())
        "suframa.isValid", fun a -> box (Suframa.IsValid (str 0 a))
        "suframa.parse", fun a -> box (Suframa.Parse (valor 0 a))

        "text.capitalize",
            fun a ->
                if a.Length < 2 then
                    box (Text.Capitalize (str 0 a))
                else
                    box (Text.CapitalizeWithOptions (str 0 a) (textos "lowerCaseWords" 1 a) (textos "upperCaseWords" 1 a))
        "text.removeAccents", fun a -> box (Text.RemoveAccents (str 0 a))

        "vin.isValid",
            fun a ->
                if a.Length < 2 then
                    box (Vin.IsValid (str 0 a))
                else
                    box (Vin.IsValidWithOptions (str 0 a) (logico "checkDigit" 1 a))

        "voterId.format",
            fun a ->
                if a.Length < 2 then
                    box (VoterId.Format (valor 0 a))
                else
                    box (VoterId.FormatWithOptions (valor 0 a) (logico "pad" 1 a) (logico "obfuscate" 1 a))
        "voterId.generate", fun a -> box (VoterId.Generate(opt 0 a))
        "voterId.getInfo", fun a -> box (VoterId.GetInfo (str 0 a))
        "voterId.isValid", fun a -> box (VoterId.IsValid (str 0 a))
        "voterId.parse", fun a -> box (VoterId.Parse (valor 0 a))
    ]

// ---------------------------------------------------------------------------------------------
// Suite loading.

type ContractCase = { Id: string; Function: JsonNode; Case: JsonNode }

/// `api-contract/` of this repository, found upwards from the test binaries or the cwd.
let private contractDir =
    lazy
        (let rec up (dir: DirectoryInfo) =
            if isNull dir then None
            elif File.Exists(Path.Combine(dir.FullName, "api-contract", "cases", "index.json")) then
                Some(Path.Combine(dir.FullName, "api-contract"))
            else up dir.Parent

         [ AppContext.BaseDirectory; Directory.GetCurrentDirectory() ]
         |> List.tryPick (DirectoryInfo >> up)
         |> Option.defaultWith (fun () -> failwith "api-contract/cases/index.json not found above the test binaries"))

let private readJson (path: string) =
    JsonNode.Parse(File.ReadAllText(Path.Combine(contractDir.Value, path)))

let private env name = Environment.GetEnvironmentVariable name = "1"

/// Contract functions, by id.
let private functions =
    lazy
        (let index = readJson "cases/index.json"

         [ for d in index.["domains"].AsArray() do
               for f in (readJson $"cases/{d.GetValue<string>()}.json").["functions"].AsArray() ->
                   f.["id"].GetValue<string>(), f ]
         |> dict)

/// Every case, by case id; a function this lib does not implement is one row, by function id.
let private cases =
    lazy
        (dict [
            for KeyValue(id, f) in functions.Value do
                if registry.ContainsKey id then
                    for c in f.["cases"].AsArray() ->
                        let caseId = c.["id"].GetValue<string>()
                        caseId, { Id = caseId; Function = f; Case = c }
                else
                    yield id, { Id = id; Function = f; Case = null }
        ])

let private skipList =
    lazy
        (if env "API_CONTRACT_NO_SKIP" then
             Map.empty
         else
             [ for KeyValue(id, reason) in readJson("skip.json").AsObject() -> id, reason.GetValue<string>() ]
             |> Map.ofList)

/// Why a case does not run, if it does not.
let skipReason (caseId: string) : string option =
    let c = cases.Value.[caseId]
    let fnId = c.Function.["id"].GetValue<string>()
    let expect = if isNull c.Case then null else c.Case.["expect"].AsObject()

    if not (registry.ContainsKey fnId) then
        Some "not implemented"
    elif (match c.Function.["network"] with
          | null -> false
          | n -> n.GetValue<bool>())
         && not (env "API_CONTRACT_NETWORK") then
        Some "network function (set API_CONTRACT_NETWORK=1 to run it)"
    elif skipList.Value.ContainsKey caseId then
        Some skipList.Value.[caseId]
    elif expect.ContainsKey "satisfies"
         && not (registry.ContainsKey(expect.["satisfies"].GetValue<string>())) then
        Some(expect.["satisfies"].GetValue<string>() + " is not implemented")
    else
        None

// ---------------------------------------------------------------------------------------------
// Results in JSON form, and the suite's comparison rules (cases/index.json -> comparison).

let rec toJson (o: obj) : JsonNode =
    match o with
    | null -> null // also F# None
    | :? string as s -> JsonValue.Create s
    | :? bool as b -> JsonValue.Create b
    | :? char as c -> JsonValue.Create(string c)
    | :? int
    | :? int64
    | :? int16
    | :? byte
    | :? uint32
    | :? uint64
    | :? decimal
    | :? float
    | :? float32 -> JsonNode.Parse(Convert.ToString(o, CultureInfo.InvariantCulture))
    | :? DateTime as d -> JsonValue.Create(d.ToString("yyyy-MM-dd"))
    | :? DateOnly as d -> JsonValue.Create(d.ToString("yyyy-MM-dd"))
    | :? Map<string, string> as m ->
        let obj = JsonObject()
        for kv in m do
            obj.[kv.Key] <- JsonValue.Create kv.Value
        obj
    | :? IDictionary as d ->
        let obj = JsonObject()
        for k in d.Keys do
            obj.[string k] <- toJson d.[k]
        obj
    | _ ->
        let t = o.GetType()

        if FSharpType.IsUnion(t, true) && not (t.IsGenericType && t.GetGenericTypeDefinition() = typedefof<list<_>>) then
            let case, fields = FSharpValue.GetUnionFields(o, t, true)

            match case.Name, fields with
            | ("None" | "ValueNone"), _ -> null
            | ("Some" | "ValueSome" | "Ok"), [| v |] -> toJson v
            | "Error", _ -> failwithf "Error %A" fields
            | name, [||] -> JsonValue.Create name
            | _ -> JsonArray(fields |> Array.map toJson)
        elif FSharpType.IsRecord(t, true) then
            let obj = JsonObject()
            for f in FSharpType.GetRecordFields(t, true) do
                obj.[f.Name] <- toJson (f.GetValue o)
            obj
        elif FSharpType.IsTuple t then
            JsonArray(FSharpValue.GetTupleFields o |> Array.map toJson)
        else
            match o with
            | :? IEnumerable as e -> JsonArray([| for x in e -> toJson x |])
            | _ -> JsonValue.Create(o.ToString())

let private kind (n: JsonNode) =
    if isNull n then None else Some(n.GetValueKind())

let private number (n: JsonNode) =
    Double.Parse(n.ToJsonString(), CultureInfo.InvariantCulture)

let private flatKey (k: string) = Regex.Replace(k.ToLowerInvariant(), "[^a-z0-9]", "")

let rec valuesEqual (expected: JsonNode) (actual: JsonNode) : bool =
    match kind expected, kind actual with
    | None, a -> a.IsNone
    | Some Text.Json.JsonValueKind.Number, Some Text.Json.JsonValueKind.Number ->
        let e, a = number expected, number actual
        abs (e - a) <= 1e-9 * max 1.0 (abs e)
    | Some Text.Json.JsonValueKind.Array, Some Text.Json.JsonValueKind.Array ->
        let e, a = expected.AsArray(), actual.AsArray()
        e.Count = a.Count && Seq.forall2 valuesEqual e a
    | Some Text.Json.JsonValueKind.Object, Some Text.Json.JsonValueKind.Object ->
        let fields (o: JsonNode) =
            o.AsObject() |> Seq.map (fun kv -> flatKey kv.Key, kv.Value) |> Map.ofSeq

        let e, a = fields expected, fields actual
        let get k m = Map.tryFind k m |> Option.toObj

        Set.union (e.Keys |> Set.ofSeq) (a.Keys |> Set.ofSeq)
        |> Set.forall (fun k -> valuesEqual (get k e) (get k a))
    | Some Text.Json.JsonValueKind.String, Some Text.Json.JsonValueKind.String ->
        expected.GetValue<string>() = actual.GetValue<string>()
    | e, a -> e = a && (e = Some Text.Json.JsonValueKind.True || e = Some Text.Json.JsonValueKind.False)

let private readable =
    Text.Json.JsonSerializerOptions(Encoder = Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping)

let private show (n: JsonNode) =
    if isNull n then "null" else n.ToJsonString readable

let private call (fnId: string) (args: JsonNode[]) = toJson (registry.[fnId] args)

let private check (c: ContractCase) =
    let fnId = c.Function.["id"].GetValue<string>()
    let args = c.Case.["args"].AsArray() |> Seq.toArray
    let expect = c.Case.["expect"].AsObject()

    let repeat =
        match c.Case.["repeat"] with
        | null -> 1
        | r -> r.GetValue<int>()

    for _ in 1..repeat do
        if expect.ContainsKey "throws" then
            let outcome =
                try
                    Ok(call fnId args)
                with e ->
                    Error e

            match outcome with
            | Ok v -> failwith $"expected an error, got {show v}"
            | Error _ -> ()
        else
            let actual = call fnId args

            if expect.ContainsKey "returns" then
                let expected = expect.["returns"]

                if not (valuesEqual expected actual) then
                    failwith $"expected {show expected}, got {show actual}"
            elif expect.ContainsKey "matches" then
                let re = expect.["matches"].GetValue<string>()

                if kind actual <> Some Text.Json.JsonValueKind.String
                   || not (Regex.IsMatch(actual.GetValue<string>(), re)) then
                    failwith $"expected /{re}/, got {show actual}"
            elif expect.ContainsKey "satisfies" then
                let target = expect.["satisfies"].GetValue<string>()
                let verdict = call target [| actual |]

                if kind verdict <> Some Text.Json.JsonValueKind.True then
                    failwith $"{show actual} does not satisfy {target} (got {show verdict})"
            else
                failwith $"unknown expectation {expect.ToJsonString()}"

// ---------------------------------------------------------------------------------------------
// xUnit 2 cannot skip a single [<MemberData>] row at run time, so rows are skipped at discovery:
// ContractTheory is a Theory whose discoverer turns every row with a skip reason into a skipped
// test case (with that reason), names every row by its case id (xUnit would show and truncate
// the escaped argument), and always enumerates the rows, even when a runner turns theory
// pre-enumeration off.

type private PreEnumerate(inner: ITestFrameworkDiscoveryOptions) =
    interface ITestFrameworkDiscoveryOptions with
        member _.GetValue<'T>(name: string) : 'T =
            if name = "xunit.discovery.PreEnumerateTheories" then unbox<'T> (box (Nullable true))
            else inner.GetValue<'T> name

        member _.SetValue<'T>(name: string, value: 'T) = inner.SetValue<'T>(name, value)

type ContractTestCase =
    inherit XunitTestCase

    [<Obsolete("Called by the de-serializer")>]
    new() = { inherit XunitTestCase() }

    new(sink, display, displayOptions, testMethod, row) =
        { inherit XunitTestCase(sink, display, displayOptions, testMethod, row) }

    override this.GetDisplayName(_, _) = string this.TestMethodArguments.[0]

type SkippedContractTestCase =
    inherit XunitSkippedDataRowTestCase

    [<Obsolete("Called by the de-serializer")>]
    new() = { inherit XunitSkippedDataRowTestCase() }

    new(sink, display, displayOptions, testMethod, reason, row) =
        { inherit XunitSkippedDataRowTestCase(sink, display, displayOptions, testMethod, reason, row) }

    override this.GetDisplayName(_, _) = string this.TestMethodArguments.[0]

type ContractCaseDiscoverer(sink: IMessageSink) =
    inherit TheoryDiscoverer(sink)

    override _.Discover(options, testMethod, attribute) =
        base.Discover(PreEnumerate options, testMethod, attribute)

    override _.CreateTestCasesForDataRow(options, testMethod, _, row) =
        let display, displayOptions = options.MethodDisplayOrDefault(), options.MethodDisplayOptionsOrDefault()

        match skipReason (string row.[0]) with
        | Some reason -> [ new SkippedContractTestCase(sink, display, displayOptions, testMethod, reason, row) :> IXunitTestCase ]
        | None -> [ new ContractTestCase(sink, display, displayOptions, testMethod, row) ]

[<XunitTestCaseDiscoverer("BrazilianUtils.Tests.ApiContractTests+ContractCaseDiscoverer", "BrazilianUtils.Tests")>]
[<AttributeUsage(AttributeTargets.Method)>]
type ContractTheoryAttribute() =
    inherit TheoryAttribute()

// ---------------------------------------------------------------------------------------------
// Tests.

let caseIds () : seq<obj[]> =
    cases.Value.Keys |> Seq.sort |> Seq.map (fun id -> [| box id |])

/// One test per case, named by its id (skipped with the reason when it does not run).
[<ContractTheory>]
[<MemberData(nameof caseIds)>]
let ``contract case`` (caseId: string) = check cases.Value.[caseId]

[<Fact>]
let ``every registry entry is a contract function`` () =
    let unknown = registry.Keys |> Seq.filter (functions.Value.ContainsKey >> not) |> Seq.toList
    Assert.True(List.isEmpty unknown, $"not in the contract: %A{unknown}")

let equalityPairs () : seq<obj[]> =
    readJson("cases/equality.json").AsArray()
    |> Seq.mapi (fun i p -> [| box i; box (p.["why"].GetValue<string>()) |])

/// The comparison function judges every pair of cases/equality.json like every other lib.
[<Theory(DisplayName = "api-contract equality")>]
[<MemberData(nameof equalityPairs)>]
let ``equality self-test`` (index: int) (why: string) =
    let pair = readJson("cases/equality.json").[index]
    let equal = pair.["equal"].GetValue<bool>()
    Assert.True(valuesEqual pair.["expected"] pair.["actual"] = equal, $"{why}: expected equal = {equal}")
