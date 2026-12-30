module BrazilianUtils.Cep

open System
open System.Net.Http
open System.Text.Json
open System.Text.RegularExpressions
open System.Threading
open System.Threading.Tasks
open Helpers

/// Verifica se um CEP tem 8 dígitos, com ou sem separadores (espaço, `.`, `-` e
/// `/`). Não consulta se ele existe. Um CEP que começa com 0 precisa ser uma
/// string.
///
/// Examples:
///     IsValid "92990-000" = true
///     IsValid "CEP 92990-000" = false
let IsValid (cep: obj) : bool =
    Regex.IsMatch(removerSeparadores (lerCodigo cep), @"\A[0-9]{8}\z")

/// Formata um CEP no padrão `00000-000`, aplicando a máscara até onde os
/// dígitos alcançarem. Aceita texto ou número inteiro e não valida (use
/// `IsValid`). `pad` preenche com zeros à esquerda.
///
/// Examples:
///     FormatWithOptions "1310100" (Some true) = "01310-100"
let FormatWithOptions (value: obj) (pad: bool option) : string =
    formatarCodigo "00000-000" pad value

let Format (value: obj) : string = FormatWithOptions value None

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
let Parse (value: obj) : string = digitosDoCodigo 8 value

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

/// Gera um CEP aleatório (8 dígitos, sem formatação) dentro das faixas que os
/// Correios atribuem aos estados.
let Generate () : string =
    let total = faixasPorEstado |> List.sumBy (fun (_, inicio, fim) -> fim - inicio + 1)
    let rec escolher faixas sorteio =
        match faixas with
        | (_, inicio, fim) :: _ when sorteio <= fim - inicio -> inicio + sorteio
        | (_, inicio, fim) :: resto -> escolher resto (sorteio - (fim - inicio + 1))
        | [] -> invalidOp "sorteio fora das faixas"
    (escolher faixasPorEstado (Random.Shared.Next total)).ToString("D8")

/// Retorna o estado a que um CEP pertence, pela faixa de CEP dos Correios (sem
/// chamada de rede), ou None quando o valor não é um CEP ou está fora de todas
/// as faixas. Aceita os 8 dígitos com ou sem separadores, ou um número: um CEP
/// que começa com 0 precisa ser uma string.
///
/// Examples:
///     (GetState "01310-100").Value.Code = "SP"
///     GetState "78900-000" = None
let GetState (value: obj) : State.StateInfo option =
    if not (IsValid value) then
        None
    else
        let cep = int (Parse value)
        faixasPorEstado
        |> List.tryFind (fun (_, inicio, fim) -> cep >= inicio && cep <= fim)
        |> Option.bind (fun (uf, _, _) -> State.List () |> List.tryFind (fun e -> e.Code = uf))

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

/// Um endereço da API do ViaCEP, com os nomes de campo dela. Os campos que a API
/// pode omitir são `option`.
type CepAddressInfo =
    { Cep: string
      Logradouro: string
      Complemento: string
      Unidade: string option
      Bairro: string
      Localidade: string
      Uf: string
      Estado: string option
      Regiao: string option
      Ibge: string option
      Gia: string option
      Ddd: string option
      Siafi: string option }

/// Erro de `GetAddressInfo`. Os tipos abaixo dizem a causa.
type GetAddressInfoException(mensagem: string) =
    inherit Exception(mensagem)

/// O CEP ou uma das opções é inválida. Nenhuma requisição foi feita.
type GetAddressInfoValidationException(mensagem: string) =
    inherit GetAddressInfoException(mensagem)

/// Nenhum dos serviços conhece o CEP.
type GetAddressInfoNotFoundException(mensagem: string) =
    inherit GetAddressInfoException(mensagem)

/// Os serviços falharam ou o tempo limite acabou.
type GetAddressInfoServiceException(mensagem: string) =
    inherit GetAddressInfoException(mensagem)

