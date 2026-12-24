module BrazilianUtils.Cep

open System
open System.Net.Http
open System.Text.Json
open System.Text
open System.Text.RegularExpressions

let private temTamanhoCep =
    let tamanhoCep = 8
    Helpers.hasLength tamanhoCep

let IsValid cep =
    let valorLimpo = Helpers.stringToIntList cep
    temTamanhoCep valorLimpo

/// Formata um CEP no padrão `00000-000`, aplicando a máscara até onde os
/// dígitos alcançarem. Aceita texto ou número inteiro e não valida (use
/// `IsValid`). `pad` preenche com zeros à esquerda.
///
/// Examples:
///     FormatWithOptions "1310100" (Some true) = "01310-100"
let FormatWithOptions (value: obj) (pad: bool option) : string =
    Helpers.formatarCodigo "00000-000" pad value

let Format cep =
    let valorLimpo = Helpers.OnlyNumbers cep
    let sb = StringBuilder(valorLimpo)
    if sb.Length >= 5 then sb.Insert(5, "-") |> ignore
    sb.ToString()

/// Remove os símbolos de formatação (mantém o restante).
///
/// Examples:
///     RemoveSymbols "91906-292" = "91906292"
let RemoveSymbols (cep: string) : string =
    cep.Replace("-", "")

/// Remove a formatação do CEP e mantém apenas dígitos, limitado a 8 dígitos.
///
/// Examples:
///     Parse "01001-000" = "01001000"
let Parse (value: string) : string =
    let apenasDigitos = Helpers.OnlyNumbers value
    if apenasDigitos.Length > 8 then apenasDigitos.Substring(0, 8) else apenasDigitos

/// Gera um CEP aleatório (8 dígitos, sem formatação).
/// Um CEP não possui dígito verificador, então toda sequência de 8 dígitos é
/// estruturalmente válida.
let Generate () : string =
    Helpers.generateRandomNumbers 8
    |> List.map string
    |> String.concat ""

/// Informações de endereço associadas a um CEP.
type AddressInfo =
    { Cep: string
      State: string
      City: string
      Neighborhood: string
      Street: string }

/// Parâmetros para busca de CEPs por endereço.
type GetInfoByAddressParams =
    { State: string
      City: string
      Street: string }

let private clienteHttp = new HttpClient()

let private obterTextoJson (elemento: JsonElement) (propriedade: string) : string =
    match elemento.TryGetProperty(propriedade) with
    | true, valor when valor.ValueKind = JsonValueKind.String -> valor.GetString()
    | _ -> ""

/// Busca as informações de endereço de um CEP na API do ViaCEP (chamada de rede).
///
/// Lança uma exceção quando o CEP é inválido, quando o CEP não é encontrado, ou
/// quando o serviço falha.
let GetAddressInfo (cep: string) : AddressInfo =
    let cepLimpo = Helpers.OnlyNumbers cep
    if cepLimpo.Length <> 8 then
        invalidArg "cep" "CEP inválido"
    else
        let url = sprintf "https://viacep.com.br/ws/%s/json/" cepLimpo
        let resposta = clienteHttp.GetStringAsync(url).GetAwaiter().GetResult()
        use documento = JsonDocument.Parse(resposta)
        let raiz = documento.RootElement
        let temErro =
            match raiz.TryGetProperty("erro") with
            | true, valor -> valor.ValueKind = JsonValueKind.True
            | _ -> false
        if temErro then
            failwithf "CEP %s não encontrado" cepLimpo
        else
            { Cep = obterTextoJson raiz "cep"
              State = obterTextoJson raiz "uf"
              City = obterTextoJson raiz "localidade"
              Neighborhood = obterTextoJson raiz "bairro"
              Street = obterTextoJson raiz "logradouro" }

