# 3.0.0

The functions that already existed now follow the contract shared by every brazilian-utils library, with the JavaScript one as the reference. Each table shows what changed.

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