/// Erro de `GetInfoByAddress`: resposta de erro do ViaCEP ou uma das causas
/// abaixo.
type GetInfoByAddressException(mensagem: string) =
    inherit Exception(mensagem)

/// O estado, a cidade ou a rua é inválida. Nenhuma requisição foi feita.
type GetInfoByAddressValidationException(mensagem: string) =
    inherit GetInfoByAddressException(mensagem)

/// Nenhum CEP foi encontrado no endereço.
type GetInfoByAddressNotFoundException(mensagem: string) =
    inherit GetInfoByAddressException(mensagem)

let private clienteHttp = new HttpClient(Timeout = TimeSpan.FromMinutes 5.0)

let private tentativas = 3
let private esperaEntreTentativas = 250

/// Requisição GET, repetida quando a conexão falha.
let private requisitar (cliente: HttpClient) (url: string) (cancelamento: CancellationToken) : Task<HttpResponseMessage> =
    let rec tentar numero =
        task {
            let! resposta =
                task {
                    try
                        let! resposta = cliente.GetAsync(url, cancelamento)
                        return Some resposta
                    with :? HttpRequestException when numero < tentativas ->
                        return None
                }
            match resposta with
            | Some resposta -> return resposta
            | None ->
                do! Task.Delay(esperaEntreTentativas * numero, cancelamento)
                return! tentar (numero + 1)
        }
    tentar 1

let private lerJson (resposta: HttpResponseMessage) (cancelamento: CancellationToken) : Task<JsonElement> =
    task {
        let! corpo = resposta.Content.ReadAsStringAsync cancelamento
        use documento = JsonDocument.Parse corpo
        return documento.RootElement.Clone()
    }

let private lerCampo (elemento: JsonElement) (nome: string) : JsonElement option =
    if elemento.ValueKind <> JsonValueKind.Object then
        None
    else
        match elemento.TryGetProperty nome with
        | true, valor when valor.ValueKind <> JsonValueKind.Null -> Some valor
        | _ -> None

let private lerTexto (elemento: JsonElement) (nome: string) : string option =
    lerCampo elemento nome
    |> Option.filter (fun valor -> valor.ValueKind = JsonValueKind.String)
    |> Option.map (fun valor -> valor.GetString())

/// Um serviço que não conhece o CEP. `ambiguo` marca a resposta que também pode
/// ser uma falha do serviço: a BrasilAPI devolve 404 nos dois casos.
exception private CepDesconhecido of ambiguo: bool

type private Servico =
    { Url: string -> string
      /// Se a resposta diz que o CEP não existe.
      Desconhece: JsonElement -> bool
      /// Nomes dos campos de CEP, estado, cidade, bairro e rua.
      Campos: string * string * string * string * string }

let private temErro (nome: string) (json: JsonElement) : bool =
    lerCampo json nome |> Option.exists (fun valor -> valor.ValueKind <> JsonValueKind.False)

let private servicos =
    Map.ofList
        [ "viacep",
          { Url = fun cep -> $"https://viacep.com.br/ws/{cep}/json/"
            Desconhece = temErro "erro"
            Campos = "cep", "uf", "localidade", "bairro", "logradouro" }
          "widenet",
          { Url = fun cep -> $"https://apps.widenet.com.br/busca-cep/api/cep/{cep}.json"
            Desconhece =
              fun json ->
                  (lerCampo json "status" |> Option.map string) <> Some "200"
                  || (lerCampo json "ok" |> Option.map (fun valor -> valor.ValueKind)) <> Some JsonValueKind.True
            Campos = "code", "state", "city", "district", "address" }
          "brasilapi",
          { Url = fun cep -> $"https://brasilapi.com.br/api/cep/v1/{cep}"
            Desconhece = temErro "errors"
            Campos = "cep", "state", "city", "neighborhood", "street" } ]

