module BrazilianUtils.Tests.CepLookupTests

open System
open System.Collections.Concurrent
open System.Net
open System.Net.Http
open System.Threading
open System.Threading.Tasks
open Xunit
open BrazilianUtils
open BrazilianUtils.Cep

/// Responde no lugar da rede e guarda as URLs pedidas.
type private Rede(responder: string -> CancellationToken -> Task<HttpResponseMessage>) =
    inherit HttpMessageHandler()
    member val Urls = ConcurrentQueue<string>()
    override this.SendAsync(pedido, cancelamento) =
        this.Urls.Enqueue pedido.RequestUri.AbsoluteUri
        responder pedido.RequestUri.Host cancelamento

let private json (status: HttpStatusCode) (corpo: string) =
    Task.FromResult(new HttpResponseMessage(status, Content = new StringContent(corpo)))

let private semConexao () = Task.FromException<HttpResponseMessage>(HttpRequestException "sem conexão")

let private consultar responder cep provedores limite cancelamento =
    let rede = new Rede(responder)
    use cliente = new HttpClient(rede)
    let resultado =
        try
            Ok((consultarEndereco cliente cep provedores limite cancelamento).GetAwaiter().GetResult())
        with erro -> Error erro
    resultado, Seq.toList rede.Urls

let private falhaCom<'T, 'R when 'T :> exn> (resultado: Result<'R, exn>) =
    match resultado with
    | Error erro -> Assert.IsType<'T> erro |> ignore
    | Ok valor -> failwithf "esperava %s, veio %A" typeof<'T>.Name valor

let private se = """{"cep":"01001-000","uf":"SP","localidade":"São Paulo","bairro":"Sé","logradouro":"Praça da Sé"}"""
let private seBrasilApi = """{"cep":"01001000","state":"SP","city":"São Paulo","neighborhood":"Sé","street":"Praça da Sé"}"""

let private pracaDaSe : AddressInfo =
    { Cep = "01001000"; State = "SP"; City = "São Paulo"; Neighborhood = "Sé"; Street = "Praça da Sé" }

[<Theory>]
[<InlineData("viacep")>]
[<InlineData("brasilapi")>]
let shouldReadTheAddressOfEachProvider (provedor: string) =
    let responder host _ = json HttpStatusCode.OK (if host = "viacep.com.br" then se else seBrasilApi)
    let resultado, urls = consultar responder "CEP 01001-000" (Some [ provedor ]) None None
    Assert.Equal(pracaDaSe, Result.defaultWith raise resultado)
    Assert.Contains("01001000", Assert.Single urls)

[<Fact>]
let shouldPadNumbersFromTheLowestCep () =
    let resultado, _ = consultar (fun _ _ -> json HttpStatusCode.OK se) 1001000 (Some [ "viacep" ]) None None
    Assert.Equal(pracaDaSe, Result.defaultWith raise resultado)

[<Fact>]
let shouldRejectInvalidInputWithoutARequest () =
    let entradas : (obj * string list option * int option) list =
        [ "0100100", None, None
          123, None, None
          -1001000, None, None
          null, None, None
          "01001000", Some [], None
          "01001000", Some [ "correios" ], None
          "01001000", None, Some 0 ]
    for cep, provedores, limite in entradas do
        let resultado, urls = consultar (fun _ _ -> json HttpStatusCode.OK se) cep provedores limite None
        falhaCom<GetAddressInfoValidationException, _> resultado
        Assert.Empty urls

[<Fact>]
let shouldUseTheProviderThatAnswers () =
    let responder host _ = if host = "viacep.com.br" then semConexao () else json HttpStatusCode.OK seBrasilApi
    let resultado, _ = consultar responder "01001000" None None None
    Assert.Equal(pracaDaSe, Result.defaultWith raise resultado)

[<Fact>]
let shouldTellNotFoundFromAnOutage () =
    let com viacep brasilapi =
        let responder host _ = if host = "viacep.com.br" then viacep () else brasilapi ()
        consultar responder "01001000" None None None |> fst
    let desconhecido () = json HttpStatusCode.OK """{"erro":"true"}"""
    let naoAchado () = json HttpStatusCode.NotFound "{}"
    let foraDoAr () = json HttpStatusCode.BadGateway ""
    falhaCom<GetAddressInfoNotFoundException, _> (com desconhecido foraDoAr)
    falhaCom<GetAddressInfoNotFoundException, _> (com desconhecido naoAchado)
    // O 404 da BrasilAPI também pode ser uma falha dela.
    falhaCom<GetAddressInfoServiceException, _> (com foraDoAr naoAchado)
    falhaCom<GetAddressInfoServiceException, _> (com foraDoAr foraDoAr)

