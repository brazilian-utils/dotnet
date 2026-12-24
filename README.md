# Brazilian Utils .NET

Biblioteca de utilitários para regras de negócio específicas do Brasil.

[![Build Status](https://travis-ci.org/brazilian-utils/dotnet.svg?branch=master)](https://travis-ci.org/brazilian-utils/dotnet)
![NuGet](https://img.shields.io/nuget/v/BrazilianUtils.svg)

*[English version](README_EN.md)*

## Instalação

```sh
# dotnet CLI
dotnet add package BrazilianUtils

# Package Manager
PM> Install-Package BrazilianUtils
```

## Utilização

- [CPF](#cpf)
- [CNPJ](#cnpj)
- [CAEPF](#caepf)
- [Natureza Jurídica](#natureza-jurídica)
- [CEP](#cep)
- [Município](#município)
- [Estado](#estado)
- [DDD](#ddd)
- [Boleto](#boleto)
- [Cartão de Crédito](#cartão-de-crédito)
- [Banco](#banco)
- [Conta Bancária](#conta-bancária)
- [IBAN](#iban)
- [Chave Pix](#chave-pix)
- [BR Code (Pix Copia e Cola)](#br-code-pix-copia-e-cola)
- [Telefone](#telefone)
- [E-mail](#e-mail)
- [CNH](#cnh)
- [Chassi (VIN)](#chassi-vin)
- [PIS](#pis)
- [RENAVAM](#renavam)
- [CNO](#cno)
- [CEI](#cei)
- [Inscrição Estadual](#inscrição-estadual)
- [Título de Eleitor](#título-de-eleitor)
- [Processo Jurídico](#processo-jurídico)
- [Chave de Acesso da NF-e](#chave-de-acesso-da-nf-e)
- [Chave de Acesso da NFS-e](#chave-de-acesso-da-nfs-e)
- [Certidão de Registro Civil](#certidão-de-registro-civil)
- [Passaporte](#passaporte)
- [SUFRAMA](#suframa)
- [Registro Profissional](#registro-profissional)
- [CNS](#cns)
- [CID-10](#cid-10)
- [Placa de Veículo](#placa-de-veículo)
- [GTIN (Código de Barras)](#gtin-código-de-barras)
- [ISBN](#isbn)
- [CBO](#cbo)
- [CNAE](#cnae)
- [NCM](#ncm)
- [CFOP](#cfop)
- [CST](#cst)
- [CSOSN](#csosn)
- [Classificação Tributária do IBS e da CBS](#classificação-tributária-do-ibs-e-da-cbs)
- [CEST](#cest)
- [NBS](#nbs)
- [Lista de Serviços (LC 116)](#lista-de-serviços-lc-116)
- [Moeda](#moeda)
- [Números por Extenso](#números-por-extenso)
- [Data](#data)
- [Utilitários](#utilitários)
- [Texto](#texto)

---

### CPF

O CPF (Cadastro de Pessoas Físicas) é o registro de identificação do contribuinte individual brasileiro.

#### Validar

```csharp
using BrazilianUtils;

Cpf.IsValid("529.455.577-89");  // true
Cpf.IsValid("52945557789");     // true

Cpf.IsValid("cpf-invalido");    // false
Cpf.IsValid("111.111.111-11");  // false (dígitos repetidos)
Cpf.IsValid("");                // false
Cpf.IsValid(null);              // false
```

#### Formatar

```csharp
Cpf.Format("52945557789");  // "529.455.577-89"
Cpf.FormatWithOptions("52945557789", None, Some true);  // "***.455.577-**" (esconde parte dos dígitos)
Cpf.FormatWithOptions("123456789", Some true, None);    // "001.234.567-89" (completa com zeros)
```

#### Remover Formatação

```csharp
Cpf.RemoveSymbols("831.595.621-31");  // "83159562131"
Cpf.Parse("943.895.751-04");          // "94389575104"
```

#### Gerar

```csharp
Cpf.Generate();  // "38041016588"
Cpf.GenerateWithOptions(Some "SP");  // "26051553827" (dígito da região fiscal de SP)
```

#### Consultar

```csharp
Cpf.GetInfo("123.456.789-09").Value.FiscalRegion;  // "9"
Cpf.GetInfo("123.456.789-09").Value.States;        // ["PR"; "SC"]
```

---

### CNPJ

O CNPJ (Cadastro Nacional da Pessoa Jurídica) é o número de identificação de entidades jurídicas no Brasil.

#### Validar

```csharp
using BrazilianUtils;

Cnpj.IsValid("11.886.541/0001-85");  // true
Cnpj.IsValid("11886541000185");      // true

Cnpj.IsValid("cnpj-invalido");       // false
Cnpj.IsValid("");                    // false
Cnpj.IsValid(null);                  // false

// CNPJ Alfanumérico (Instrução Normativa RFB nº 2.119)
Cnpj.IsValidWithOptions("12.ABC.345/01DE-35", Some 2);  // true (versão 2: aceita o alfanumérico)
Cnpj.IsValidWithOptions("12.ABC.345/01DE-35", Some 1);  // false (versão 1: só dígitos)
```

#### Formatar

```csharp
Cnpj.Format("11886541000185");  // "11.886.541/0001-85"
Cnpj.FormatWithOptions("12ABC34501DE35", None, Some 2, None);     // "12.ABC.345/01DE-35"
Cnpj.FormatWithOptions("11886541000185", None, None, Some true);  // "**.886.541/0001-**"
```

#### Remover Formatação

```csharp
Cnpj.RemoveSymbols("10.799.163/9892-71");  // "10799163989271"
Cnpj.Parse("46.843.485/0001-86");          // "46843485000186"
```

#### Gerar

```csharp
// Gerar CNPJ numérico
Cnpj.Generate();             // "13401551551768"

// Gerar CNPJ alfanumérico
Cnpj.GenerateAlphanumeric(); // "AB12CD34EF5601"
Cnpj.GenerateWithOptions(Some 1, Some 2);  // "04136013000224" (filial 0002)
```

#### Consultar

O segundo parâmetro é a versão: `Some 2` aceita também o CNPJ alfanumérico.

```csharp
Cnpj.GetInfo("12.345.678/0001-95", None).Value.Root;      // "12345678"
Cnpj.GetInfo("12.ABC.345/01DE-35", Some 2).Value.Branch;  // "01DE"
```

---

### CAEPF

O CAEPF (Cadastro de Atividade Econômica da Pessoa Física) identifica a atividade econômica de uma pessoa física perante a Receita Federal.

#### Validar

```csharp
using BrazilianUtils;

Caepf.IsValid("29311861000184");  // true
Caepf.IsValid("caepf-invalido");  // false
```

#### Formatar

```csharp
Caepf.Format("29311861000184");  // "293.118.610/001-84"
```

---

### Natureza Jurídica

A Natureza Jurídica identifica o tipo de constituição de uma entidade perante a tabela CONCLA (Comissão Nacional de Classificação) do IBGE.

#### Validar

```csharp
using BrazilianUtils;

LegalNature.IsValid("2062");  // true
LegalNature.IsValid("9999");  // false
```

#### Formatar

```csharp
LegalNature.Format("2062");  // "206-2"
```

#### Consultar

```csharp
LegalNature.GetDescription("2062");  // Some "Sociedade Empresária Limitada"
```

---

### CEP

O CEP (Código de Endereçamento Postal) é o código postal brasileiro.

#### Validar

```csharp
using BrazilianUtils;

Cep.IsValid("92990-000");  // true
Cep.IsValid("92990000");   // true

Cep.IsValid("12345");      // false (tamanho incorreto)
Cep.IsValid("invalido");   // false
```

#### Formatar

```csharp
Cep.Format("92990000");  // "92990-000"
```

#### Remover Formatação

```csharp
Cep.RemoveSymbols("91906-292");  // "91906292"
Cep.Parse("01001-000");          // "01001000"
```

#### Gerar

```csharp
Cep.Generate();  // "06156069"
```

#### Consultar

Estado de um CEP, pela faixa dos Correios (sem acesso à rede).

```csharp
Cep.GetState("01310-100").Value.Code;  // "SP"
Cep.GetState("78900-000");             // None (fora das faixas)
```

Endereço de um CEP e CEPs de uma rua (com acesso à rede). As exceções estão na documentação das funções.

```csharp
Cep.GetAddressInfo("01001-000").Street;  // "Praça da Sé"
Cep.GetAddressInfoWithOptions("01001-000", Some ["viacep"], Some 5000, None).City;  // "São Paulo"
Cep.GetInfoByAddress({ State = "SP"; City = "São Paulo"; Street = "Praça da Sé" });
```

---

### Município

Consulta municípios brasileiros publicados pelo IBGE pelo código de 7 dígitos, ou lista todos os municípios de um estado.

#### Consultar

```csharp
using BrazilianUtils;

Municipality.GetByCode("5200050");  // Some { Code = "5200050"; Name = "Abadia de Goiás"; StateCode = "GO" }
Municipality.List(Some "GO");       // todos os municípios de Goiás, ordenados por nome
Municipality.GetCodeByName("São Paulo", "SP");  // Some "3550308"
Municipality.ListByAreaCode(61);                // Brasília (DF) e os municípios de Goiás com DDD 61
```

---

### Estado

As 27 unidades federativas brasileiras, com região, código IBGE (cUF) e fuso horário.

#### Consultar

```csharp
using BrazilianUtils;

State.GetNameByCode("SP");         // Some "São Paulo"
State.GetCodeByName("São Paulo");  // Some "SP"
State.GetTimezone("SP");           // Some "America/Sao_Paulo"
State.GetCapital("SP");   // Some { Code = "3550308"; Name = "São Paulo"; StateCode = "SP" }
State.GetRegions();       // as 5 regiões: Norte, Nordeste, Sudeste, Sul e Centro-Oeste
State.ListByRegion("S");  // Paraná, Rio Grande do Sul e Santa Catarina
```

---

### DDD

Consulta o estado e a região correspondentes a um DDD (código de área telefônico) brasileiro.

#### Consultar

```csharp
using BrazilianUtils;

AreaCode.GetInfo(11).Value.StateName;  // "São Paulo"
AreaCode.ListByState("SP");            // [11; 12; 13; 14; 15; 16; 17; 18; 19]
AreaCode.GetByMunicipalityCode("3550308");  // Some 11
```

---

### Boleto

Valida boletos bancários brasileiros nos formatos de código de barras (44 dígitos) e linha digitável (47 dígitos, ou 48 na arrecadação).

#### Validar

```csharp
using BrazilianUtils;

// Linha digitável (47 dígitos)
Boleto.IsValid("00198.10001 00030.212237 00217.236553 1 35742800321323");  // true

// Código de barras (44 dígitos)
Boleto.IsValid("00193357428003213230001000302122700021723655");  // true

Boleto.IsValid("boleto-invalido");  // false
```

#### Formatar

```csharp
Boleto.Format("03694928065284362782017695692230200005860034350");
// "03694.92806 52843.627820 17695.692230 2 00005860034350"
```

#### Gerar

```csharp
Boleto.Generate();  // "03694928065284362782017695692230200005860034350"
Boleto.GenerateWithOptions(Some "arrecadacao");  // 48 dígitos (contas e tributos)
```

#### Consultar

Lê valor (em centavos), vencimento e banco, e também os boletos de arrecadação (convênios e tributos). O segundo parâmetro é a data de referência (padrão: hoje), porque o fator de vencimento se repete a cada 9000 dias.

```csharp
Boleto.GetInfo("00190000090114971860168524522114675860000102656", None).Value.Amount;    // 102656L
Boleto.GetInfo("00190000090114971860168524522114675860000102656", None).Value.BankCode;  // "001"
Boleto.GetInfo("846100000005246100291102005460339004695895061080", None).Value.Value;    // Some 24.61M
```

---

### Cartão de Crédito

Valida um número de cartão de pagamento (crédito ou débito) pelo algoritmo de Luhn: 12 a 19 dígitos e dígito verificador correto.

#### Validar

```csharp
using BrazilianUtils;

CreditCard.IsValid("4111 1111 1111 1111");  // true
CreditCard.IsValid("1234567890123456");     // false
CreditCard.IsValid("1111111111111111");     // false (dígitos repetidos)
```

---

### Banco

Consulta os bancos participantes do STR (Sistema de Transferência de Reservas) publicados pelo Banco Central, pelo código COMPE ou pelo ISPB.

#### Consultar

```csharp
using BrazilianUtils;

Bank.GetByCode("341");      // Some { Code = "341"; Ispb = "60701190"; Name = "ITAÚ UNIBANCO S.A." }
Bank.GetByIspb("60701190"); // Some { Code = "341"; Ispb = "60701190"; Name = "ITAÚ UNIBANCO S.A." }
```

---

### Conta Bancária

Valida uma conta bancária brasileira (banco, agência, conta e dígito verificador), reconhecendo os algoritmos específicos publicados para alguns bancos.

#### Validar

```csharp
using BrazilianUtils;

// Itaú: módulo 10 da agência e da conta
BankAccount.IsValid({ BankCode = "341"; Agency = "7554"; Account = "88828"; Digit = "4" });  // true

// Nubank: dígito verificador pelo algoritmo de Verhoeff
BankAccount.IsValid({ BankCode = "260"; Agency = "0001"; Account = "1234567"; Digit = "9" }); // true
```

---

### IBAN

Valida e formata um IBAN brasileiro: `BR` + dígitos verificadores (ISO 7064 MOD 97-10) + ISPB + agência + conta + tipo de conta + titular.

#### Validar

```csharp
using BrazilianUtils;

Iban.IsValid("BR46 0000 0000 0000 1000 1234 567C 1");  // true
```

#### Formatar

```csharp
Iban.Format("BR4600000000000010001234567C1");
// "BR46 0000 0000 0000 1000 1234 567C 1"
```

#### Consultar

```csharp
Iban.GetInfo("BR4600000000000010001234567C1").Value.BankIspb;  // "00000000"
```

---

### Chave Pix

Identifica e valida uma chave Pix (CPF, CNPJ, e-mail, celular brasileiro ou chave aleatória EVP), conforme os formatos do DICT.

#### Validar

```csharp
using BrazilianUtils;

PixKey.IsValid("11988887777", None);  // true (celular)
PixKey.GetInfo("usuario@exemplo.com");
// Some { Type = "email"; Value = "usuario@exemplo.com" }
```

---

### BR Code (Pix Copia e Cola)

Valida um payload de BR Code do Pix ("copia e cola"): estrutura TLV, CRC-16 e os campos obrigatórios do recebedor.

#### Validar

```csharp
using BrazilianUtils;

var payload = "00020101021126380014br.gov.bcb.pix0116user@example.com5204000053039865802BR5910LOJA TESTE6009SAO PAULO62070503***6304AF63";

PixPayload.IsValid(payload);  // true
PixPayload.GetInfo(payload).Value.MerchantName;  // "LOJA TESTE"
```

#### Gerar

Informe `Key` (estático) ou `Url` (dinâmico), nunca os dois. Devolve `None` quando algum campo é inválido.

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

### Telefone

Valida números de telefone brasileiros, incluindo formatos de celular e telefone fixo.

#### Validar

```csharp
using BrazilianUtils;

// Celular (11 dígitos com o nono dígito)
Phone.IsValid("(51) 99922-3344");  // true
Phone.IsValid("51999223344");      // true

// Telefone fixo (10 dígitos)
Phone.IsValid("(11) 3344-5566");   // true
Phone.IsValid("1133445566");       // true

Phone.IsValid("(11) 9000-0000");   // false (primeiro dígito inválido)
Phone.IsValid("1234567");          // false (tamanho incorreto)

// Validação específica por tipo
Phone.IsValidMobile("(51) 99922-3344");    // true
Phone.IsValidLandline("(11) 3344-5566");   // true
Phone.IsValidWithOptions("0800 123 4567", None, Some ["service"]);  // true
```

#### Remover Formatação

```csharp
Phone.RemoveSymbols("(11) 3000-0000");  // "1130000000"
Phone.Parse("+55 11 98888-7777");       // "11988887777"
```

#### Formatar

```csharp
Phone.Format("988887777");   // "98888-7777"
Phone.Format("1130000000");  // "11300-0000"
Phone.FormatWithOptions("11987654321", Some "nanp", None);           // "(11) 98765-4321"
Phone.FormatWithOptions("11987654321", Some "international", None);  // "+55 11 98765-4321"
Phone.FormatWithOptions("11987654321", Some "nanp", Some true);      // "(11) *****-**21"
```

#### Gerar

```csharp
Phone.Generate(Some "mobile");    // "77955978581"
Phone.Generate(Some "landline");  // "8837470481"
```

---

### E-mail

Valida um endereço de e-mail (subconjunto prático do padrão "valid e-mail address" do WHATWG HTML).

#### Validar

```csharp
using BrazilianUtils;

Email.IsValid("usuario@exemplo.com");  // true
Email.IsValid("usuario@dominio");      // false (sem domínio de topo)
Email.IsValid("");                     // false
```

---

### CNH

A CNH (Carteira Nacional de Habilitação) é a carteira de motorista brasileira. Valida o formato de 2022 em diante.

#### Validar

```csharp
using BrazilianUtils;

Cnh.IsValid("73918433737");   // true
Cnh.IsValid("739184337-37");  // true (símbolos são ignorados)

Cnh.IsValid("12345678901");   // false (dígitos verificadores inválidos)
Cnh.IsValid("00000000000");   // false (dígitos repetidos)
Cnh.IsValid("A2C45678901");   // false (não numérico)
```

#### Formatar

```csharp
Cnh.Format("73918433737");  // "739184337-37"
```

#### Remover Formatação

```csharp
Cnh.Parse("739184337-37");  // "73918433737"
```

#### Gerar

```csharp
Cnh.Generate();  // "04253983910"
```

---

### Chassi (VIN)

Valida estruturalmente um VIN (Vehicle Identification Number / chassi): 17 caracteres, nenhuma das letras excluídas `I`, `O`, `Q`, nem todos os caracteres iguais. O dígito verificador da posição 9 (regra norte-americana) só é conferido com `IsValidWithOptions`.

#### Validar

```csharp
using BrazilianUtils;

Vin.IsValid("1HGCM82633A004352");  // true

Vin.IsValid("IO1CM82633A004352");     // false (letras I/O/Q não são permitidas)
Vin.IsValid("11111111111111111");    // false (caracteres repetidos)
Vin.IsValidWithOptions("9BWZZZ377VT004251", None);       // true (não confere o dígito verificador)
Vin.IsValidWithOptions("9BWZZZ377VT004251", Some true);  // false
```

---

### PIS

O PIS (Programa de Integração Social) é o número de identificação do programa de integração social brasileiro.

#### Validar

```csharp
using BrazilianUtils;

Pis.IsValid("55984775363");  // true
Pis.IsValid("36365790380");  // true

Pis.IsValid("12345678901");  // false (dígito verificador inválido)
Pis.IsValid("1234567");      // false (tamanho incorreto)
```

#### Formatar

```csharp
Pis.Format("12345678909");  // "123.45678.90-9"
```

#### Remover Formatação

```csharp
Pis.Parse("123.45678.90-1");  // "12345678901"
```

#### Gerar

```csharp
Pis.Generate();  // "55984775363"
```

---

### RENAVAM

O RENAVAM (Registro Nacional de Veículos Automotores) é o número de registro de veículos no Brasil.

#### Validar

```csharp
using BrazilianUtils;

Renavam.IsValid("86769597308");  // true

Renavam.IsValid("12345678901");  // false (dígito verificador inválido)
Renavam.IsValid("11111111111");  // false (dígitos repetidos)
Renavam.IsValid("1234567");      // false (tamanho incorreto)
```

#### Gerar

```csharp
Renavam.Generate();  // "61747177505"
```

---

### CNO

O CNO (Cadastro Nacional de Obras) substituiu o CEI para obras de construção civil e mantém a mesma numeração e regra de dígito verificador.

#### Validar

```csharp
using BrazilianUtils;

Cno.IsValid("110840168062");  // true
```

#### Formatar

```csharp
Cno.Format("111130137368");  // "11.113.01373/68"
```

---

### CEI

O CEI (Cadastro Específico do INSS) identifica um contribuinte perante a Previdência Social.

#### Validar

```csharp
using BrazilianUtils;

Cei.IsValid("277297118187");  // true
```

#### Formatar

```csharp
Cei.Format("277297118187");  // "27.729.71181/87"
```

---

### Inscrição Estadual

A Inscrição Estadual (IE) identifica um contribuinte do ICMS. Cada estado tem a sua regra de prefixo e dígitos verificadores.

#### Validar

```csharp
using BrazilianUtils;

Ie.IsValid("110.042.490.114", "SP");  // true
Ie.IsValid("110.042.490.113", "SP");  // false (dígito verificador incorreto)
Ie.IsValid("110.042.490.114", "RJ");  // false (a regra é a do estado informado)
```

---

### Título de Eleitor

O Título de Eleitor é o documento de registro eleitoral brasileiro.

#### Validar

```csharp
using BrazilianUtils;

VoterId.IsValid("690847092828");  // true
VoterId.IsValid("163204010922");  // true

VoterId.IsValid("123456789012");  // false (dígitos verificadores inválidos)
VoterId.IsValid("12345");         // false (tamanho incorreto)
```

#### Formatar

```csharp
VoterId.Format("690847092828");  // "6908 4709 28 28"
```

#### Remover Formatação

```csharp
VoterId.Parse("690.8470.92.828");         // "690847092828"
VoterId.RemoveSymbols("6908 4709 28 28"); // "690847092828"
```

#### Gerar

```csharp
VoterId.Generate(Some "SP");  // "382468120116" (São Paulo)
VoterId.Generate(Some "RJ");  // "897770050361" (Rio de Janeiro)
VoterId.Generate(None);       // "054120452844" (Estrangeiros)
```

#### Consultar

```csharp
VoterId.GetInfo("1023 8501 06 71").Value.StateCode;  // Some "PR"
```

---

### Processo Jurídico

Valida números de processos jurídicos brasileiros seguindo o padrão de numeração única do CNJ (Conselho Nacional de Justiça).

Formato: `NNNNNNN-DD.AAAA.J.TR.OOOO`

- `NNNNNNN`: Número sequencial de 7 dígitos
- `DD`: Dígitos verificadores de 2 dígitos (Módulo 97 Base 10, ISO 7064:2003)
- `AAAA`: Ano com 4 dígitos
- `J`: Segmento de justiça de 1 dígito (1-9)
- `TR`: Tribunal de 2 dígitos
- `OOOO`: Unidade de origem de 4 dígitos

#### Validar

```csharp
using BrazilianUtils;

LegalProcess.IsValid("0002080-25.2012.5.15.0049");  // true
LegalProcess.IsValid("00020802520125150049");       // true

LegalProcess.IsValid("00020802620125150049");       // false (dígito verificador incorreto)
LegalProcess.IsValid("123");                         // false (tamanho incorreto)
```

#### Formatar

```csharp
LegalProcess.Format("00020802520125150049");  // "0002080-25.2012.5.15.0049"
```

#### Remover Formatação

```csharp
LegalProcess.Parse("0002080-25.2012.5.15.0049");  // "00020802520125150049"
```

#### Gerar

```csharp
LegalProcess.Generate(Some { Year = Some 2030; Court = Some 5 });  // Some "85516947520305059513"
LegalProcess.Generate(None);  // ID de processo jurídico válido aleatório
```

#### Consultar

A unidade de origem (`OOOO`) é devolvida sem conferir se existe.

```csharp
LegalProcess.GetInfo("0002080-25.2012.5.15.0049").Value.Segment;  // "labor"
LegalProcess.GetInfo("0002080-25.2012.5.15.0049").Value.Year;     // 2012
```

---

### Chave de Acesso da NF-e

Valida e interpreta a chave de acesso de 44 dígitos de um DF-e: NF-e (55), NFC-e (65), CT-e (57), MDF-e (58), CT-e OS (67), GTV-e (64), BP-e (63), NF3e (66) e NFCom (62).

#### Validar

```csharp
using BrazilianUtils;

NfeKey.IsValid("35240912345678000199570010000000011111111114");  // true
```

#### Formatar

```csharp
NfeKey.Format("35240912345678000199570010000000011111111114");
// "3524 0912 3456 7800 0199 5700 1000 0000 0111 1111 1114"
```

#### Consultar

```csharp
NfeKey.GetInfo("35240912345678000199570010000000011111111114").Value.StateCode;  // "SP"
```

---

### Chave de Acesso da NFS-e

Valida e lê a chave de acesso de 50 posições da NFS-e de padrão nacional.

#### Validar

```csharp
using BrazilianUtils;

NfseKey.IsValid("35503082258716523000119000000000001226011357924683");  // true
```

#### Consultar

```csharp
NfseKey.GetInfo("35503082258716523000119000000000001226011357924683").Value.TaxId;      // "58716523000119"
NfseKey.GetInfo("35503082258716523000119000000000001226011357924683").Value.StateCode;  // "SP"
```

#### Remover Formatação

```csharp
NfseKey.Parse("NFS35503082258716523000119000000000001226011357924683");  // "35503082258716523000119000000000001226011357924683"
```

---

### Certidão de Registro Civil

Valida a matrícula de 32 dígitos de uma certidão de registro civil (art. 473 do Código Nacional de Normas da Corregedoria Nacional de Justiça).

#### Validar

```csharp
using BrazilianUtils;

Certidao.IsValid("104539 01 55 2013 1 00012 021 0000123 21", None);  // true
Certidao.IsValid("104539 01 55 2013 1 00012 021 0000123 21", Some ["death"]);  // false (é de nascimento)
```

#### Formatar

```csharp
Certidao.Format("10453901552013100012021000012321");
// "104539 01 55 2013 1 00012 021 0000123 21"
```

---

### Passaporte

Valida um número de passaporte brasileiro: 2 letras seguidas de 6 dígitos. Não há dígito verificador, então um número bem formado não é necessariamente real.

#### Validar

```csharp
using BrazilianUtils;

Passport.IsValid("FZ123456");  // true
Passport.IsValid("12345678");  // false (a forma decimal nunca é válida)
```

#### Gerar

```csharp
Passport.Generate();  // "IH753095"
```

---

### SUFRAMA

Valida a inscrição na SUFRAMA (Superintendência da Zona Franca de Manaus), de 9 dígitos.

#### Validar

```csharp
using BrazilianUtils;

Suframa.IsValid("12.3456.789");  // true
```

#### Formatar

```csharp
Suframa.Format("123456789", None);  // "12.3456.789"
```

#### Remover Formatação

```csharp
Suframa.Parse("12.3456.789");  // "123456789"
```

#### Gerar

```csharp
Suframa.Generate();  // "123456789"
```

---

### Registro Profissional

Verifica apenas a estrutura de um registro/inscrição profissional (OAB, CRM, CRO, CRP ou CRC) — quantidade de dígitos e UF —, nunca um dígito verificador.

#### Validar

```csharp
using BrazilianUtils;

RegistroProfissional.IsValid({ Value = "123456/SP"; Council = "OAB"; State = None });     // true
RegistroProfissional.IsValid({ Value = "CRO-SP-TPD 1234"; Council = "CRO"; State = None });  // true
RegistroProfissional.IsValid({ Value = "SP-123456/O-3"; Council = "CRC"; State = None }); // true
```

---

### CNS

O CNS (Cartão Nacional de Saúde) identifica um usuário do SUS.

#### Validar

```csharp
using BrazilianUtils;

Cns.IsValid("123456789010000");  // true
```

#### Formatar

```csharp
Cns.Format("123456789010001");  // "123 4567 8901 0001"
```

---

### CID-10

Consulta a CID-10 (Classificação Internacional de Doenças) na tabela em português do DATASUS: categorias (`A00`) e subcategorias (`A00.0`).

#### Consultar

```csharp
using BrazilianUtils;

Cid10.IsValid("A00.0");  // true
Cid10.IsValid("A00.5");  // false
Cid10.Get("F32.2");      // Some { Code = "F322"; Description = "Episódio depressivo grave sem sintomas psicóticos" }
```

#### Formatar

```csharp
Cid10.Format("f322");  // "F32.2"
```

#### Remover Formatação

```csharp
Cid10.Parse("A00.0");  // "A000"
```

---

### Placa de Veículo

Valida e formata placas de veículos brasileiros no formato antigo (LLLNNNN) e no formato Mercosul (LLLNLNN).

#### Validar

```csharp
using BrazilianUtils;

// Formato antigo (LLLNNNN)
LicensePlate.IsValidWithOptions("ABC1234", Some "LLLNNNN");  // true
LicensePlate.IsValid("ABC1234");               // true

// Formato Mercosul (LLLNLNN)
LicensePlate.IsValidWithOptions("ABC1D23", Some "LLLNLNN");    // true
LicensePlate.IsValid("ABC1D23");               // true

LicensePlate.IsValid("ABCD123");               // false
```

#### Formatar

```csharp
LicensePlate.Format("ABC1234");  // "ABC-1234" (formato antigo)
LicensePlate.Format("abc1e34");  // "ABC1E34"  (Mercosul)
```

#### Converter para Mercosul

```csharp
LicensePlate.ConvertToMercosul("ABC4567");  // "ABC4F67"
```

#### Obter Formato

```csharp
LicensePlate.GetFormat("ABC1234");  // Some "LLLNNNN"
LicensePlate.GetFormat("ABC1D23");  // Some "LLLNLNN"
```

#### Gerar

```csharp
LicensePlate.Generate(None);                // "ABC1D23" (Mercosul por padrão)
LicensePlate.Generate(Some "LLLNLNN");      // "XYZ2E45" (Mercosul)
LicensePlate.Generate(Some "LLLNNNN");      // "ABC1234" (Formato antigo)
```

---

### GTIN (Código de Barras)

Valida um GTIN (EAN/UPC) de 8, 12, 13 ou 14 dígitos pelo dígito verificador e lê o prefixo GS1. O prefixo diz qual organização GS1 licenciou o número, não o país de origem do produto.

#### Validar

```csharp
using BrazilianUtils;

Gtin.IsValid("7891000315507", None);        // true
Gtin.IsValid("7891000315507", Some [ 8 ]);  // false (só GTIN-8)
```

#### Consultar

```csharp
Gtin.GetInfo("7891000315507").Value.Type;         // "GTIN-13"
Gtin.GetInfo("7891000315507").Value.Prefix;       // "789"
Gtin.GetInfo("7891000315507").Value.IsBrazilian;  // true
```

---

### ISBN

Valida um ISBN-13 e separa seus elementos (país, editora, publicação) pelas faixas da Agência Internacional do ISBN.

#### Validar

```csharp
using BrazilianUtils;

Isbn.IsValid("978-85-333-0227-3");  // true
Isbn.IsValid("978-85-333-0227-4");  // false
```

#### Consultar

```csharp
Isbn.GetInfo("9788533302273").Value.RegistrationGroup;  // "85"
Isbn.GetInfo("9788533302273").Value.Registrant;         // "333"
Isbn.GetInfo("9788533302273").Value.IsBrazilian;        // true
```

#### Formatar

```csharp
Isbn.Format("9788533302273");  // "978-85-333-0227-3"
```

#### Remover Formatação

```csharp
Isbn.Parse("978-85-333-0227-3");  // "9788533302273"
```

---

### CBO

Consulta a tabela oficial CBO 2002 (Classificação Brasileira de Ocupações) por código de 6 dígitos.

#### Consultar

```csharp
using BrazilianUtils;

Cbo.IsValid("010105");  // true
Cbo.Get("010105");      // Some { Code = "010105"; Description = "Oficial general da aeronáutica" }
```

#### Formatar

O segundo parâmetro (`pad`) preenche com zeros à esquerda.

```csharp
Cbo.Format("212405", None);    // "2124-05"
Cbo.Format(10205, Some true);  // "0102-05"
```

---

### CNAE

Consulta a tabela oficial CNAE-Subclasses 2.3 (Classificação Nacional de Atividades Econômicas) por código de 7 dígitos.

#### Consultar

```csharp
using BrazilianUtils;

Cnae.IsValid("0111301");  // true
Cnae.Get("0111301");      // Some { Code = "0111301"; Description = "CULTIVO DE ARROZ" }
```

#### Formatar

```csharp
Cnae.Format("0111301");  // "0111-3/01"
```

---

### NCM

Valida um código NCM (Nomenclatura Comum do Mercosul) de 8 dígitos na tabela vigente publicada pelo Siscomex.

#### Validar

```csharp
using BrazilianUtils;

Ncm.IsValid("01012100");  // true
```

#### Formatar

```csharp
Ncm.Format("01012100");  // "0101.21.00"
```

---

### CFOP

Consulta a tabela oficial de CFOP (Código Fiscal de Operações e Prestações), excluindo cabeçalhos de grupo/subgrupo.

#### Consultar

```csharp
using BrazilianUtils;

Cfop.IsValid("1101");  // true
Cfop.Get("1101");      // Some { Code = "1101"; Description = "Compra para industrialização ou produção rural" }
```

#### Formatar

O segundo parâmetro (`pad`) preenche com zeros à esquerda.

```csharp
Cfop.Format("5102", None);    // "5.102"
Cfop.Format(102, Some true);  // "0.102"
```

---

### CST

Valida um código CST (Código de Situação Tributária) de ICMS, IPI, PIS ou COFINS.

#### Validar

```csharp
using BrazilianUtils;

Cst.IsValid("060", Some "icms");  // true
Cst.IsValid("01", Some "pis");    // true
Cst.IsValid("5", None);           // false (um único dígito só serve para o ICMS, com origem "0")
```

---

### CSOSN

Valida um código CSOSN (Código de Situação da Operação no Simples Nacional) na tabela oficial (Ajuste SINIEF 07/2005).

#### Validar

```csharp
using BrazilianUtils;

Csosn.IsValid("101");  // true
Csosn.IsValid("999");  // false
```

---

### Classificação Tributária do IBS e da CBS

Consulta o CST (3 dígitos) e o cClassTrib (6 dígitos) do IBS e da CBS, os tributos da reforma tributária, na tabela publicada no Portal Nacional da NF-e.

#### Consultar

```csharp
using BrazilianUtils;

CstIbsCbs.IsValid("410");                 // true
CstIbsCbs.Get("410");                     // Some { Code = "410"; Description = "Imunidade e não incidência" }
ClassTrib.IsValid("200001", None);        // true
ClassTrib.IsValid("200001", Some "000");  // false (o cClassTrib não pertence ao CST informado)
ClassTrib.Get("000002").Value.Name;       // "Exploração de via"
```

---

### CEST

Consulta a tabela CEST (Código Especificador da Substituição Tributária) do Convênio ICMS 142/18.

#### Consultar

```csharp
using BrazilianUtils;

Cest.IsValid("01.001.00");  // true
Cest.Get("05.001.00");      // Some { Code = "0500100"; Description = "Cimento"; Segment = "Cimentos" }
```

#### Formatar

```csharp
Cest.Format("0100100", None);  // "01.001.00"
```

#### Remover Formatação

```csharp
Cest.Parse("01.001.00");  // "0100100"
```

---

### NBS

Consulta a tabela oficial NBS 2.0 (Nomenclatura Brasileira de Serviços, Intangíveis e outras Operações que Produzam Variações no Patrimônio).

#### Consultar

```csharp
using BrazilianUtils;

Nbs.IsValid("1.0101.11.00");  // true
Nbs.Get("1.0101.11.00");      // Some { Code = "101011100"; Description = "Serviços de construção de edificações residenciais de um e dois pavimentos" }
```

#### Formatar

```csharp
Nbs.Format("101011100", None);  // "1.0101.11.00"
```

#### Remover Formatação

```csharp
Nbs.Parse("1.0101.11.00");  // "101011100"
```

---

### Lista de Serviços (LC 116)

Consulta os subitens em vigor da lista de serviços anexa à Lei Complementar 116/2003 (ISS e NFS-e).

#### Consultar

```csharp
using BrazilianUtils;

ServiceItem.IsValid("1.01");  // true
ServiceItem.IsValid("3.01");  // false (subitem vetado)
ServiceItem.Get("01.01");     // Some { Code = "1.01"; Description = "Análise e desenvolvimento de sistemas." }
```

---

### Moeda

Utilitários para formatação e conversão de texto do Real brasileiro (BRL).

#### Formatar Moeda

```csharp
using BrazilianUtils;

Currency.Format(1234.56M);         // "1.234,56"
Currency.Format("R$ 1.234");       // "1.234,00"
Currency.Parse("R$ 1.234,56");     // 1234.56
Currency.FormatWithOptions(1234.56M, Some true, None);     // "R$ 1.234,56"
Currency.FormatWithOptions(-1234.56M, None, Some 3);       // "-1.234,560"
```

#### Converter para Texto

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

### Números por Extenso

Converte um número inteiro (a parte fracionária é truncada) para sua representação por extenso em português brasileiro.

#### Converter para Texto

```csharp
using BrazilianUtils;

Number.ConvertToWords(1235.0);  // "mil duzentos e trinta e cinco"
Number.ConvertToWords(1200.0);  // "mil e duzentos"
Number.ConvertToWordsWithOptions(2.0, Some "feminine");  // "duas"
```

---

### Data

Feriados nacionais brasileiros e cálculo de dias úteis (soma, subtração e diferença entre datas).

#### Verificar Feriados e Dias Úteis

```csharp
using BrazilianUtils;

Date.IsBusinessDay(DateTime(2026, 9, 29), None);  // true
Date.IsHoliday(Some { Date = DateTime(2026, 1, 1); State = None });  // true
Date.GetHolidaysWithOptions(2026, Some "SP");  // os feriados nacionais e os de São Paulo
```

#### Somar e Subtrair Dias Úteis

```csharp
Date.AddBusinessDays(DateTime(2026, 9, 29), 5, None);
// Some 2026-10-06

Date.DifferenceInBusinessDays(DateTime(2026, 10, 10), DateTime(2026, 9, 29), None);
// Some 9
```

#### Converter para Texto

```csharp
Date.ConvertToWords("01/01/2024");  // "primeiro de janeiro de dois mil e vinte e quatro"
Date.ConvertToWordsWithOptions("01/03/2024", Some "month", Some true);  // "sexta-feira, 1º de março de 2024"
```

---

### Utilitários

Funções utilitárias gerais para manipulação de strings.

#### Extrair Apenas Números

```csharp
using BrazilianUtils;

Helpers.OnlyNumbers("123abc456");          // "123456"
Helpers.OnlyNumbers("(11) 9999-0000");     // "1199990000"
Helpers.OnlyNumbers("CPF: 529.455.577-89"); // "52945557789"
```

---

### Texto

Utilitários gerais para capitalização e remoção de acentos de textos brasileiros (nomes, razão social, endereços).

#### Capitalizar

```csharp
using BrazilianUtils;

Text.Capitalize("jose da silva");  // "Jose da Silva"
Text.Capitalize("empresa ltda, recife/pe");  // "Empresa LTDA, Recife/PE"
Text.CapitalizeWithOptions("ana dos santos", Some [], None);  // "Ana Dos Santos"
```

#### Remover Acentos

```csharp
Text.RemoveAccents("São Paulo");  // "Sao Paulo"
Text.RemoveAccents("Açaí");       // "Acai"
```

---

## Contribuindo

Contribuições são bem-vindas! Sinta-se à vontade para enviar um Pull Request. Para mudanças significativas, por favor abra uma issue primeiro para discutir o que você gostaria de alterar.

### Tabelas oficiais

O projeto `BrazilianUtils.DataGenerator` gera os arquivos de `BrazilianUtils/Data` a partir da fonte oficial. Ele não faz parte do pacote. Não edite à mão um arquivo gerado.

```bash
dotnet run --project BrazilianUtils.DataGenerator          # todas as tabelas
dotnet run --project BrazilianUtils.DataGenerator -- bank  # só as citadas
```

| Nome | Arquivo | Fonte |
|---|---|---|
| `area-code` | `municipality-area-codes.json` | Anatel, [Códigos Nacionais](https://informacoes.anatel.gov.br/paineis/areas-tarifarias/codigos-nacionais) |
| `bank` | `banks.json` | Banco Central, [participantes do STR](https://www.bcb.gov.br/content/estabilidadefinanceira/str1/ParticipantesSTR.csv) |
| `cbo` | `cbo.json` | Ministério do Trabalho e Emprego, [Estrutura CBO](https://cbo.mte.gov.br/cbosite/pages/downloads.jsf) |
| `cest` | `cest.json` | CONFAZ, [Convênio ICMS 142/18](https://www.confaz.fazenda.gov.br/legislacao/convenios/2018/CV142_18) |
| `cid10` | `cid10.json` | DATASUS, [CID-10 V2008](http://www2.datasus.gov.br/cid10/V2008/descrcsv.htm) |
| `class-trib` | `class-trib.json`, `cst-ibs-cbs.json` | [Portal Nacional da NF-e](https://www.nfe.fazenda.gov.br/portal/listaConteudo.aspx?tipoConteudo=/NJarYc9nus=) |
| `isbn` | `isbn-ranges.json` | Agência Internacional do ISBN, [Range Message](https://www.isbn-international.org/range_file_generation) |
| `nbs` | `nbs.json` | MDIC, [NBS 2.0](https://www.gov.br/mdic/pt-br/images/REPOSITORIO/scs/decos/NBS/NBSa_2-0.csv) |
| `ncm` | `ncm.json` | [Portal Único Siscomex](https://portalunico.siscomex.gov.br/classif/api/publico/nomenclatura/download/json?perfil=PUBLICO) |
| `service-item` | `service-items.json` | [NFS-e](https://www.gov.br/nfse/pt-br/biblioteca/documentacao-tecnica/documentacao-atual), Anexo B |

- O gerador confere o formato e a quantidade de itens da fonte e falha sem gravar quando algo não bate. Se os dados não mudaram, o arquivo não muda.
- `cbo` e `ncm` só acrescentam códigos: um código que saiu da fonte continua aceito.
- O site da CBO exige um reCAPTCHA, então a fonte fica em `BrazilianUtils.DataGenerator/Sources`. Para atualizar, baixe o "Estrutura CBO (CSV)", revise, troque o arquivo e o SHA-256 em `BrazilianUtils.DataGenerator/Cbo.fs`.
- O DATASUS só atende por HTTP, então o arquivo da CID-10 precisa ter o SHA-256 revisado que está em `BrazilianUtils.DataGenerator/Cid10.fs`. Os códigos `U07` são mantidos ali, à mão, pela tabela `CID10.DBF` do SIM.
- As faixas de CEP de cada estado (Correios), as capitais e as regiões (IBGE) são mantidas à mão em `Cep.fs` e `State.fs`.
- Os códigos aposentados de natureza jurídica são mantidos à mão em `LegalNature.fs`, pelas [correspondências da CONCLA](https://concla.ibge.gov.br/classificacoes/correspondencias/natureza-juridica.html).

## Casos do contrato

Os testes rodam também os [casos do contrato](https://github.com/brazilian-utils/docs), compartilhados por todas as bibliotecas da brazilian-utils. Eles ficam em `api-contract` e não devem ser editados aqui.

```bash
dotnet test BrazilianUtils.Tests --filter "FullyQualifiedName~ApiContractTests"
```

- `ApiContractTests.fs` liga cada função do contrato à função desta biblioteca. Uma função nova precisa de uma linha ali.
- `api-contract/skip.json` lista os casos que não rodam, com o motivo. Com `API_CONTRACT_NO_SKIP=1`, rodam todos.
- As consultas de CEP pela rede só rodam com `API_CONTRACT_NETWORK=1`.

## Licença

Este projeto é open source e está disponível sob a [Licença MIT](LICENSE).