/// Busca todos os CEPs de uma rua brasileira na API do ViaCEP (chamada de rede).
///
/// Lança uma exceção quando o estado, a cidade ou a rua estão ausentes ou são
/// inválidos, ou quando o serviço falha.
let GetInfoByAddress (parametros: GetInfoByAddressParams) : AddressInfo list =
    if String.IsNullOrWhiteSpace parametros.State
       || String.IsNullOrWhiteSpace parametros.City
       || String.IsNullOrWhiteSpace parametros.Street then
        invalidArg "parametros" "Estado, cidade e rua são obrigatórios"
    else
        let uf = parametros.State.Trim()
        let cidade = Uri.EscapeDataString(parametros.City.Trim())
        let logradouro = Uri.EscapeDataString(parametros.Street.Trim())
        let url = sprintf "https://viacep.com.br/ws/%s/%s/%s/json/" uf cidade logradouro
        let resposta = clienteHttp.GetStringAsync(url).GetAwaiter().GetResult()
        use documento = JsonDocument.Parse(resposta)
        documento.RootElement.EnumerateArray()
        |> Seq.map (fun elemento ->
            { Cep = obterTextoJson elemento "cep"
              State = obterTextoJson elemento "uf"
              City = obterTextoJson elemento "localidade"
              Neighborhood = obterTextoJson elemento "bairro"
              Street = obterTextoJson elemento "logradouro" })
        |> Seq.toList

/// Faixas de CEP que os Correios atribuem a cada estado (primeiro e último CEP).
let private faixasPorEstado =
    [ "SP", 1_000_000, 19_999_999
      "RJ", 20_000_000, 28_999_999
      "ES", 29_000_000, 29_999_999
      "MG", 30_000_000, 39_999_999
      "BA", 40_000_000, 48_999_999
      "SE", 49_000_000, 49_999_999
      "PE", 50_000_000, 56_999_999
      "AL", 57_000_000, 57_999_999
      "PB", 58_000_000, 58_999_999
      "RN", 59_000_000, 59_999_999
      "CE", 60_000_000, 63_999_999
      "PI", 64_000_000, 64_999_999
      "MA", 65_000_000, 65_999_999
      "PA", 66_000_000, 68_899_999
      "AP", 68_900_000, 68_999_999
      "AM", 69_000_000, 69_299_999
      "RR", 69_300_000, 69_399_999
      "AM", 69_400_000, 69_899_999
      "AC", 69_900_000, 69_999_999
      "DF", 70_000_000, 72_799_999
      "GO", 72_800_000, 72_999_999
      "DF", 73_000_000, 73_699_999
      "GO", 73_700_000, 76_799_999
      "RO", 76_800_000, 76_999_999
      "TO", 77_000_000, 77_999_999
      "MT", 78_000_000, 78_899_999
      "MS", 79_000_000, 79_999_999
      "PR", 80_000_000, 87_999_999
      "SC", 88_000_000, 89_999_999
      "RS", 90_000_000, 99_999_999 ]

/// Retorna o estado a que um CEP pertence, pela faixa de CEP dos Correios (sem
/// chamada de rede), ou None quando o valor não é um CEP ou está fora de todas
/// as faixas. Aceita os 8 dígitos com ou sem separadores, ou um número: um CEP
/// que começa com 0 precisa ser uma string.
///
/// Examples:
///     (GetState "01310-100").Value.Code = "SP"
///     GetState "78900-000" = None
let GetState (value: obj) : State.StateInfo option =
    let texto =
        match value with
        | :? string as s -> Regex.Replace(s, @"[\s.\-/]", "")
        | :? int as i -> string i
        | :? int64 as i -> string i
        | _ -> ""
    if not (Regex.IsMatch(texto, @"\A[0-9]{8}\z")) then
        None
    else
        let cep = int texto
        faixasPorEstado
        |> List.tryFind (fun (_, inicio, fim) -> cep >= inicio && cep <= fim)
        |> Option.bind (fun (uf, _, _) -> State.List () |> List.tryFind (fun e -> e.Code = uf))