let private consultarServico (cliente: HttpClient) (nome: string) (cep: string) (cancelamento: CancellationToken) =
    task {
        let servico = servicos.[nome]
        use! resposta = requisitar cliente (servico.Url cep) cancelamento
        if nome = "brasilapi" && resposta.StatusCode = Net.HttpStatusCode.NotFound then
            raise (CepDesconhecido true)
        resposta.EnsureSuccessStatusCode() |> ignore
        let! json = lerJson resposta cancelamento
        let campoCep, campoEstado, campoCidade, campoBairro, campoRua = servico.Campos
        let ler campo = lerTexto json campo |> Option.defaultValue ""
        let endereco =
            { Cep = apenasDigitos (ler campoCep)
              State = ler campoEstado
              City = ler campoCidade
              Neighborhood = ler campoBairro
              Street = ler campoRua }

        // Alguns serviços inventam um endereço para um CEP sem cidade.
        let estadoDiverge =
            endereco.State <> ""
            && GetState cep |> Option.exists (fun estado -> estado.Code <> endereco.State.ToUpperInvariant())
        if servico.Desconhece json || endereco.Cep.PadLeft(8, '0') <> cep || estadoDiverge then
            raise (CepDesconhecido false)
        return endereco
    }

/// Consulta os serviços ao mesmo tempo e devolve a primeira resposta boa.
let internal consultarEndereco
    (cliente: HttpClient)
    (cep: obj)
    (providers: string list option)
    (timeoutMs: int option)
    (cancellationToken: CancellationToken option)
    : Task<AddressInfo> =
    task {
        let digitos =
            match cep with
            | :? string as texto -> apenasDigitos texto
            | _ ->
                // Um número perde o zero inicial; 01000-000 é o menor CEP dos Correios.
                match Int64.TryParse(lerCodigo cep) with
                | true, numero when numero >= 1_000_000L -> numero.ToString "D8"
                | _ -> ""
        if digitos.Length <> 8 then
            raise (GetAddressInfoValidationException "CEP inválido")

        let escolhidos =
            providers |> Option.defaultValue [ "viacep"; "brasilapi" ] |> List.filter servicos.ContainsKey
        if escolhidos.IsEmpty then
            raise (GetAddressInfoValidationException "Nenhum provedor válido especificado")
        if timeoutMs |> Option.exists (fun limite -> limite <= 0) then
            raise (GetAddressInfoValidationException "Tempo limite inválido")

        let externo = defaultArg cancellationToken CancellationToken.None
        externo.ThrowIfCancellationRequested()
        use origem = CancellationTokenSource.CreateLinkedTokenSource externo
        timeoutMs |> Option.iter origem.CancelAfter

        let pendentes =
            escolhidos |> List.map (fun nome -> consultarServico cliente nome digitos origem.Token) |> ResizeArray
        let mutable endereco = None
        let mutable naoEncontrado = false
        let mutable servicoFalhou = false
        while endereco.IsNone && pendentes.Count > 0 do
            let! concluida = Task.WhenAny pendentes
            pendentes.Remove concluida |> ignore
            try
                let! resposta = concluida
                endereco <- Some resposta
            with
            | CepDesconhecido ambiguo -> if not ambiguo then naoEncontrado <- true
            | _ -> servicoFalhou <- true
        origem.Cancel()

        match endereco with
        | Some resposta -> return resposta
        | None ->
            externo.ThrowIfCancellationRequested()
            if naoEncontrado || not servicoFalhou then
                return raise (GetAddressInfoNotFoundException "CEP não encontrado em nenhum serviço")
            else
                return
                    raise (GetAddressInfoServiceException "Todos os serviços estão fora de serviço ou indisponíveis")
    }