[<Theory>]
[<InlineData("""{"cep":"01001-001","uf":"SP"}""")>]
[<InlineData("""{"cep":"01001-000","uf":"PR"}""")>]
[<InlineData("""[]""")>]
let shouldNotAcceptTheAddressOfAnotherCep (corpo: string) =
    let resultado, _ = consultar (fun _ _ -> json HttpStatusCode.OK corpo) "01001000" (Some [ "viacep" ]) None None
    falhaCom<GetAddressInfoNotFoundException, _> resultado

[<Fact>]
let shouldRetryOnlyConnectionFailures () =
    let urls responder = consultar responder "01001000" (Some [ "viacep" ]) None None |> snd |> List.length
    Assert.Equal(3, urls (fun _ _ -> semConexao ()))
    Assert.Equal(1, urls (fun _ _ -> json HttpStatusCode.InternalServerError ""))

[<Fact>]
let shouldStopAtTheTimeLimitOrWhenCancelled () =
    let semResposta _ (cancelamento: CancellationToken) =
        task {
            do! Task.Delay(Timeout.Infinite, cancelamento)
            return new HttpResponseMessage()
        }
    consultar semResposta "01001000" None (Some 50) None |> fst |> falhaCom<GetAddressInfoServiceException, _>
    use origem = new CancellationTokenSource(50)
    match consultar semResposta "01001000" None None (Some origem.Token) with
    | Error erro, _ -> Assert.IsAssignableFrom<OperationCanceledException> erro |> ignore
    | Ok valor, _ -> failwithf "não deveria responder: %A" valor

let private consultarRua responder estado cidade rua =
    let rede = new Rede(responder)
    use cliente = new HttpClient(rede)
    let resultado =
        try
            Ok((consultarCepsDoEndereco cliente { State = estado; City = cidade; Street = rua }).GetAwaiter().GetResult())
        with erro -> Error erro
    resultado, Seq.toList rede.Urls

[<Fact>]
let shouldListTheCepsOfAStreet () =
    let corpo = """[{"cep":"01001-000","logradouro":"Praça da Sé","complemento":"lado ímpar","bairro":"Sé","localidade":"São Paulo","uf":"SP","ddd":"11"}]"""
    let resultado, urls = consultarRua (fun _ _ -> json HttpStatusCode.OK corpo) " sp " "São Paulo" " Praça da Sé "
    let endereco = Result.defaultWith raise resultado |> List.exactlyOne
    Assert.Equal("01001-000", endereco.Cep)
    Assert.Equal(Some "11", endereco.Ddd)
    Assert.Equal(None, endereco.Gia)
    Assert.Equal<string list>([ "https://viacep.com.br/ws/SP/Sao%20Paulo/Praca%20da%20Se/json/" ], urls)

[<Theory>]
[<InlineData("XX", "São Paulo", "Praça da Sé")>]
[<InlineData(null, "São Paulo", "Praça da Sé")>]
[<InlineData("SP", "SP", "Praça da Sé")>]
[<InlineData("SP", "São Paulo", " Sé ")>]
[<InlineData("SP", "São Paulo", null)>]
let shouldRejectInvalidAddressWithoutARequest (estado: string) (cidade: string) (rua: string) =
    let resultado, urls = consultarRua (fun _ _ -> json HttpStatusCode.OK "[]") estado cidade rua
    falhaCom<GetInfoByAddressValidationException, _> resultado
    Assert.Empty urls

[<Fact>]
let shouldTellTheErrorsOfAStreetLookup () =
    let com resposta = consultarRua (fun _ _ -> resposta ()) "SP" "São Paulo" "Praça da Sé" |> fst
    falhaCom<GetInfoByAddressNotFoundException, _> (com (fun () -> json HttpStatusCode.OK "[]"))
    falhaCom<GetInfoByAddressException, _> (com (fun () -> json HttpStatusCode.BadRequest ""))
    falhaCom<HttpRequestException, _> (com semConexao)

[<Fact>]
let shouldGenerateCepsInsideTheRanges () =
    for _ in 1..500 do
        let cep = Cep.Generate()
        Assert.True((Cep.GetState cep).IsSome, cep)
