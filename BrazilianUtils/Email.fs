module BrazilianUtils.Email

open System.Text.RegularExpressions

/// Parte local com letras, dígitos, `_`, `'`, `+`, `-` e `.`, sem ponto no começo
/// ou no fim nem dois seguidos; domínio com pelo menos um ponto, rótulos de até 63
/// caracteres e um final só de letras ou internacionalizado (`xn--`).
let private padrao =
    @"\A(?!\.)(?!.*\.\.)[A-Za-z0-9_'+.-]*[A-Za-z0-9_+-]@(?:[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?\.)+(?:[A-Za-z]{2,63}|[Xx][Nn]--[A-Za-z0-9-]{0,58}[A-Za-z0-9])\z"

/// Valida se um endereço de e-mail é válido (subconjunto prático do padrão
/// WHATWG HTML "valid e-mail address"), com no máximo 254 caracteres e 64 antes
/// do `@`.
///
/// Examples:
///     IsValid "usuario@exemplo.com" = true
///     IsValid "" = false
let IsValid (value: string) : bool =
    not (isNull value) && value.Length <= 254 && value.IndexOf '@' <= 64 && Regex.IsMatch(value, padrao)