/// Busca as informações de endereço de um CEP em mais de um serviço ao mesmo
/// tempo e devolve a primeira resposta (chamada de rede).
///
///   - `providers`: "viacep", "brasilapi" e "widenet" (os dois primeiros por
///     padrão)
///   - `timeoutMs`: tempo limite da consulta inteira, em milissegundos
///   - `cancellationToken`: cancela a consulta, com `OperationCanceledException`
///
/// Lança `GetAddressInfoValidationException` quando o CEP ou uma opção é
/// inválida, `GetAddressInfoNotFoundException` quando nenhum serviço conhece o
/// CEP e `GetAddressInfoServiceException` quando os serviços falham ou o tempo
/// acaba.
let GetAddressInfoWithOptions
    (cep: obj)
    (providers: string list option)
    (timeoutMs: int option)
    (cancellationToken: CancellationToken option)
    : AddressInfo =
    Task.Run<AddressInfo>(fun () -> consultarEndereco clienteHttp cep providers timeoutMs cancellationToken)
        .GetAwaiter().GetResult()

/// Busca as informações de endereço de um CEP no ViaCEP e na BrasilAPI ao mesmo
/// tempo (chamada de rede). Lança as mesmas exceções de
/// `GetAddressInfoWithOptions`.
let GetAddressInfo (cep: obj) : AddressInfo = GetAddressInfoWithOptions cep None None None

let internal consultarCepsDoEndereco (cliente: HttpClient) (parametros: GetInfoByAddressParams) : Task<CepAddressInfo list> =
    task {
        let uf = if isNull parametros.State then "" else parametros.State.Trim().ToUpperInvariant()
        if not (siglasDosEstados.Contains uf) then
            raise (GetInfoByAddressValidationException $"Estado inválido: {parametros.State}")
        let limpar texto = if isNull texto then "" else (Text.RemoveAccents texto).Trim()
        let cidade = limpar parametros.City
        let rua = limpar parametros.Street
        if cidade.Length < 3 || rua.Length < 3 then
            raise (GetInfoByAddressValidationException "Cidade e rua são obrigatórias, com pelo menos 3 caracteres cada")

        let url = $"https://viacep.com.br/ws/{uf}/{Uri.EscapeDataString cidade}/{Uri.EscapeDataString rua}/json/"
        use! resposta = requisitar cliente url CancellationToken.None
        if not resposta.IsSuccessStatusCode then
            raise (GetInfoByAddressException $"O ViaCEP respondeu com o status {int resposta.StatusCode}")
        let! json = lerJson resposta CancellationToken.None
        if json.ValueKind <> JsonValueKind.Array || json.GetArrayLength() = 0 then
            raise (GetInfoByAddressNotFoundException $"{uf} - {parametros.City} - {parametros.Street}")

        return
            [ for item in json.EnumerateArray() ->
                  let ler campo = lerTexto item campo |> Option.defaultValue ""
                  { Cep = ler "cep"
                    Logradouro = ler "logradouro"
                    Complemento = ler "complemento"
                    Unidade = lerTexto item "unidade"
                    Bairro = ler "bairro"
                    Localidade = ler "localidade"
                    Uf = ler "uf"
                    Estado = lerTexto item "estado"
                    Regiao = lerTexto item "regiao"
                    Ibge = lerTexto item "ibge"
                    Gia = lerTexto item "gia"
                    Ddd = lerTexto item "ddd"
                    Siafi = lerTexto item "siafi" } ]
    }

/// Busca todos os CEPs de uma rua brasileira na API do ViaCEP (chamada de rede).
/// Maiúsculas, acentos e espaços nas pontas são ignorados. O ViaCEP devolve no
/// máximo 50 endereços.
///
/// Lança `GetInfoByAddressValidationException` quando o estado não existe ou a
/// cidade ou a rua tem menos de 3 caracteres, `GetInfoByAddressNotFoundException`
/// quando não há CEP no endereço, `GetInfoByAddressException` quando o ViaCEP
/// responde com erro e `HttpRequestException` quando a conexão falha.
let GetInfoByAddress (parametros: GetInfoByAddressParams) : CepAddressInfo list =
    Task.Run<CepAddressInfo list>(fun () -> consultarCepsDoEndereco clienteHttp parametros).GetAwaiter().GetResult()
