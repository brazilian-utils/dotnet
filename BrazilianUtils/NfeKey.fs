module BrazilianUtils.NfeKey

open System
open System.Text
open System.Text.RegularExpressions
open Helpers

/// Informações extraídas de uma chave de acesso de DF-e.
type NfeKeyInfo =
    { StateCode: string
      Year: int
      Month: int
      TaxId: string
      Model: string
      Series: int
      Number: int
      EmissionType: int
      Code: string
      CheckDigit: int
      AuthorizationSite: int option }

let private tamanho = 44

/// Tipos de emissão que o leiaute de cada modelo prevê.
let private tiposDeEmissao =
    Map.ofList
        [ "55", "12345679"
          "57", "134578"
          "58", "123"
          "62", "12"
          "63", "12"
          "64", "1278"
          "65", "12345679"
          "66", "12"
          "67", "1578" ]

/// Modelos em que o 36º caractere é o site do autorizador e o código numérico
/// tem 7 dígitos.
let private modelosComSiteAutorizador = set [ "62"; "66" ]
let private prefixosXml = [ "NFCom"; "NF3e"; "MDFe"; "BPe"; "CTe"; "NFe" ]

/// Remove o prefixo do `Id` do XML (`NFe`, `CTe`, `MDFe`, `BPe`, `NF3e` ou
/// `NFCom`), se houver.
let private removerPrefixo (value: string) : string =
    match prefixosXml |> List.tryFind (fun p -> value.StartsWith(p, StringComparison.OrdinalIgnoreCase)) with
    | Some prefixo -> value.Substring prefixo.Length
    | None -> value

let private limparChave (value: obj) : string =
    let semPrefixo = (lerCodigo value).Trim() |> removerPrefixo |> apenasAlfanumericos
    let chave = StringBuilder()
    for c in semPrefixo do
        // O CNPJ do emitente (posições 7 a 18) pode ter letras.
        if Char.IsAsciiDigit c || (chave.Length >= 6 && chave.Length < 18) then
            chave.Append(c) |> ignore
    chave.ToString()

/// Remove a formatação e o prefixo do `Id` do XML da chave de acesso, limitada a
/// 44 caracteres. Mantém, em maiúsculas, as letras de um CNPJ alfanumérico.
let Parse (value: obj) : string = limparChave value |> cortar tamanho

/// Formata uma chave de acesso em 11 grupos de 4 caracteres, até onde eles
/// alcançarem. Mantém as letras de um CNPJ alfanumérico e não valida (use
/// `IsValid`). `pad` preenche com zeros à esquerda.
///
/// Examples:
///     FormatWithOptions "35200714200166000187550010000000046550010490" None
///         = "3520 0714 2001 6600 0187 5500 1000 0000 0465 5001 0490"
let FormatWithOptions (value: obj) (pad: bool option) : string =
    limparChave value
    |> aplicarMascara "0000 0000 0000 0000 0000 0000 0000 0000 0000 0000 0000" pad

/// Formata uma chave de acesso de DF-e em grupos de 4 dígitos separados por
/// espaço, como o DANFE e os demais documentos auxiliares imprimem. Não
/// valida (use `IsValid`).
let Format (value: obj) : string = FormatWithOptions value None

/// Calcula o dígito verificador (módulo 11) sobre os 43 primeiros dígitos.
let private calcularDigitoVerificador (base43: string) : int =
    let mutable soma = 0
    let mutable peso = 2
    for i in (base43.Length - 1) .. -1 .. 0 do
        soma <- soma + (int base43.[i] - int '0') * peso
        peso <- if peso = 9 then 2 else peso + 1
    let resto = soma % 11
    if resto < 2 then 0 else 11 - resto

/// Regra B03-10 do MOC, para NF-e e NFC-e: o código numérico (`cNF`) não pode
/// ser um dígito repetido, uma sequência crescente nem o número do documento.
let private codigoNumericoProibido (codigo: string) (numero: string) : bool =
    let passo i = (int codigo.[i + 1] - int codigo.[i] + 10) % 10
    let passos = [ for i in 0 .. codigo.Length - 2 -> passo i ]
    passos |> List.forall ((=) 0) || passos |> List.forall ((=) 1) || int codigo = int numero

/// Valida uma chave de acesso de DF-e (44 caracteres): NF-e (55), CT-e (57),
/// MDF-e (58), NFCom (62), BP-e (63), GTV-e (64), NFC-e (65), NF3e (66) ou CT-e
/// OS (67). O CF-e-SAT (59) fica de fora.
///
/// A chave pode vir sem separadores, em grupos de 4 ou com o prefixo do `Id` do
/// XML. São conferidos o estado, o mês, o modelo, o tipo de emissão de cada
/// modelo, o número do documento, o código numérico e o dígito verificador. O
/// CNPJ do emitente pode ter letras.
let IsValid (value: string) : bool =
    let texto = (lerCodigo value).Trim()
    let escrita = (removerPrefixo texto).TrimStart()
    let chave = (apenasAlfanumericos escrita).ToUpperInvariant()
    if not (Regex.IsMatch(escrita, @"\A[0-9A-Za-z]{4}(?:[\s.\-/]*[0-9A-Za-z]{4})*\z")
            && Regex.IsMatch(chave, @"\A[0-9]{6}[0-9A-Z]{12}[0-9]{26}\z")) then
        false
    else
        let mes = int (chave.Substring(4, 2))
        let modelo = chave.Substring(20, 2)
        let numero = chave.Substring(25, 9)
        let emissao = chave.Substring(34, 1)
        (State.GetByIbgeCode(chave.Substring(0, 2))).IsSome
        && mes >= 1
        && mes <= 12
        && tiposDeEmissao |> Map.tryFind modelo |> Option.exists (fun tipos -> tipos.Contains emissao)
        && numero <> "000000000"
        && not ((modelo = "55" || modelo = "65") && codigoNumericoProibido (chave.Substring(35, 8)) numero)
        && calcularDigitoVerificador (chave.Substring(0, 43)) = int (chave.Substring 43)

/// Interpreta uma chave de acesso de DF-e em seus campos; devolve None
/// sempre que `IsValid` devolveria falso.
let GetInfo (value: string) : NfeKeyInfo option =
    if not (IsValid value) then
        None
    else
        let chave = Parse value
        let modelo = chave.Substring(20, 2)
        let temSite = modelosComSiteAutorizador.Contains modelo
        State.GetByIbgeCode(chave.Substring(0, 2))
        |> Option.map (fun estado ->
            { StateCode = estado.Code
              Year = 2000 + int (chave.Substring(2, 2))
              Month = int (chave.Substring(4, 2))
              TaxId = chave.Substring(6, 14)
              Model = modelo
              Series = int (chave.Substring(22, 3))
              Number = int (chave.Substring(25, 9))
              EmissionType = int (chave.Substring(34, 1))
              Code = if temSite then chave.Substring(36, 7) else chave.Substring(35, 8)
              CheckDigit = int (chave.Substring 43)
              AuthorizationSite = if temSite then Some (int (chave.Substring(35, 1))) else None })
