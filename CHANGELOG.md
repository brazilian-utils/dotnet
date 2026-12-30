# 3.0.0

The functions that already existed now follow the contract shared by every brazilian-utils library, with the JavaScript one as the reference.

## Migrating from 2.x

1. Recompile. Many `string` parameters became `obj`, to accept numbers too: F# and C# calls that pass a string compile without changes, but a library compiled against 2.x does not find the old functions.
2. If you validate alphanumeric CNPJs, use `Cnpj.IsValidWithOptions value (Some 2)`. `Cnpj.IsValid` now accepts only the numeric one.
3. If you need the check digit of a VIN, use `Vin.IsValidWithOptions value (Some true)`.
4. Revalidate stored state registrations and bank accounts: `Ie.IsValid` and `BankAccount.IsValid` now apply the rule of each state and bank.
5. Fix what no longer compiles: `Certidao.IsValid` takes the names of the types, `StateInfo` has no `Timezone` (use `State.GetTimezone`), `Date.BusinessDayOptions` has `IncludeSaturday`, `PixPayloadInfo` has `Description`, and `Cep.GetInfoByAddress` returns `CepAddressInfo`.
6. If you catch the exceptions of `Cep.GetAddressInfo` or `Cep.GetInfoByAddress`, or compare holiday names, read the tables below.

The old lowercase functions (`Pis.isValid`, `LicensePlate.formatLicensePlate`...) still work, with a compiler warning that names the new one.

## New

- Modules: `Cest`, `Cid10`, `ClassTrib`, `CstIbsCbs`, `Gtin`, `Isbn`, `Nbs`, `NfseKey`, `ServiceItem` and `Suframa`.
- Functions: `Cpf.GetInfo`, `Cnpj.GetInfo`, `VoterId.GetInfo`, `LegalProcess.GetInfo`, `Boleto.GetInfo`, `PixPayload.Generate`, `Cep.GetState`, `AreaCode.GetByMunicipalityCode`, `Municipality.GetCodeByName`, `Municipality.ListByAreaCode`, `State.GetCapital`, `State.GetRegions`, `State.ListByRegion`, `Cbo.Format` and `Cfop.Format`.
- Functions ending in `WithOptions`, with the options of the JavaScript library: `Cpf.FormatWithOptions value (Some true) None` pads with zeros.
- `Pis`, `Cnh`, `Renavam`, `VoterId`, `LicensePlate` and `LegalProcess` have the same names as the other modules: `IsValid`, `Format`, `Parse` and `Generate`.

The next sections show what changed in each function.

## Documents

| Function | Before | Now |
|---|---|---|
| `Cnpj.IsValid` | Accepted an alphanumeric CNPJ | Numeric only. Use `Cnpj.IsValidWithOptions value (Some 2)` for the alphanumeric one |
| `Cnpj.Format` | Kept letters: `12.ABC.345/01DE-35` | Keeps digits only. Use `Cnpj.FormatWithOptions value None (Some 2) None` for the alphanumeric one |
| `Cpf.IsValid`, `Cnpj.IsValid`, `Cns.IsValid`, `Caepf.IsValid`, `Cei.IsValid`, `Cno.IsValid` | Ignored any other character: `foo391.838.38test0-66` was valid | Only a space, `.`, `-` or `/` between the groups of the mask |
| `Cpf.Format`, `Cnpj.Format` | Left a separator at the end (`943.`) and kept what was over the length | No separator at the end; what is over the length is dropped |
| `Cns.Format`, `Caepf.Format`, `Cei.Format`, `Cno.Format`, `Certidao.Format` | Kept what was over the length | Dropped |
| `Format` and `Parse` of `Cpf`, `Cnpj`, `Cns`, `Caepf`, `Cei` and `Cno`; `IsValid` of the last four | Took `string` | Take `obj`: a string or an integer |
| `Format` and `Parse` of `Cnh` and `Certidao`, `VoterId.Parse` | Read the digits of a negative or unsafe number | Return `""` |
| `VoterId.Parse` | Kept 13 digits in SP and MG | Keeps 12 |
| `Certidao.IsValid`, `Certidao.GetInfo` | Check digit 0 for a remainder of 0 or 1, and `11 - remainder` for the others | The rule of the CNJ: the remainder itself, with 10 becoming 1 |
| `Certidao.IsValid` | Second parameter: codes, `Some [ 1 ]` | Names, `Some [ "birth" ]` |
| `Certidao.GetInfo` | `Type = "religiousMarriage"` | `Type = "religious-marriage"` |
| `Passport.IsValid`, `Passport.Parse`, `Passport.Format` | Read letters and digits of any alphabet: `FZ١٢٣٤٥٦` was valid | Only `A` to `Z` and `0` to `9` |
| `RegistroProfissional.IsValid` | CRO only as `12345/SP`; CRC transfer only as `/T-MG`; any case for the council | Also `CRO-SP 12345`, with category and suffix, and `T-MG` after any separator; the council in uppercase, and the state of the transfer must exist |

## Places and phone numbers

