module BrazilianUtils.Tests.PixPayloadTests

open BrazilianUtils
open Xunit

// Payload de controle, só com chave (sem URL), CRC correto: prova que a
// montagem dos payloads usados abaixo é válida (ou seja, que o teste
// seguinte falha pela regra certa, não por CRC/estrutura incorreta).
[<Fact>]
let payloadWithOnlyKeyShouldBeValid () =
    let payload = "00020101021126380014br.gov.bcb.pix0116user@example.com5204000053039865802BR5910LOJA TESTE6009SAO PAULO62070503***6304AF63"
    PixPayload.IsValid payload
    |> Assert.True

[<Fact>]
let payloadWithBothKeyAndUrlShouldBeInvalid () =
    // Regressão: `extrairCampos` só rejeitava quando chave e URL estavam
    // ambas ausentes, mas aceitava quando ambas estavam presentes ao mesmo
    // tempo (chave estática e URL dinâmica são mutuamente exclusivas).
    let payload = "00020101021226640014br.gov.bcb.pix0116user@example.com2522pix.example.com/abc1235204000053039865802BR5910LOJA TESTE6009SAO PAULO62070503***630475DB"
    PixPayload.IsValid payload
    |> Assert.False

let private parametros key url merchantName merchantCity amount txid description : PixPayload.GeneratePixPayloadParams =
    { Key = Option.ofObj key
      Url = Option.ofObj url
      MerchantName = merchantName
      MerchantCity = merchantCity
      Amount =
        Option.ofObj amount
        |> Option.map (fun texto -> System.Decimal.Parse(texto, System.Globalization.CultureInfo.InvariantCulture))
      Txid = Option.ofObj txid
      Description = Option.ofObj description }

[<Theory>]
[<InlineData("123e4567-e12b-12d1-a456-426655440000", null, "Fulano de Tal", "BRASILIA", null, null, null, "00020126580014br.gov.bcb.pix0136123e4567-e12b-12d1-a456-4266554400005204000053039865802BR5913Fulano de Tal6008BRASILIA62070503***63041D3D")>]
[<InlineData("a{b}@example.com", null, "Fulano", "Brasilia", null, null, null, "00020126380014br.gov.bcb.pix0116a{b}@example.com5204000053039865802BR5906Fulano6008Brasilia62070503***63049AB3")>]
[<InlineData("123.456.789-09", null, "Fulano de Tal", "Brasília", "123.45", null, null, "00020126330014br.gov.bcb.pix0111123456789095204000053039865406123.455802BR5913Fulano de Tal6008Brasilia62070503***630479EE")>]
[<InlineData(null, "pix.example.com/qr/v2/1234", "Fulano de Tal", "Brasília", null, null, null, "00020101021226480014br.gov.bcb.pix2526pix.example.com/qr/v2/12345204000053039865802BR5913Fulano de Tal6008Brasilia62070503***6304FC66")>]
[<InlineData("71c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d", null, "João da Silva Sauro Júnior Segundo", "São José dos Campos do Sul", null, null, null, "00020126580014br.gov.bcb.pix013671c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d5204000053039865802BR5925Joao da Silva Sauro Junio6015Sao Jose dos Ca62070503***63047E1C")>]
[<InlineData("71c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d", null, "Ação Ñandú", "Brasília", null, null, null, "00020126580014br.gov.bcb.pix013671c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d5204000053039865802BR5910Acao Nandu6008Brasilia62070503***630495AE")>]
[<InlineData("71c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d", null, "Fulano", "Brasília", "10.5", "PEDIDO42", null, "00020126580014br.gov.bcb.pix013671c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d520400005303986540510.505802BR5906Fulano6008Brasilia62120508PEDIDO42630418B1")>]
[<InlineData("71c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d", null, "Fulano", "Brasília", null, "AAAAAAAAAAAAAAAAAAAAAAAAA", null, "00020126580014br.gov.bcb.pix013671c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d5204000053039865802BR5906Fulano6008Brasilia62290525AAAAAAAAAAAAAAAAAAAAAAAAA6304F4F8")>]
[<InlineData("71c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d", null, "Fulano", "Brasília", null, null, "Pagamento do pedido", "00020126810014br.gov.bcb.pix013671c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d0219Pagamento do pedido5204000053039865802BR5906Fulano6008Brasilia62070503***6304B302")>]
[<InlineData("71c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d", null, "Fulano", "Brasília", "0.30000000000000004", null, null, "00020126580014br.gov.bcb.pix013671c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d52040000530398654040.305802BR5906Fulano6008Brasilia62070503***6304964E")>]
[<InlineData(null, "pix.example.com/aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa", "Fulano", "Brasília", null, null, null, "00020101021226990014br.gov.bcb.pix2577pix.example.com/aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa5204000053039865802BR5906Fulano6008Brasilia62070503***63041C95")>]
let shouldGenerate (key: string) (url: string) (merchantName: string) (merchantCity: string) (amount: string) (txid: string) (description: string) (esperado: string) =
    let gerado = PixPayload.Generate (parametros key url merchantName merchantCity amount txid description)
    Assert.Equal(Some esperado, gerado)
    Assert.True(PixPayload.IsValid gerado.Value)

