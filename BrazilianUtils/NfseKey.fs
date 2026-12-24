module BrazilianUtils.NfseKey

open System
open System.Text.RegularExpressions
open BrazilianUtils

type NfseKeyInfo =
    { MunicipalityCode: string
      StateCode: string
      GeneratorEnvironment: int
      TaxIdType: string
      TaxId: string
      Number: int64
      Year: int
      Month: int
      Code: string
      CheckDigit: int }

let private tamanho = 50

let private padrao =
    let s = @"[\s.\-/]*"
    Regex(
        $@"\A(?:[Nn][Ff][Ss])?([0-9]{{7}}){s}([0-9]){s}([0-9]){s}([0-9A-Za-z]{{14}}){s}([0-9]{{13}}){s}([0-9]{{4}}){s}([0-9]{{9}}){s}([0-9])\z"
    )

/// Dígito verificador: módulo 11 com pesos 2 a 9 a partir da direita; resto 0
/// ou 1 vira 0. Uma letra (CNPJ alfanumérico) vale o seu código ASCII menos 48.
let private calcularDigito (corpo: string) : int =
    let resto = (corpo |> Seq.rev |> Seq.mapi (fun i c -> (int c - int '0') * (i % 8 + 2)) |> Seq.sum) % 11
    if resto < 2 then 0 else 11 - resto

/// Extrai os campos da chave de acesso da NFS-e de padrão nacional (50
/// posições): município e estado, ambiente gerador (1 município, 2 Sistema
/// Nacional), CPF ou CNPJ do emitente, número, ano e mês de emissão, código
/// numérico e dígito verificador. Devolve None quando a chave é inválida.
///
/// Aceita o prefixo `NFS` do identificador do XML e separadores entre os campos.
let GetInfo (value: string) : NfseKeyInfo option =
    let m = padrao.Match(if isNull value then "" else value.Trim())
    if not m.Success then
        None
    else
        let grupo (i: int) = m.Groups.[i].Value.ToUpperInvariant()
        let municipio, ambiente, tipo, inscricao = grupo 1, grupo 2, grupo 3, grupo 4
        let numero, anoMes, codigo, digito = grupo 5, grupo 6, grupo 7, grupo 8
        let ano, mes = 2000 + int (anoMes.Substring(0, 2)), int (anoMes.Substring(2))
        let corpo = municipio + ambiente + tipo + inscricao + numero + anoMes + codigo

        let emitente =
            match tipo with
            // Um CPF ocupa as 14 posições com "000" à esquerda.
            | "1" when inscricao.StartsWith("000", StringComparison.Ordinal) && Cpf.IsValid (inscricao.Substring(3)) ->
                Some ("cpf", inscricao.Substring(3))
            | "2" when Cnpj.IsValidWithOptions inscricao (Some 2) -> Some ("cnpj", inscricao)
            | _ -> None

        match emitente, State.GetByIbgeCode (municipio.Substring(0, 2)) with
        | Some (tipoInscricao, taxId), Some estado when
            (ambiente = "1" || ambiente = "2")
            && int64 numero > 0L
            && mes >= 1
            && mes <= 12
            && calcularDigito corpo = int digito ->
            Some
                { MunicipalityCode = municipio
                  StateCode = estado.Code
                  GeneratorEnvironment = int ambiente
                  TaxIdType = tipoInscricao
                  TaxId = taxId
                  Number = int64 numero
                  Year = ano
                  Month = mes
                  Code = codigo
                  CheckDigit = int digito }
        | _ -> None

/// Valida a chave de acesso da NFS-e de padrão nacional: município, ambiente
/// gerador, CPF ou CNPJ do emitente, número, mês e dígito verificador.
let IsValid (value: string) : bool = GetInfo value |> Option.isSome

/// Remove a formatação da chave e o prefixo `NFS`: mantém letras e dígitos, em
/// maiúsculas, limitado a 50 caracteres.
let Parse (value: obj) : string =
    let texto =
        match value with
        | :? string as s -> s
        | :? int as i when i >= 0 -> string i
        | :? int64 as i when i >= 0L -> string i
        | _ -> ""
    let chave = (texto |> String.filter Char.IsAsciiLetterOrDigit).ToUpperInvariant().TrimStart([| 'A' .. 'Z' |])
    if chave.Length > tamanho then chave.Substring(0, tamanho) else chave