| Function | Before | Now |
|---|---|---|
| `Cep.IsValid` | Ignored any other character: `abc01310100` was valid | Only a space, `.`, `-` and `/`. Takes `obj`: a string or an integer |
| `Cep.Format` | Left a `-` at the end (`01001-`) and kept what was over 8 digits | No `-` at the end; what is over 8 digits is dropped. Takes `obj` |
| `Cep.Parse`, `Phone.Parse`, `Phone.Format` | Took `string` | Take `obj` |
| `Cep.Generate` | Any 8 digits | Only a CEP inside the range of a state |
| `Cep.GetAddressInfo` | Asked ViaCEP only; `Cep` came as `01001-000`; threw `ArgumentException`, `Exception` or `HttpRequestException` | Asks ViaCEP and BrasilAPI at once; `Cep` is `01001000`; throws `GetAddressInfoValidationException`, `...NotFoundException` or `...ServiceException`. `GetAddressInfoWithOptions` chooses the providers, a time limit and a cancellation token |
| `Cep.GetInfoByAddress` | Returned `AddressInfo list`; an empty list when nothing was found | Returns `CepAddressInfo list`, with every field of ViaCEP; throws `GetInfoByAddressNotFoundException`. The city and the street need 3 characters |
| `AreaCode.GetInfo`, `State.GetByIbgeCode` | A string needed to be only the number | Read the digits of the string: `(0xx11)`, `35/SP`. Accept `int64` |
| `State.List`, `State.GetByIbgeCode`, `State.ListByRegion`, `Cep.GetState` | `StateInfo` had `Timezone` | Removed. Use `State.GetTimezone` |
| `Municipality.List` | The state had to be uppercase | Ignores case and spaces around it |
| `Phone.IsValid`, `Phone.IsValidMobile` | A mobile number could start with 6; other characters were ignored (`11 98765-4321x`) | It starts with 7, 8 or 9; only digits, spaces and `()+./-` |
| `Phone.IsValid`, `Phone.IsValidLandline` | A landline number started with 2 to 5 | 2 to 6 |
| `Phone.IsValid` | Rejected the country code | Accepts `+55`, `0055` and `55` |
| `Phone.IsValidService` | Rejected the country code; knew 22 public service codes | Accepts it; knows the 65 codes of Anatel |
| `Phone.Parse`, `Phone.Format` | Kept the country code of an incomplete number: `+55 11 9` became `55119` | `119` |
| `Phone.Generate` | A mobile number started with 6 to 9; a service one never had 8 digits | It starts with 9; includes `300` and `400` numbers |

## Taxes and official tables

| Function | Before | Now |
|---|---|---|
| `Ie.IsValid` | Checked only the number of digits | Checks the rule of each state: length, prefix and check digits. Many values that were valid are not |
| `NfeKey.IsValid`, `NfeKey.GetInfo` | Any month; any emission type from 1 to 9; separators anywhere; a decreasing `cNF` (`87654321`) was invalid; only digits in the CNPJ | Months 1 to 12; the emission types of each model; separators only between groups of 4; a decreasing `cNF` is accepted, as the MOC does not forbid it; accepts an alphanumeric CNPJ |
| `NfeKey.GetInfo` | For models 62 and 66, `AuthorizationSite` was always `Some 0` and `Code` had 8 digits | They are the 36th character and the 7 digits after it |
| `NfeKey.Parse`, `NfeKey.Format` | Dropped the letters of the CNPJ. Took `string` | Keep them, in uppercase. Take `obj` |
| `Cst.IsValid` | With `icms`, rejected the 2 digits of Table B and the codes 02, 15, 53 and 61 | Accepts them |
| `Csosn.IsValid` | Took `string` | Takes `obj` |
| `LegalNature.IsValid`, `LegalNature.Get`, `LegalNature.GetDescription` | Ignored any other character: `2062a` was valid. Took `string` | Only the last digit can be separated (`206-2`). Take `obj` |
| `LegalNature.Format`, `LegalNature.Parse` | Took `string`; `Format null` threw an exception | Take `obj`; `Format null` returns `""` |
| `LegalNature.ListByCategory` | Accepted spaces around the category; an `int64` returned `[]` | The opposite |
| `LegalNature.Get` | The current code of 3042 was 3301 | 3069, from the CONCLA correspondence table |
| `Cbo.IsValid`, `Cbo.Get` | 22 codes that left the CBO were valid (`225142`); older titles for 224 codes | Only the current table, with its titles |
| `Cbo`, `Cfop`, `Cnae`, `Ncm`: `IsValid`, `Get` | Only one separator between groups | Any number of them: `2124--05` |
| `Cnae.Format`, `Ncm.Format` | Kept what was over the length of the code | It is dropped |
| `Cbo`, `Cfop`, `Cnae`, `Ncm`: `Format`, `Parse` | A negative number lost its sign | It returns `""` |

## Payments

