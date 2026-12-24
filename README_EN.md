# Brazilian Utils .NET

Utils library for specific Brazilian businesses.

[![Build Status](https://travis-ci.org/brazilian-utils/dotnet.svg?branch=master)](https://travis-ci.org/brazilian-utils/dotnet)
![NuGet](https://img.shields.io/nuget/v/BrazilianUtils.svg)

*[Versão em Português](README.md)*

## Installation

```sh
# dotnet CLI
dotnet add package BrazilianUtils

# Package Manager
PM> Install-Package BrazilianUtils
```

## Usage

- [CPF](#cpf)
- [CNPJ](#cnpj)
- [CAEPF](#caepf)
- [Legal Nature](#legal-nature)
- [CEP](#cep)
- [Municipality](#municipality)
- [State](#state)
- [Area Code](#area-code)
- [Boleto](#boleto)
- [Credit Card](#credit-card)
- [Bank](#bank)
- [Bank Account](#bank-account)
- [IBAN](#iban)
- [Pix Key](#pix-key)
- [BR Code (Pix Copy-and-Paste)](#br-code-pix-copy-and-paste)
- [Phone](#phone)
- [Email](#email)
- [CNH](#cnh)
- [VIN (Chassis)](#vin-chassis)
- [PIS](#pis)
- [RENAVAM](#renavam)
- [CNO](#cno)
- [CEI](#cei)
- [State Registration (IE)](#state-registration-ie)
- [Voter ID](#voter-id)
- [Legal Process](#legal-process)
- [NF-e Access Key](#nf-e-access-key)
- [NFS-e Access Key](#nfs-e-access-key)
- [Civil Registry Certificate](#civil-registry-certificate)
- [Passport](#passport)
- [SUFRAMA](#suframa)
- [Professional License](#professional-license)
- [CNS](#cns)
- [CID-10 (ICD-10)](#cid-10-icd-10)
- [License Plate](#license-plate)
- [GTIN (Barcode)](#gtin-barcode)
- [ISBN](#isbn)
- [CBO](#cbo)
- [CNAE](#cnae)
- [NCM](#ncm)
- [CFOP](#cfop)
- [CST](#cst)
- [CSOSN](#csosn)
- [IBS and CBS Tax Classification](#ibs-and-cbs-tax-classification)
- [CEST](#cest)
- [NBS](#nbs)
- [Service List (LC 116)](#service-list-lc-116)
- [Currency](#currency)
- [Number to Words](#number-to-words)
- [Date](#date)
- [Helpers](#helpers)
- [Text](#text)

---

### CPF

The CPF (Cadastro de Pessoas Físicas) is the Brazilian individual taxpayer registry identification.

#### Validate

```csharp
using BrazilianUtils;

Cpf.IsValid("529.455.577-89");  // true
Cpf.IsValid("52945557789");     // true

Cpf.IsValid("invalid-cpf");     // false
Cpf.IsValid("111.111.111-11");  // false (repdigit)
Cpf.IsValid("");                // false
Cpf.IsValid(null);              // false
```

#### Format

```csharp
Cpf.Format("52945557789");  // "529.455.577-89"
Cpf.FormatWithOptions("52945557789", None, Some true);  // "***.455.577-**" (hides part of the digits)
Cpf.FormatWithOptions("123456789", Some true, None);    // "001.234.567-89" (pads with zeros)
```

#### Remove Formatting

```csharp
Cpf.RemoveSymbols("831.595.621-31");  // "83159562131"
Cpf.Parse("943.895.751-04");          // "94389575104"
```

#### Generate

```csharp
Cpf.Generate();  // "38041016588"
Cpf.GenerateWithOptions(Some "SP");  // "26051553827" (fiscal region digit of SP)
```

#### Query

```csharp
Cpf.GetInfo("123.456.789-09").Value.FiscalRegion;  // "9"
Cpf.GetInfo("123.456.789-09").Value.States;        // ["PR"; "SC"]
```

---

### CNPJ

The CNPJ (Cadastro Nacional da Pessoa Jurídica) is the Brazilian company's legal entity identification number.

#### Validate

```csharp
using BrazilianUtils;

Cnpj.IsValid("11.886.541/0001-85");  // true
Cnpj.IsValid("11886541000185");      // true

Cnpj.IsValid("invalid-cnpj");        // false
Cnpj.IsValid("");                    // false
Cnpj.IsValid(null);                  // false

// Alphanumeric CNPJ (Instrução Normativa RFB nº 2.119)
Cnpj.IsValidWithOptions("12.ABC.345/01DE-35", Some 2);  // true (version 2: accepts the alphanumeric one)
Cnpj.IsValidWithOptions("12.ABC.345/01DE-35", Some 1);  // false (version 1: digits only)
```

#### Format

```csharp
Cnpj.Format("11886541000185");  // "11.886.541/0001-85"
Cnpj.FormatWithOptions("12ABC34501DE35", None, Some 2, None);     // "12.ABC.345/01DE-35"
Cnpj.FormatWithOptions("11886541000185", None, None, Some true);  // "**.886.541/0001-**"
```

#### Remove Formatting

```csharp
Cnpj.RemoveSymbols("10.799.163/9892-71");  // "10799163989271"
Cnpj.Parse("46.843.485/0001-86");          // "46843485000186"
```

#### Generate

```csharp
// Generate numeric CNPJ
Cnpj.Generate();             // "13401551551768"

// Generate alphanumeric CNPJ
Cnpj.GenerateAlphanumeric(); // "AB12CD34EF5601"
Cnpj.GenerateWithOptions(Some 1, Some 2);  // "04136013000224" (branch 0002)
```

#### Query

The second parameter is the version: `Some 2` also accepts the alphanumeric CNPJ.

```csharp
Cnpj.GetInfo("12.345.678/0001-95", None).Value.Root;      // "12345678"
Cnpj.GetInfo("12.ABC.345/01DE-35", Some 2).Value.Branch;  // "01DE"
```

---

### CAEPF

The CAEPF (Cadastro de Atividade Econômica da Pessoa Física) identifies the economic activity of an individual before the Brazilian Federal Revenue.

#### Validate

```csharp
using BrazilianUtils;

Caepf.IsValid("29311861000184");  // true
Caepf.IsValid("invalid-caepf");   // false
```

#### Format

```csharp
Caepf.Format("29311861000184");  // "293.118.610/001-84"
```

---

### Legal Nature

The Legal Nature identifies an entity's type of incorporation according to the CONCLA (Comissão Nacional de Classificação) table published by IBGE.

#### Validate

```csharp
using BrazilianUtils;

LegalNature.IsValid("2062");  // true
LegalNature.IsValid("9999");  // false
```

#### Format

```csharp
LegalNature.Format("2062");  // "206-2"
```

#### Query

```csharp
LegalNature.GetDescription("2062");  // Some "Sociedade Empresária Limitada"
```

---

### CEP

The CEP (Código de Endereçamento Postal) is the Brazilian postal code.

#### Validate

```csharp
using BrazilianUtils;

Cep.IsValid("92990-000");  // true
Cep.IsValid("92990000");   // true

Cep.IsValid("12345");      // false (wrong length)
Cep.IsValid("invalid");    // false
```

#### Format

```csharp
Cep.Format("92990000");  // "92990-000"
```

#### Remove Formatting

```csharp
Cep.RemoveSymbols("91906-292");  // "91906292"
Cep.Parse("01001-000");          // "01001000"
```

#### Generate

```csharp
Cep.Generate();  // "06156069"
```

#### Query

State of a CEP, by the Correios range (no network access).

```csharp
Cep.GetState("01310-100").Value.Code;  // "SP"
Cep.GetState("78900-000");             // None (outside every range)
```

Address of a CEP and CEPs of a street (over the network). The exceptions are in the documentation of the functions.

```csharp
Cep.GetAddressInfo("01001-000").Street;  // "Praça da Sé"
Cep.GetAddressInfoWithOptions("01001-000", Some ["viacep"], Some 5000, None).City;  // "São Paulo"
Cep.GetInfoByAddress({ State = "SP"; City = "São Paulo"; Street = "Praça da Sé" });
```

---

### Municipality

Looks up Brazilian municipalities published by IBGE by their 7-digit code, or lists every municipality of a state.

#### Query

```csharp
using BrazilianUtils;

Municipality.GetByCode("5200050");  // Some { Code = "5200050"; Name = "Abadia de Goiás"; StateCode = "GO" }
Municipality.List(Some "GO");       // every municipality of Goiás, sorted by name
Municipality.GetCodeByName("São Paulo", "SP");  // Some "3550308"
Municipality.ListByAreaCode(61);                // Brasília (DF) and the municipalities of Goiás with area code 61
```

---

### State

The 27 Brazilian federative units, with region, IBGE code and timezone.

#### Query

```csharp
using BrazilianUtils;

State.GetNameByCode("SP");         // Some "São Paulo"
State.GetCodeByName("São Paulo");  // Some "SP"
State.GetTimezone("SP");           // Some "America/Sao_Paulo"
State.GetCapital("SP");   // Some { Code = "3550308"; Name = "São Paulo"; StateCode = "SP" }
State.GetRegions();       // the 5 regions: Norte, Nordeste, Sudeste, Sul and Centro-Oeste
State.ListByRegion("S");  // Paraná, Rio Grande do Sul and Santa Catarina
```

---

### Area Code

Looks up the state and region a Brazilian area code (DDD) belongs to.

#### Query

```csharp
using BrazilianUtils;

AreaCode.GetInfo(11).Value.StateName;  // "São Paulo"
AreaCode.ListByState("SP");            // [11; 12; 13; 14; 15; 16; 17; 18; 19]
AreaCode.GetByMunicipalityCode("3550308");  // Some 11
```

---

### Boleto

Validates Brazilian bank slips (boleto bancário) in both 44-digit barcode and 47-digit digitable line formats.

#### Validate

```csharp
using BrazilianUtils;

// Digitable line (47 digits)
Boleto.IsValid("00198.10001 00030.212237 00217.236553 1 35742800321323");  // true

// Barcode (44 digits)
Boleto.IsValid("00193357428003213230001000302122700021723655");  // true

Boleto.IsValid("invalid-boleto");  // false
```

#### Format

```csharp
Boleto.Format("03694928065284362782017695692230200005860034350");
// "03694.92806 52843.627820 17695.692230 2 00005860034350"
```

#### Generate

```csharp
Boleto.Generate();  // "03694928065284362782017695692230200005860034350"
Boleto.GenerateWithOptions(Some "arrecadacao");  // 48 digits (utility bills and taxes)
```

#### Query

Reads the amount (in cents), due date and bank, and also the "arrecadação" slips (utilities and taxes). The second parameter is the reference date (default: today), because the due date factor repeats every 9000 days.

```csharp
Boleto.GetInfo("00190000090114971860168524522114675860000102656", None).Value.Amount;    // 102656L
Boleto.GetInfo("00190000090114971860168524522114675860000102656", None).Value.BankCode;  // "001"
Boleto.GetInfo("846100000005246100291102005460339004695895061080", None).Value.Value;    // Some 24.61M
```

---

### Credit Card

Validates a payment card number (credit or debit) using the Luhn algorithm: 12 to 19 digits and a correct check digit.

#### Validate

```csharp
using BrazilianUtils;

CreditCard.IsValid("4111 1111 1111 1111");  // true
CreditCard.IsValid("1234567890123456");     // false
CreditCard.IsValid("1111111111111111");     // false (repdigit)
```

---

### Bank

Looks up STR (Sistema de Transferência de Reservas) participants published by the Central Bank of Brazil, by COMPE code or by ISPB.

#### Query

```csharp
using BrazilianUtils;

Bank.GetByCode("341");      // Some { Code = "341"; Ispb = "60701190"; Name = "ITAÚ UNIBANCO S.A." }
Bank.GetByIspb("60701190"); // Some { Code = "341"; Ispb = "60701190"; Name = "ITAÚ UNIBANCO S.A." }
```

---

### Bank Account

Validates a Brazilian bank account (bank, branch, account and check digit), recognizing the specific algorithms published for some banks.

#### Validate

```csharp
using BrazilianUtils;

// Itaú: modulus 10 of the branch and the account
BankAccount.IsValid({ BankCode = "341"; Agency = "7554"; Account = "88828"; Digit = "4" });  // true

// Nubank: check digit via the Verhoeff algorithm
BankAccount.IsValid({ BankCode = "260"; Agency = "0001"; Account = "1234567"; Digit = "9" }); // true
```

---

### IBAN

Validates and formats a Brazilian IBAN: `BR` + check digits (ISO 7064 MOD 97-10) + ISPB + branch + account + account type + owner indicator.

#### Validate

```csharp
using BrazilianUtils;

Iban.IsValid("BR46 0000 0000 0000 1000 1234 567C 1");  // true
```

#### Format

```csharp
Iban.Format("BR4600000000000010001234567C1");
// "BR46 0000 0000 0000 1000 1234 567C 1"
```

#### Query

```csharp
Iban.GetInfo("BR4600000000000010001234567C1").Value.BankIspb;  // "00000000"
```

---

### Pix Key

Identifies and validates a Pix key (CPF, CNPJ, e-mail, Brazilian mobile number or random EVP key), following the DICT formats.

#### Validate

```csharp
using BrazilianUtils;

PixKey.IsValid("11988887777", None);  // true (mobile)
PixKey.GetInfo("usuario@exemplo.com");
// Some { Type = "email"; Value = "usuario@exemplo.com" }
```

---

### BR Code (Pix Copy-and-Paste)

Validates a Pix BR Code payload ("copia e cola"): TLV structure, CRC-16 and the receiver's required fields.

#### Validate

```csharp
using BrazilianUtils;

var payload = "00020101021126380014br.gov.bcb.pix0116user@example.com5204000053039865802BR5910LOJA TESTE6009SAO PAULO62070503***6304AF63";

PixPayload.IsValid(payload);  // true
PixPayload.GetInfo(payload).Value.MerchantName;  // "LOJA TESTE"
```

#### Generate

Provide `Key` (static) or `Url` (dynamic), never both. Returns `None` when a field is invalid.

```fsharp
PixPayload.Generate
    { Key = Some "123.456.789-09"
      Url = None
      MerchantName = "Fulano de Tal"
      MerchantCity = "Brasília"
      Amount = Some 123.45M
      Txid = None
      Description = None }
// Some "00020126330014br.gov.bcb.pix0111123456789095204000053039865406123.455802BR5913Fulano de Tal6008Brasilia62070503***630479EE"
```

---

### Phone

Validates Brazilian phone numbers including both mobile and landline formats.

#### Validate

```csharp
using BrazilianUtils;

// Mobile (11 digits with 9th digit)
Phone.IsValid("(51) 99922-3344");  // true
Phone.IsValid("51999223344");      // true

// Landline (10 digits)
Phone.IsValid("(11) 3344-5566");   // true
Phone.IsValid("1133445566");       // true

Phone.IsValid("(11) 9000-0000");   // false (invalid first digit)
Phone.IsValid("1234567");          // false (wrong length)

// Type-specific validation
Phone.IsValidMobile("(51) 99922-3344");    // true
Phone.IsValidLandline("(11) 3344-5566");   // true
Phone.IsValidWithOptions("0800 123 4567", None, Some ["service"]);  // true
```

#### Remove Formatting

```csharp
Phone.RemoveSymbols("(11) 3000-0000");  // "1130000000"
Phone.Parse("+55 11 98888-7777");       // "11988887777"
```

#### Format

```csharp
Phone.Format("988887777");   // "98888-7777"
Phone.Format("1130000000");  // "11300-0000"
Phone.FormatWithOptions("11987654321", Some "nanp", None);           // "(11) 98765-4321"
Phone.FormatWithOptions("11987654321", Some "international", None);  // "+55 11 98765-4321"
Phone.FormatWithOptions("11987654321", Some "nanp", Some true);      // "(11) *****-**21"
```

#### Generate

```csharp
Phone.Generate(Some "mobile");    // "77955978581"
Phone.Generate(Some "landline");  // "8837470481"
```

---

### Email

Validates an e-mail address (a practical subset of the WHATWG HTML "valid e-mail address" standard).

#### Validate

```csharp
using BrazilianUtils;

Email.IsValid("usuario@exemplo.com");  // true
Email.IsValid("usuario@dominio");      // false (no top-level domain)
Email.IsValid("");                     // false
```

---

### CNH

The CNH (Carteira Nacional de Habilitação) is the Brazilian driver's license. Validates the 2022+ format.

#### Validate

```csharp
using BrazilianUtils;

Cnh.IsValid("73918433737");   // true
Cnh.IsValid("739184337-37");  // true (symbols are ignored)

Cnh.IsValid("12345678901");   // false (invalid check digits)
Cnh.IsValid("00000000000");   // false (repdigit)
Cnh.IsValid("A2C45678901");   // false (non-numeric)
```

#### Format

```csharp
Cnh.Format("73918433737");  // "739184337-37"
```

#### Remove Formatting

```csharp
Cnh.Parse("739184337-37");  // "73918433737"
```

#### Generate

```csharp
Cnh.Generate();  // "04253983910"
```

---

### VIN (Chassis)

Structurally validates a VIN (Vehicle Identification Number / chassis): 17 characters, none of the excluded letters `I`, `O`, `Q`, and not all characters the same. The check digit at position 9 (North American rule) is only checked with `IsValidWithOptions`.

#### Validate

```csharp
using BrazilianUtils;

Vin.IsValid("1HGCM82633A004352");  // true

Vin.IsValid("IO1CM82633A004352");     // false (letters I/O/Q are not allowed)
Vin.IsValid("11111111111111111");    // false (repeated characters)
Vin.IsValidWithOptions("9BWZZZ377VT004251", None);       // true (does not check the check digit)
Vin.IsValidWithOptions("9BWZZZ377VT004251", Some true);  // false
```

---

### PIS

The PIS (Programa de Integração Social) is the Brazilian social integration program identification number.

#### Validate

```csharp
using BrazilianUtils;

Pis.IsValid("55984775363");  // true
Pis.IsValid("36365790380");  // true

Pis.IsValid("12345678901");  // false (invalid check digit)
Pis.IsValid("1234567");      // false (wrong length)
```

#### Format

```csharp
Pis.Format("12345678909");  // "123.45678.90-9"
```

#### Remove Formatting

```csharp
Pis.Parse("123.45678.90-1");  // "12345678901"
```

#### Generate

```csharp
Pis.Generate();  // "55984775363"
```

---

### RENAVAM

The RENAVAM (Registro Nacional de Veículos Automotores) is the Brazilian vehicle registration number.

#### Validate

```csharp
using BrazilianUtils;

Renavam.IsValid("86769597308");  // true

Renavam.IsValid("12345678901");  // false (invalid check digit)
Renavam.IsValid("11111111111");  // false (repdigit)
Renavam.IsValid("1234567");      // false (wrong length)
```

#### Generate

```csharp
Renavam.Generate();  // "61747177505"
```

---

### CNO

The CNO (Cadastro Nacional de Obras) replaced the CEI for civil construction works and keeps the same numbering and check digit rule.

#### Validate

```csharp
using BrazilianUtils;

Cno.IsValid("110840168062");  // true
```

#### Format

```csharp
Cno.Format("111130137368");  // "11.113.01373/68"
```

---

### CEI

The CEI (Cadastro Específico do INSS) identifies a taxpayer before Social Security.

#### Validate

```csharp
using BrazilianUtils;

Cei.IsValid("277297118187");  // true
```

#### Format

```csharp
Cei.Format("277297118187");  // "27.729.71181/87"
```

---

### State Registration (IE)

The state registration (Inscrição Estadual, IE) identifies an ICMS taxpayer. Each state has its own rule for the prefix and the check digits.

#### Validate

```csharp
using BrazilianUtils;

Ie.IsValid("110.042.490.114", "SP");  // true
Ie.IsValid("110.042.490.113", "SP");  // false (wrong check digit)
Ie.IsValid("110.042.490.114", "RJ");  // false (the rule is the one of the given state)
```

---

### Voter ID

The Voter ID (Título de Eleitor) is the Brazilian voter registration document.

#### Validate

```csharp
using BrazilianUtils;

VoterId.IsValid("690847092828");  // true
VoterId.IsValid("163204010922");  // true

VoterId.IsValid("123456789012");  // false (invalid check digits)
VoterId.IsValid("12345");         // false (wrong length)
```

#### Format

```csharp
VoterId.Format("690847092828");  // "6908 4709 28 28"
```

#### Remove Formatting

```csharp
VoterId.Parse("690.8470.92.828");         // "690847092828"
VoterId.RemoveSymbols("6908 4709 28 28"); // "690847092828"
```

#### Generate

```csharp
VoterId.Generate(Some "SP");  // "382468120116" (São Paulo)
VoterId.Generate(Some "RJ");  // "897770050361" (Rio de Janeiro)
VoterId.Generate(None);       // "054120452844" (Foreigners)
```

#### Query

```csharp
VoterId.GetInfo("1023 8501 06 71").Value.StateCode;  // Some "PR"
```

---

### Legal Process

Validates Brazilian legal process numbers following the CNJ (Conselho Nacional de Justiça) unified numbering standard.

Format: `NNNNNNN-DD.AAAA.J.TR.OOOO`

- `NNNNNNN`: 7-digit sequential number
- `DD`: 2-digit check digits (Module 97 Base 10, ISO 7064:2003)
- `AAAA`: 4-digit year
- `J`: 1-digit justice segment (1-9)
- `TR`: 2-digit court/tribunal
- `OOOO`: 4-digit origin unit

#### Validate

```csharp
using BrazilianUtils;

LegalProcess.IsValid("0002080-25.2012.5.15.0049");  // true
LegalProcess.IsValid("00020802520125150049");       // true

LegalProcess.IsValid("00020802620125150049");       // false (wrong check digit)
LegalProcess.IsValid("123");                         // false (wrong length)
```

#### Format

```csharp
LegalProcess.Format("00020802520125150049");  // "0002080-25.2012.5.15.0049"
```

#### Remove Formatting

```csharp
LegalProcess.Parse("0002080-25.2012.5.15.0049");  // "00020802520125150049"
```

#### Generate

```csharp
LegalProcess.Generate(Some { Year = Some 2030; Court = Some 5 });  // Some "85516947520305059513"
LegalProcess.Generate(None);  // Random valid legal process ID
```

#### Query

The unit of origin (`OOOO`) is returned without checking whether it exists.

```csharp
LegalProcess.GetInfo("0002080-25.2012.5.15.0049").Value.Segment;  // "labor"
LegalProcess.GetInfo("0002080-25.2012.5.15.0049").Value.Year;     // 2012
```

---

### NF-e Access Key

Validates and parses the 44-digit access key of a DF-e: NF-e (55), NFC-e (65), CT-e (57), MDF-e (58), CT-e OS (67), GTV-e (64), BP-e (63), NF3e (66) and NFCom (62).

#### Validate

```csharp
using BrazilianUtils;

NfeKey.IsValid("35240912345678000199570010000000011111111114");  // true
```

#### Format

```csharp
NfeKey.Format("35240912345678000199570010000000011111111114");
// "3524 0912 3456 7800 0199 5700 1000 0000 0111 1111 1114"
```

#### Query

```csharp
NfeKey.GetInfo("35240912345678000199570010000000011111111114").Value.StateCode;  // "SP"
```

---

### NFS-e Access Key

Validates and reads the 50-character access key of the national-standard NFS-e.

#### Validate

```csharp
using BrazilianUtils;

NfseKey.IsValid("35503082258716523000119000000000001226011357924683");  // true
```

#### Query

```csharp
NfseKey.GetInfo("35503082258716523000119000000000001226011357924683").Value.TaxId;      // "58716523000119"
NfseKey.GetInfo("35503082258716523000119000000000001226011357924683").Value.StateCode;  // "SP"
```

#### Remove Formatting

```csharp
NfseKey.Parse("NFS35503082258716523000119000000000001226011357924683");  // "35503082258716523000119000000000001226011357924683"
```

---

### Civil Registry Certificate

Validates the 32-digit registration number (matrícula) of a Brazilian civil registry certificate (art. 473 of the CNJ National Registrar Code).

#### Validate

```csharp
using BrazilianUtils;

Certidao.IsValid("104539 01 55 2013 1 00012 021 0000123 21", None);  // true
Certidao.IsValid("104539 01 55 2013 1 00012 021 0000123 21", Some ["death"]);  // false (it is a birth certificate)
```

#### Format

```csharp
Certidao.Format("10453901552013100012021000012321");
// "104539 01 55 2013 1 00012 021 0000123 21"
```

---

### Passport

Validates a Brazilian passport number: 2 letters followed by 6 digits. There is no check digit, so a well-formed number is not necessarily real.

#### Validate

```csharp
using BrazilianUtils;

Passport.IsValid("FZ123456");  // true
Passport.IsValid("12345678");  // false (the decimal form is never valid)
```

#### Generate

```csharp
Passport.Generate();  // "IH753095"
```

---

### SUFRAMA

Validates the 9-digit SUFRAMA registration (Manaus Free Trade Zone).

#### Validate

```csharp
using BrazilianUtils;

Suframa.IsValid("12.3456.789");  // true
```

#### Format

```csharp
Suframa.Format("123456789", None);  // "12.3456.789"
```

#### Remove Formatting

```csharp
Suframa.Parse("12.3456.789");  // "123456789"
```

#### Generate

```csharp
Suframa.Generate();  // "123456789"
```

---

### Professional License

Checks only the structure of a professional license/registration (OAB, CRM, CRO, CRP or CRC) — digit count and state — never a check digit.

#### Validate

```csharp
using BrazilianUtils;

RegistroProfissional.IsValid({ Value = "123456/SP"; Council = "OAB"; State = None });     // true
RegistroProfissional.IsValid({ Value = "CRO-SP-TPD 1234"; Council = "CRO"; State = None });  // true
RegistroProfissional.IsValid({ Value = "SP-123456/O-3"; Council = "CRC"; State = None }); // true
```

---

### CNS

The CNS (Cartão Nacional de Saúde) identifies a user of Brazil's public health system (SUS).

#### Validate

```csharp
using BrazilianUtils;

Cns.IsValid("123456789010000");  // true
```

#### Format

```csharp
Cns.Format("123456789010001");  // "123 4567 8901 0001"
```

---

### CID-10 (ICD-10)

Looks up CID-10, the Brazilian Portuguese edition of ICD-10, in the DATASUS table: categories (`A00`) and subcategories (`A00.0`).

#### Query

```csharp
using BrazilianUtils;

Cid10.IsValid("A00.0");  // true
Cid10.IsValid("A00.5");  // false
Cid10.Get("F32.2");      // Some { Code = "F322"; Description = "Episódio depressivo grave sem sintomas psicóticos" }
```

#### Format

```csharp
Cid10.Format("f322");  // "F32.2"
```

#### Remove Formatting

```csharp
Cid10.Parse("A00.0");  // "A000"
```

---

### License Plate

Validates and formats Brazilian vehicle license plates in both old format (LLLNNNN) and Mercosul format (LLLNLNN).

#### Validate

```csharp
using BrazilianUtils;

// Old format (LLLNNNN)
LicensePlate.IsValidWithOptions("ABC1234", Some "LLLNNNN");  // true
LicensePlate.IsValid("ABC1234");               // true

// Mercosul format (LLLNLNN)
LicensePlate.IsValidWithOptions("ABC1D23", Some "LLLNLNN");    // true
LicensePlate.IsValid("ABC1D23");               // true

LicensePlate.IsValid("ABCD123");               // false
```

#### Format

```csharp
LicensePlate.Format("ABC1234");  // "ABC-1234" (old format)
LicensePlate.Format("abc1e34");  // "ABC1E34"  (Mercosul)
```

#### Convert to Mercosul

```csharp
LicensePlate.ConvertToMercosul("ABC4567");  // "ABC4F67"
```

#### Get Format

```csharp
LicensePlate.GetFormat("ABC1234");  // Some "LLLNNNN"
LicensePlate.GetFormat("ABC1D23");  // Some "LLLNLNN"
```

#### Generate

```csharp
LicensePlate.Generate(None);                // "ABC1D23" (Mercosul by default)
LicensePlate.Generate(Some "LLLNLNN");      // "XYZ2E45" (Mercosul)
LicensePlate.Generate(Some "LLLNNNN");      // "ABC1234" (Old format)
```

---

### GTIN (Barcode)

Validates an 8, 12, 13 or 14-digit GTIN (EAN/UPC) by its check digit and reads its GS1 prefix. The prefix tells which GS1 organisation licensed the number, not the product's country of origin.

#### Validate

```csharp
using BrazilianUtils;

Gtin.IsValid("7891000315507", None);        // true
Gtin.IsValid("7891000315507", Some [ 8 ]);  // false (GTIN-8 only)
```

#### Query

```csharp
Gtin.GetInfo("7891000315507").Value.Type;         // "GTIN-13"
Gtin.GetInfo("7891000315507").Value.Prefix;       // "789"
Gtin.GetInfo("7891000315507").Value.IsBrazilian;  // true
```

---

### ISBN

Validates an ISBN-13 and splits its elements (country, publisher, publication) by the ranges of the International ISBN Agency.

#### Validate

```csharp
using BrazilianUtils;

Isbn.IsValid("978-85-333-0227-3");  // true
Isbn.IsValid("978-85-333-0227-4");  // false
```

#### Query

```csharp
Isbn.GetInfo("9788533302273").Value.RegistrationGroup;  // "85"
Isbn.GetInfo("9788533302273").Value.Registrant;         // "333"
Isbn.GetInfo("9788533302273").Value.IsBrazilian;        // true
```

#### Format

```csharp
Isbn.Format("9788533302273");  // "978-85-333-0227-3"
```

#### Remove Formatting

```csharp
Isbn.Parse("978-85-333-0227-3");  // "9788533302273"
```

---

### CBO

Looks up the official CBO 2002 table (Brazilian Classification of Occupations) by its 6-digit code.

#### Query

```csharp
using BrazilianUtils;

Cbo.IsValid("010105");  // true
Cbo.Get("010105");      // Some { Code = "010105"; Description = "Oficial general da aeronáutica" }
```

#### Format

The second parameter (`pad`) fills it with leading zeros.

```csharp
Cbo.Format("212405", None);    // "2124-05"
Cbo.Format(10205, Some true);  // "0102-05"
```

---

### CNAE

Looks up the official CNAE-Subclasses 2.3 table (National Classification of Economic Activities) by its 7-digit code.

#### Query

```csharp
using BrazilianUtils;

Cnae.IsValid("0111301");  // true
Cnae.Get("0111301");      // Some { Code = "0111301"; Description = "CULTIVO DE ARROZ" }
```

#### Format

```csharp
Cnae.Format("0111301");  // "0111-3/01"
```

---

### NCM

Validates an 8-digit NCM code (Nomenclatura Comum do Mercosul) against the current table published by Siscomex.

#### Validate

```csharp
using BrazilianUtils;

Ncm.IsValid("01012100");  // true
```

#### Format

```csharp
Ncm.Format("01012100");  // "0101.21.00"
```

---

### CFOP

Looks up the official CFOP table (Código Fiscal de Operações e Prestações), excluding group/subgroup headers.

#### Query

```csharp
using BrazilianUtils;

Cfop.IsValid("1101");  // true
Cfop.Get("1101");      // Some { Code = "1101"; Description = "Compra para industrialização ou produção rural" }
```

#### Format

The second parameter (`pad`) fills it with leading zeros.

```csharp
Cfop.Format("5102", None);    // "5.102"
Cfop.Format(102, Some true);  // "0.102"
```

---

### CST

Validates a CST code (Código de Situação Tributária) for ICMS, IPI, PIS or COFINS.

#### Validate

```csharp
using BrazilianUtils;

Cst.IsValid("060", Some "icms");  // true
Cst.IsValid("01", Some "pis");    // true
Cst.IsValid("5", None);           // false (a single digit only applies to ICMS, with origin "0")
```

---

### CSOSN

Validates a CSOSN code (Código de Situação da Operação no Simples Nacional) against the official table (Ajuste SINIEF 07/2005).

#### Validate

```csharp
using BrazilianUtils;

Csosn.IsValid("101");  // true
Csosn.IsValid("999");  // false
```

---

### IBS and CBS Tax Classification

Looks up the CST (3 digits) and the cClassTrib (6 digits) of IBS and CBS, the taxes of the Brazilian tax reform, in the table published on the Portal Nacional da NF-e.

#### Query

```csharp
using BrazilianUtils;

CstIbsCbs.IsValid("410");                 // true
CstIbsCbs.Get("410");                     // Some { Code = "410"; Description = "Imunidade e não incidência" }
ClassTrib.IsValid("200001", None);        // true
ClassTrib.IsValid("200001", Some "000");  // false (the cClassTrib does not belong to the given CST)
ClassTrib.Get("000002").Value.Name;       // "Exploração de via"
```

---

### CEST

Looks up the CEST table (tax substitution code) of Convênio ICMS 142/18.

#### Query

```csharp
using BrazilianUtils;

Cest.IsValid("01.001.00");  // true
Cest.Get("05.001.00");      // Some { Code = "0500100"; Description = "Cimento"; Segment = "Cimentos" }
```

#### Format

```csharp
Cest.Format("0100100", None);  // "01.001.00"
```

#### Remove Formatting

```csharp
Cest.Parse("01.001.00");  // "0100100"
```

---

### NBS

Looks up the official NBS 2.0 table (Brazilian Nomenclature of Services).

#### Query

```csharp
using BrazilianUtils;

Nbs.IsValid("1.0101.11.00");  // true
Nbs.Get("1.0101.11.00");      // Some { Code = "101011100"; Description = "Serviços de construção de edificações residenciais de um e dois pavimentos" }
```

#### Format

```csharp
Nbs.Format("101011100", None);  // "1.0101.11.00"
```

#### Remove Formatting

```csharp
Nbs.Parse("1.0101.11.00");  // "101011100"
```

---

### Service List (LC 116)

Looks up the subitems in force of the service list annexed to Lei Complementar 116/2003 (ISS and NFS-e).

#### Query

```csharp
using BrazilianUtils;

ServiceItem.IsValid("1.01");  // true
ServiceItem.IsValid("3.01");  // false (vetoed subitem)
ServiceItem.Get("01.01");     // Some { Code = "1.01"; Description = "Análise e desenvolvimento de sistemas." }
```

---

### Currency

Utilities for Brazilian Real (BRL) currency formatting and text conversion.

#### Format Currency

```csharp
using BrazilianUtils;

Currency.Format(1234.56M);         // "1.234,56"
Currency.Format("R$ 1.234");       // "1.234,00"
Currency.Parse("R$ 1.234,56");     // 1234.56
Currency.FormatWithOptions(1234.56M, Some true, None);     // "R$ 1.234,56"
Currency.FormatWithOptions(-1234.56M, None, Some 3);       // "-1.234,560"
```

#### Convert to Text

```csharp
Currency.ConvertToWords(1523.45M);
// "mil quinhentos e vinte e três reais e quarenta e cinco centavos"

Currency.ConvertToWords(1.00M);
// "um real"

Currency.ConvertToWords(0.50M);
// "cinquenta centavos"

Currency.ConvertToWords(0.00M);
// "zero reais"

Currency.ConvertToWords(-100.00M);
// "menos cem reais"

Currency.ConvertToWords(1000000.00M);
// "um milhão de reais"
```

---

### Number to Words

Converts an integer (the fractional part is truncated) to its Brazilian Portuguese written-out form.

#### Convert to Text

```csharp
using BrazilianUtils;

Number.ConvertToWords(1235.0);  // "mil duzentos e trinta e cinco"
Number.ConvertToWords(1200.0);  // "mil e duzentos"
Number.ConvertToWordsWithOptions(2.0, Some "feminine");  // "duas"
```

---

### Date

Brazilian national holidays and business day calculations (adding, subtracting and diffing dates).

#### Check Holidays and Business Days

```csharp
using BrazilianUtils;

Date.IsBusinessDay(DateTime(2026, 9, 29), None);  // true
Date.IsHoliday(Some { Date = DateTime(2026, 1, 1); State = None });  // true
Date.GetHolidaysWithOptions(2026, Some "SP");  // the national holidays and the ones of São Paulo
```

#### Add and Subtract Business Days

```csharp
Date.AddBusinessDays(DateTime(2026, 9, 29), 5, None);
// Some 2026-10-06

Date.DifferenceInBusinessDays(DateTime(2026, 10, 10), DateTime(2026, 9, 29), None);
// Some 9
```

#### Convert to Text

```csharp
Date.ConvertToWords("01/01/2024");  // "primeiro de janeiro de dois mil e vinte e quatro"
Date.ConvertToWordsWithOptions("01/03/2024", Some "month", Some true);  // "sexta-feira, 1º de março de 2024"
```

---

### Helpers

General utility functions for string manipulation.

#### Extract Only Numbers

```csharp
using BrazilianUtils;

Helpers.OnlyNumbers("123abc456");     // "123456"
Helpers.OnlyNumbers("(11) 9999-0000"); // "1199990000"
Helpers.OnlyNumbers("CPF: 529.455.577-89"); // "52945557789"
```

---

### Text

General utilities for capitalizing and removing accents from Brazilian text (names, company names, addresses).

#### Capitalize

```csharp
using BrazilianUtils;

Text.Capitalize("jose da silva");  // "Jose da Silva"
Text.Capitalize("empresa ltda, recife/pe");  // "Empresa LTDA, Recife/PE"
Text.CapitalizeWithOptions("ana dos santos", Some [], None);  // "Ana Dos Santos"
```

#### Remove Accents

```csharp
Text.RemoveAccents("São Paulo");  // "Sao Paulo"
Text.RemoveAccents("Açaí");       // "Acai"
```

---

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request. For major changes, please open an issue first to discuss what you would like to change.

### Official tables

The `BrazilianUtils.DataGenerator` project generates the files of `BrazilianUtils/Data` from the official source. It is not part of the package. Do not edit a generated file by hand.

```bash
dotnet run --project BrazilianUtils.DataGenerator          # every table
dotnet run --project BrazilianUtils.DataGenerator -- bank  # only the given ones
```

| Name | File | Source |
|---|---|---|
| `area-code` | `municipality-area-codes.json` | Anatel, [Códigos Nacionais](https://informacoes.anatel.gov.br/paineis/areas-tarifarias/codigos-nacionais) |
| `bank` | `banks.json` | Banco Central, [STR participants](https://www.bcb.gov.br/content/estabilidadefinanceira/str1/ParticipantesSTR.csv) |
| `cbo` | `cbo.json` | Ministério do Trabalho e Emprego, [Estrutura CBO](https://cbo.mte.gov.br/cbosite/pages/downloads.jsf) |
| `cest` | `cest.json` | CONFAZ, [Convênio ICMS 142/18](https://www.confaz.fazenda.gov.br/legislacao/convenios/2018/CV142_18) |
| `cid10` | `cid10.json` | DATASUS, [CID-10 V2008](http://www2.datasus.gov.br/cid10/V2008/descrcsv.htm) |
| `class-trib` | `class-trib.json`, `cst-ibs-cbs.json` | [Portal Nacional da NF-e](https://www.nfe.fazenda.gov.br/portal/listaConteudo.aspx?tipoConteudo=/NJarYc9nus=) |
| `isbn` | `isbn-ranges.json` | International ISBN Agency, [Range Message](https://www.isbn-international.org/range_file_generation) |
| `nbs` | `nbs.json` | MDIC, [NBS 2.0](https://www.gov.br/mdic/pt-br/images/REPOSITORIO/scs/decos/NBS/NBSa_2-0.csv) |
| `ncm` | `ncm.json` | [Portal Único Siscomex](https://portalunico.siscomex.gov.br/classif/api/publico/nomenclatura/download/json?perfil=PUBLICO) |
| `service-item` | `service-items.json` | [NFS-e](https://www.gov.br/nfse/pt-br/biblioteca/documentacao-tecnica/documentacao-atual), Annex B |

- The generator checks the format and the number of items of the source, and fails without writing when something does not match. When the data did not change, the file does not change.
- `cbo` and `ncm` only add codes: a code that left the source is still accepted.
- The CBO site requires a reCAPTCHA, so its source is kept in `BrazilianUtils.DataGenerator/Sources`. To update it, download "Estrutura CBO (CSV)", review it, and replace the file and the SHA-256 in `BrazilianUtils.DataGenerator/Cbo.fs`.
- DATASUS only answers over HTTP, so the CID-10 file must have the reviewed SHA-256 set in `BrazilianUtils.DataGenerator/Cid10.fs`. The `U07` codes are maintained there by hand, from the `CID10.DBF` table of the SIM.
- The CEP ranges of each state (Correios), the capitals and the regions (IBGE) are maintained by hand in `Cep.fs` and `State.fs`.
- The retired legal nature codes are maintained by hand in `LegalNature.fs`, from the [CONCLA correspondences](https://concla.ibge.gov.br/classificacoes/correspondencias/natureza-juridica.html).

## Contract cases

The tests also run the [contract cases](https://github.com/brazilian-utils/docs), shared by every brazilian-utils library. They live in `api-contract` and must not be edited here.

```bash
dotnet test BrazilianUtils.Tests --filter "FullyQualifiedName~ApiContractTests"
```

- `ApiContractTests.fs` maps each function of the contract to the function of this library. A new function needs a line there.
- `api-contract/skip.json` lists the cases that do not run, with the reason. With `API_CONTRACT_NO_SKIP=1`, all of them run.
- The CEP lookups over the network only run with `API_CONTRACT_NETWORK=1`.

## License

This project is open source and available under the [MIT License](LICENSE).
