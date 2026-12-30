module BrazilianUtils.Certidao

open Helpers

type CertidaoInfo =
    { RegistryCns: string
      Acervo: string
      Service: string
      Year: int
      Type: string
      TypeCode: int
      Book: string
      Page: string
      Term: string
      CheckDigits: string }

let private tamanho = 32
let private tiposLivro =
    Map.ofList
        [ 1, "birth"
          2, "marriage"
          3, "religious-marriage"
          4, "death"
          5, "stillbirth"
          6, "banns"
          7, "other"
          8, "emancipation"
          9, "interdiction" ]

/// Calcula um dígito verificador módulo 11: peso `32 - n` para o primeiro dos
/// `n` dígitos, crescendo 1 a cada posição, sem ciclo. O resto 10 vira 1.
let private calcularDigitoVerificador (digitos: int list) : int =
    let resto = (digitos |> List.mapi (fun i digito -> digito * (tamanho - digitos.Length + i)) |> List.sum) % 11
    if resto = 10 then 1 else resto

/// Remove a formatação da matrícula e mantém apenas dígitos, limitado a 32
/// dígitos.
let Parse (value: obj) : string = digitosDoCodigo tamanho value

/// Formata uma matrícula de certidão no padrão `000000 00 00 0000 0 00000 000 0000000 00`, aplicando a máscara até onde os
/// dígitos alcançarem. Aceita texto ou número inteiro e não valida (use
/// `IsValid`). `pad` preenche com zeros à esquerda.
///
/// Examples:
///     FormatWithOptions "453901552013100012021000000123" (Some true) = "004539 01 55 2013 1 00012 021 0000001 23"
let FormatWithOptions (value: obj) (pad: bool option) : string = formatarCodigo "000000 00 00 0000 0 00000 000 0000000 00" pad value

/// Formata a matrícula de uma certidão de registro civil no padrão impresso
/// do art. 473 (grupos 6-2-2-4-1-5-3-7-2 separados por espaço), aplicando a
/// máscara até onde os dígitos alcançarem. Não valida (use `IsValid`).
let Format (value: obj) : string = FormatWithOptions value None

let private formato = formatoDeDigitos [ 6; 2; 2; 4; 1; 5; 3; 7; 2 ]

/// Valida a matrícula de 32 dígitos de uma certidão de registro civil (art.
/// 473 do Código Nacional de Normas da Corregedoria Nacional de Justiça).
///
/// - Aceita espaço, ponto, hífen e barra só entre os grupos da máscara.
/// - O serviço precisa ser `55` e o tipo do livro, um dos nove livros
///   (`0` é rejeitado).
/// - `accept` restringe os tipos de livro aceitos (por padrão, todos): "birth",
///   "marriage", "religious-marriage", "death", "stillbirth", "banns", "other",
///   "emancipation" e "interdiction".
///
/// Examples:
///     IsValid "104539 01 55 2013 1 00012 021 0000123 21" None = true
///     IsValid "104539 01 55 2013 1 00012 021 0000123 21" (Some [ "death" ]) = false
let IsValid (value: obj) (accept: string list option) : bool =
    let texto = (lerCodigo value).Trim()
    if not (formato.IsMatch texto) then
        false
    else
        let digitos = apenasDigitos texto
        let baseNumero = stringToIntList (digitos.Substring(0, 30))
        let dv1 = calcularDigitoVerificador baseNumero
        let dv2 = calcularDigitoVerificador (baseNumero @ [ dv1 ])
        let tipo = Map.tryFind (charToInt digitos.[14]) tiposLivro
        digitos.Substring(8, 2) = "55"
        && digitos.Substring 30 = $"{dv1}{dv2}"
        && tipo.IsSome
        && accept |> Option.forall (List.contains tipo.Value)

/// Interpreta uma matrícula de certidão de registro civil em seus campos;
/// devolve None sempre que `IsValid` devolveria falso.
let GetInfo (value: obj) : CertidaoInfo option =
    if not (IsValid value None) then
        None
    else
        let digitos = Parse value
        let tipo = charToInt digitos.[14]
        Some
            { RegistryCns = digitos.Substring(0, 6)
              Acervo = digitos.Substring(6, 2)
              Service = digitos.Substring(8, 2)
              Year = int (digitos.Substring(10, 4))
              Type = tiposLivro.[tipo]
              TypeCode = tipo
              Book = digitos.Substring(15, 5)
              Page = digitos.Substring(20, 3)
              Term = digitos.Substring(23, 7)
              CheckDigits = digitos.Substring 30 }