| Function | Before | Now |
|---|---|---|
| `Boleto.IsValid` | Rejected the boletos of taxes and utilities (48 digits, or 44 starting with 8); any currency code; ignored any other character | Accepts them; the currency code is 9, or the boleto has an ISPB; only separators. The same rules as `Boleto.GetInfo` |
| `Boleto.Format` | Applied the 48 digit mask to anything starting with 8 | Only to 48 digits |
| `Bank.GetByCode` | Read the string as a number: found `"0341"`, but not `"341-x"` | Reads the digits of the string, 3 at most: finds `"341-x"`, but not `"0341"` |
| `Bank.GetByIspb` | The string had to be only the number | Ignores the formatting; an ISPB can have letters |
| `BankAccount.IsValid` | Checked almost every bank with modulus 10 or 11 of the account | The rule of Banco do Brasil, Santander, Banrisul, Caixa, Bradesco, Nubank, Itaú, HSBC and Citibank, with their lengths and the `X` and `P` digits. Many values that were valid are not |
| `CreditCard.IsValid` | Accepted separators at the ends and floating point numbers | Only between digits; only integers |
| `Iban.IsValid`, `Iban.GetInfo` | Letters and digits in any position | The layout of the Brazilian IBAN: the branch and the account are digits, the account type is a letter |
| `Iban.Parse` | Took `string` | Takes `obj` |
| `PixKey.GetInfo`, `PixKey.IsValid` | The email followed `Email.IsValid`; rejected an alphanumeric CNPJ; ignored letters around a phone number | The email follows the DICT (`fulano@example` is a key); accepts the CNPJ; rejects the letters |
| `PixPayload.IsValid`, `PixPayload.GetInfo` | Did not check the key, the URL, the currency, the amount, the txid or the lengths; rejected a name with accents | Checks them; the CRC is over UTF-8 |
| `PixPayload.GetInfo` | `WithdrawalFacilitator` came from the field 62-07 | From the field 03 of the account. `PixPayloadInfo` has a new `Description`. A dynamic payload has no `Amount` or `Txid` |

## Currency, dates and text

| Function | Before | Now |
|---|---|---|
| `Currency.Format` | `"abc"` and `null` returned `""`; `"R$ 1.234"` returned `""` | They return `0,00`; `1.234,00` |
| `Currency.Parse` | The last separator was always the decimal one: `"R$ 1.234"`, `"1,00-"` and `"(R$ 1,00)"` returned 0 | It is a thousands separator when 3 or more digits follow it: `1234`. Other characters are ignored: `1` |
| `Currency.Parse`, `Currency.Format` | Punctuation after the last digit made the value unreadable: `Currency.Parse "R$ 1.234,56."` returned 0 | Ignored: `1234.56` |
| `Currency.ConvertToWords` | A negative value was rounded down: `-0.001` was `menos um centavo` | Truncated toward zero: `zero reais` |
| `Currency.ConvertToWords` | Up to 999 trillion; read the cents of any value | Up to 999,999,999,999,999; ignores the cents above 90 trillion |
| `Number.ConvertToWords`, `Currency.ConvertToWords`, `Date.ConvertToWords` | `mil duzentos`, `mil cem` | `mil e duzentos`, `mil e cem`: "e" also before a round hundred at the end |
| `Date.ConvertToWords` | Took `string` and ignored spaces around it | Takes `obj`: a `DateTime`, a `DateOnly` or a string without spaces around it |
| `Date.GetHolidays` | 13 holidays in every year, with today's list | Only the holidays whose law was in force in that year, and also `Páscoa` and `Eleições (primeiro turno)` |
| `Date.GetHolidays` | Names such as `Confraternização Universal` and `Dia do Trabalho` | `Ano novo`, `Dia do trabalhador` |
| `Date.IsHoliday`, `Date.IsBusinessDay`, `Date.AddBusinessDays`, `Date.SubBusinessDays`, `Date.DifferenceInBusinessDays` | Ignored `State` | Read the holidays of the state. An unknown state returns `false` or `None` |
| `Date.DifferenceInBusinessDays` | With `laterDate` before `earlierDate`, counted `laterDate` and not `earlierDate` | Counts `earlierDate` and never `laterDate`, in both directions |
| `Date.BusinessDayOptions` | Two fields | Also `IncludeSaturday`. Add `IncludeSaturday = None` where the record is built |
| `Email.IsValid` | Rejected `xn--` top-level domains; had no length limit | Accepts them; at most 254 characters, with 64 before the `@`, which cannot follow `'` |
| `Text.Capitalize` | Knew 6 prepositions and 7 abbreviations; read only spaces as separators; any word with only roman numeral letters was uppercase (`MC`) | The full lists; hyphens, slashes, apostrophes and punctuation start a word (`Mogi-Guaçu`, `Dias d'Ávila`, `Recife/PE`); roman numerals up to XXXIX |
| `Text.Capitalize` | `Fulano Ltda-me` | `Fulano LTDA-ME` |
| `Vin.IsValid` | Required the check digit; rejected spaces around the value | Does not check it, as Brazilian rules do not require it. Use `Vin.IsValidWithOptions value (Some true)` |

# 2.2.0

Adding new validators: 
    
- CNH
- Moeda (Currency)
- Processos Legais (Legal Process)
- Placas de Carros (License Plates)
- PIS
- Renavam
- Título de Eleitor (Voter Id)

# 2.1.0

- Updating .NET version to version 8.