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