[<Theory>]
[<InlineData("11257245286", null, "Fulano", "Brasilia", null, null, null)>]
[<InlineData(null, null, "Fulano", "Brasilia", null, null, null)>]
[<InlineData("71c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d", "pix.example.com/qr/v2/1234", "Fulano", "Brasilia", null, null, null)>]
[<InlineData(null, "", "Fulano", "Brasilia", null, null, null)>]
[<InlineData("fulano@example.com", null, "Fulano", "Brasilia", "0.001", null, null)>]
[<InlineData(null, "pix.example.com/qr/v2/1234", "Fulano", "Brasilia", "10", null, null)>]
[<InlineData(null, "pix.example.com/qr/v2/1234", "Fulano", "Brasilia", null, "ABC123", null)>]
[<InlineData("71c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d", null, "   ", "Brasilia", null, null, null)>]
[<InlineData("71c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d", null, "💸", "Brasilia", null, null, null)>]
[<InlineData("71c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d", null, "Fulano", " ", null, null, null)>]
[<InlineData("a&b@example.com", null, "Fulano", "Brasilia", null, null, null)>]
[<InlineData(null, null, "Fulano", "Brasília", null, null, null)>]
[<InlineData("123.456.789-09", "pix.example.com/qr/v2/1234", "Fulano", "Brasília", null, null, null)>]
[<InlineData("71c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d", null, "Fulano", "Brasília", "0.005", null, null)>]
[<InlineData("71c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d", null, "Fulano", "Brasília", "123.456", null, null)>]
[<InlineData("71c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d", null, "Fulano", "Brasília", "0", null, null)>]
[<InlineData("71c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d", null, "Fulano", "Brasília", "-5", null, null)>]
[<InlineData("71c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d", null, "Fulano", "Brasília", null, "PED-42", null)>]
[<InlineData("71c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d", null, "Fulano", "Brasília", null, "AAAAAAAAAAAAAAAAAAAAAAAAAA", null)>]
[<InlineData(null, "pix.example.com/qr/v2/1234", "Fulano", "Brasília", "1", null, null)>]
[<InlineData(null, "https://pix.example.com/qr/v2/1234", "Fulano", "Brasília", null, null, null)>]
[<InlineData(null, "pix.example.com/aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa", "Fulano", "Brasília", null, null, null)>]
[<InlineData("71c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d", null, "Fulano", "", null, null, null)>]
[<InlineData("71c7d9be-4b85-4e43-9f1c-1f3b8b4e9a2d", null, "Fulano", "Brasília", "99999999999.99", null, null)>]
let shouldGenerateReturnNone (key: string) (url: string) (merchantName: string) (merchantCity: string) (amount: string) (txid: string) (description: string) =
    Assert.Equal(None, PixPayload.Generate (parametros key url merchantName merchantCity amount txid description))

[<Theory>]
[<InlineData("00020126360014br.gov.bcb.pix0114123.456.789-095204000053039865802BR5906Fulano6008BRASILIA62070503***6304AC3F")>] // a chave não está na forma canônica
[<InlineData("00020126330014br.gov.bcb.pix0111123456789095204000053038405802BR5906Fulano6008BRASILIA62070503***6304A400")>] // moeda
[<InlineData("00020126330014br.gov.bcb.pix0111123456789095204000053039865802BR5926AAAAAAAAAAAAAAAAAAAAAAAAAA6008BRASILIA62070503***63042185")>] // nome longo
[<InlineData("00020126330014br.gov.bcb.pix0111123456789095204000053039865802BR5906Fulano6016AAAAAAAAAAAAAAAA62070503***63042788")>] // cidade longa
[<InlineData("00020126330014br.gov.bcb.pix01111234567890952040000530398654040.005802BR5906Fulano6008BRASILIA62070503***6304BB7E")>] // valor zero
[<InlineData("00020126330014br.gov.bcb.pix01111234567890952040000530398654051.2345802BR5906Fulano6008BRASILIA62070503***6304981F")>] // 3 casas decimais
[<InlineData("00020126330014br.gov.bcb.pix0111123456789095204000053039865802BR5906Fulano6008BRASILIA62100506PED-4263047F52")>] // txid
[<InlineData("00020101021326330014br.gov.bcb.pix0111123456789095204000053039865802BR5906Fulano6008BRASILIA62070503***6304E9ED")>] // ponto de iniciação
[<InlineData("00020126440014br.gov.bcb.pix011112345678909030712345675204000053039865802BR5906Fulano6008BRASILIA62070503***6304D743")>] // facilitador de saque
[<InlineData("00020126330014br.gov.bcb.pix2511localhost/x5204000053039865802BR5906Fulano6008BRASILIA62070503***63045FF2")>] // URL sem ponto no host
[<InlineData("00020126330014br.gov.bcb.pix0111123456789095204000053039865802BR5906Fulano6008BRASILIA6304AA07")>] // sem txid
let shouldBeInvalid (payload: string) =
    Assert.False(PixPayload.IsValid payload)
    Assert.Equal(None, PixPayload.GetInfo payload)

[<Fact>]
let shouldReadEveryField () =
    let esperado : PixPayload.PixPayloadInfo =
        { Key = Some "12345678909"
          Url = None
          MerchantName = "João"
          MerchantCity = "BRASILIA"
          PointOfInitiation = "static"
          Amount = Some 0M
          Txid = Some "ABC1"
          Description = Some "Saque"
          WithdrawalFacilitator = Some "12345678" }
    let payload = "00020126540014br.gov.bcb.pix0111123456789090205Saque03081234567852040000530398654040.005802BR5904João6008BRASILIA62080504ABC16304D3A1"
    Assert.Equal(Some esperado, PixPayload.GetInfo $"  {payload}\n")

// Em um payload dinâmico, o valor e o txid ficam no PSP.
[<Fact>]
let shouldIgnoreAmountAndTxidOfDynamicPayload () =
    let info = (PixPayload.GetInfo "00020126480014br.gov.bcb.pix2526pix.example.com/qr/v2/1234520400005303986540510.005802BR5906Fulano6008BRASILIA62080504ABC16304DE86").Value
    Assert.Equal("dynamic", info.PointOfInitiation)
    Assert.Equal(None, info.Amount)
    Assert.Equal(None, info.Txid)
