module BrazilianUtils.PixKey

open System.Text.RegularExpressions
open Helpers

type PixKeyInfo =
    { Type: string
      Value: string }

let private padraoUuid = @"\A[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}\z"

/// Formato de e-mail aceito pelo DICT (API 2.12.1), que difere um pouco do aceito
/// por `Email`.
let private padraoEmail =
    let rotulo = "[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?"
    @"\A[a-z0-9.!#$'*+/=?^_`{|}~-]+@" + rotulo + @"(?:\." + rotulo + @")*\z"

/// Identifica uma chave Pix e a normaliza para a forma canônica esperada
/// pelo DICT dentro de um BR Code; devolve None quando o valor não é uma
/// chave Pix válida.
///
/// - Um valor de 11 dígitos válido como CPF e como celular é um CPF, a não
///   ser que esteja escrito como telefone (prefixo `+55` ou DDD entre
///   parênteses).
/// - Um CNPJ pode ter letras.
/// - Telefones fixos não são chaves Pix.
/// - Um e-mail segue o formato do DICT, com no máximo 77 caracteres.
let GetInfo (value: string) : PixKeyInfo option =
    let chave = (lerCodigo value).Trim()
    if Regex.IsMatch(chave, padraoUuid) then
        Some { Type = "evp"; Value = chave.ToLowerInvariant() }
    elif chave.Contains '@' then
        let email = chave.ToLowerInvariant()
        if email.Length <= 77 && Regex.IsMatch(email, padraoEmail) then
            Some { Type = "email"; Value = email }
        else
            None
    elif Cnpj.IsValidWithOptions chave (Some 2) then
        Some { Type = "cnpj"; Value = apenasAlfanumericos chave }
    elif Cpf.IsValid chave then
        Some { Type = "cpf"; Value = apenasDigitos chave }
    elif Regex.IsMatch(chave, @"\A[0-9 ()+.-]+\z") && Phone.IsValidMobile chave then
        Some { Type = "phone"; Value = "+55" + Phone.Parse chave }
    else
        None

/// Valida uma chave Pix (CPF, CNPJ, e-mail, celular brasileiro ou chave
/// aleatória EVP), conforme os formatos do DICT.
///
/// `allowedTypes` restringe os tipos aceitos (`cpf`, `cnpj`, `email`,
/// `phone`, `evp`); uma lista vazia rejeita tudo.
let IsValid (value: string) (allowedTypes: string list option) : bool =
    match GetInfo value with
    | None -> false
    | Some info ->
        match allowedTypes with
        | None -> true
        | Some permitidos -> List.contains info.Type permitidos
