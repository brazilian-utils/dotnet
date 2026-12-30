module BrazilianUtils.PixPayload

open System
open System.Globalization
open System.Text
open System.Text.RegularExpressions
open Helpers

/// Campos de um payload de BR Code (Pix "copia e cola").
type PixPayloadInfo =
    { Key: string option
      Url: string option
      MerchantName: string
      MerchantCity: string
      PointOfInitiation: string
      Amount: decimal option
      Txid: string option
      Description: string option
      /// ISPB do facilitador de serviço de saque.
      WithdrawalFacilitator: string option }

/// Parâmetros para gerar um payload de BR Code.
type GeneratePixPayloadParams =
    { Key: string option
      Url: string option
      MerchantName: string
      MerchantCity: string
      Amount: decimal option
      Txid: string option
      Description: string option }

let private guiPix = "br.gov.bcb.pix"
let private tamanhoMaximoTemplate = 99
let private tamanhoMaximoDescricao = 72

let private padraoTxid = @"\A[A-Za-z0-9]{1,25}\z"

/// Host com pelo menos um ponto e um caminho, sem `https://`.
let private padraoUrl =
    let rotulo = "[A-Za-z0-9](?:[A-Za-z0-9-]*[A-Za-z0-9])?"
    $@"\A{rotulo}(?:\.{rotulo})+(?:/(?:%%[0-9A-Fa-f]{{2}}|[A-Za-z0-9._~!$&'()*+,;=:@-])*)*\z"

/// Lê os objetos TLV (id e tamanho com 2 dígitos cada, e valor) de um texto. None
/// quando ele não é todo formado por objetos, ou um id se repete.
let private lerTlv (texto: string) : Map<string, string> option =
    let rec ler (campos: Map<string, string>) (inicio: int) =
        if inicio = texto.Length then
            Some campos
        elif inicio + 4 > texto.Length || texto.Substring(inicio, 4) |> Seq.exists (Char.IsAsciiDigit >> not) then
            None
        else
            let id = texto.Substring(inicio, 2)
            let tamanho = int (texto.Substring(inicio + 2, 2))
            let fim = inicio + 4 + tamanho
            if tamanho = 0 || fim > texto.Length || campos.ContainsKey id then
                None
            else
                ler (campos.Add(id, texto.Substring(inicio + 4, tamanho))) fim
    ler Map.empty 0

/// CRC-16/CCITT-FALSE (polinômio 0x1021, valor inicial 0xFFFF) dos bytes em
/// UTF-8, em hexadecimal.
let private crc16 (texto: string) : string =
    let mutable crc = 0xFFFFus
    for byte in Encoding.UTF8.GetBytes texto do
        crc <- crc ^^^ (uint16 byte <<< 8)
        for _ in 1 .. 8 do
            crc <- if crc &&& 0x8000us <> 0us then (crc <<< 1) ^^^ 0x1021us else crc <<< 1
    crc.ToString "X4"

/// O template de Merchant Account Information (ids 26 a 51) do Pix.
let private acharContaPix (campos: Map<string, string>) : Map<string, string> option =
    [ 26..51 ]
    |> List.tryPick (fun id ->
        campos
        |> Map.tryFind (string id)
        |> Option.bind lerTlv
        |> Option.filter (fun conta ->
            match conta.TryFind "00" with
            | Some gui -> gui.ToLowerInvariant() = guiPix
            | None -> false))

/// Uma chave, na forma canônica, ou uma URL, nunca as duas. Só a chave pode ter um
/// facilitador de saque.
let private temContaValida (conta: Map<string, string>) : bool =
    match conta.TryFind "01", conta.TryFind "25", conta.TryFind "03" with
    | None, Some url, None -> Regex.IsMatch(url, padraoUrl)
    | Some chave, None, facilitador ->
        PixKey.GetInfo chave |> Option.exists (fun info -> info.Value = chave)
        && facilitador |> Option.forall (fun ispb -> Regex.IsMatch(ispb, @"\A[0-9]{8}\z"))
    | _ -> false

/// Só um BR Code dinâmico ou de saque pode ter valor zero.
let private temValorValido (campos: Map<string, string>) (conta: Map<string, string>) : bool =
    match campos.TryFind "54" with
    | None -> true
    | Some valor ->
        valor.Length <= 13
        && Regex.IsMatch(valor, @"\A[0-9]+(?:\.[0-9]{0,2})?\z")
        && (valor |> Seq.exists (fun c -> c >= '1') || conta.ContainsKey "25" || conta.ContainsKey "03")

let private lerTxid (campos: Map<string, string>) : string option =
    campos.TryFind "62" |> Option.bind lerTlv |> Option.bind (Map.tryFind "05")

/// Interpreta um payload de BR Code do Pix ("copia e cola") em seus campos;
/// devolve None quando ele não é válido, nunca um resultado parcial.
///
/// São conferidos a estrutura TLV, o CRC-16, os campos obrigatórios e o tamanho
/// deles, a chave (na forma que `PixKey.GetInfo` devolve) ou a URL, o valor e o
/// txid. Em um payload dinâmico, o valor e o txid ficam no PSP e não são lidos.
let GetInfo (value: string) : PixPayloadInfo option =
    let payload = (lerCodigo value).Trim()
    let terminaComCrc =
        payload.Length > 8
        && payload.Substring(payload.Length - 8, 4) = "6304"
        && crc16 (payload.Substring(0, payload.Length - 4)) = payload.Substring(payload.Length - 4).ToUpperInvariant()
    // O CRC é o último objeto, e o que vem antes dele também é todo TLV.
    let campos =
        if terminaComCrc && payload.StartsWith("000201", StringComparison.Ordinal) then
            lerTlv (payload.Substring(0, payload.Length - 8))
        else
            None
    match campos with
    | None -> None
    | Some campos ->
        let temAte tamanho id = campos.TryFind id |> Option.exists (fun valor -> valor.Length <= tamanho)
        let inicio = campos.TryFind "01"
        match acharContaPix campos, lerTxid campos with
        | Some conta, Some txid when
            not (campos.ContainsKey "63")
            && (inicio.IsNone || inicio = Some "11" || inicio = Some "12")
            && campos.TryFind "52" |> Option.exists (fun categoria -> Regex.IsMatch(categoria, @"\A[0-9]{4}\z"))
            && campos.TryFind "53" = Some "986"
            && campos.TryFind "58" = Some "BR"
            && temAte 25 "59"
            && temAte 15 "60"
            && temContaValida conta
            && temValorValido campos conta
            && (conta.ContainsKey "25" || txid = "***" || Regex.IsMatch(txid, padraoTxid))
            ->
            let dinamico = conta.ContainsKey "25"
            Some
                { Key = conta.TryFind "01"
                  Url = conta.TryFind "25"
                  MerchantName = campos.["59"]
                  MerchantCity = campos.["60"]
                  PointOfInitiation = if dinamico || inicio = Some "12" then "dynamic" else "static"
                  Amount =
                    campos.TryFind "54"
                    |> Option.filter (fun _ -> not dinamico)
                    |> Option.map (fun valor -> Decimal.Parse(valor, CultureInfo.InvariantCulture))
                  Txid = if dinamico || txid = "***" then None else Some txid
                  Description = conta.TryFind "02"
                  WithdrawalFacilitator = conta.TryFind "03" }
        | _ -> None

/// Valida um payload de BR Code do Pix. Confere o mesmo que `GetInfo`.
let IsValid (value: string) : bool = (GetInfo value).IsSome

/// Escreve um objeto TLV (id, tamanho com 2 dígitos e valor).
let private escreverTlv (id: string) (valor: string) : string =
    id + valor.Length.ToString("D2") + valor

/// Reduz um texto a ASCII imprimível (sem acentos, espaços repetidos ou nas
/// pontas) e corta em `tamanho` caracteres.
let private paraCampoAscii (tamanho: int) (texto: string) : string =
    let semAcentos = Text.RemoveAccents texto
    let ascii =
        Regex.Replace(semAcentos, @"\s", " ")
        |> String.filter (fun c -> c >= ' ' && c <= '~')
    let campo = Regex.Replace(ascii, " +", " ").Trim()
    if campo.Length > tamanho then campo.Substring(0, tamanho).Trim() else campo

/// Valor em reais com 2 casas decimais; None quando não é positivo, tem mais de
/// 2 casas ou não cabe nos 13 caracteres do campo.
let private formatarValor (valor: decimal) : string option =
    let texto = valor.ToString("0.00", CultureInfo.InvariantCulture)
    // Comparado com 10 casas: 0.1 + 0.2 em ponto flutuante é 0.30000000000000004.
    let temMaisDe2Casas = Decimal.Round(valor, 10) <> Decimal.Round(valor, 2)
    if texto <> "0.00" && valor > 0M && not temMaisDe2Casas && texto.Length <= 13 then Some texto else None

/// Gera o payload de um BR Code do Pix ("copia e cola"), com o CRC-16.
///
/// - Informe `Key` (estático) ou `Url` (dinâmico, sem `https://`), nunca os dois.
///   Com `Url`, o valor e o txid ficam no PSP: `Amount` e `Txid` são rejeitados.
/// - `MerchantName` e `MerchantCity` perdem os acentos e são cortados em 25 e 15
///   caracteres; `Description` é cortada no espaço que sobra no template.
/// - `Amount` precisa ser positivo e ter no máximo 2 casas decimais; `Txid`
///   aceita de 1 a 25 letras e dígitos.
///
/// Devolve None quando algum campo é inválido.
let Generate (parametros: GeneratePixPayloadParams) : string option =
    let identificador =
        match parametros.Key, parametros.Url with
        | Some chave, None -> PixKey.GetInfo chave |> Option.map (fun info -> escreverTlv "01" info.Value)
        | None, Some url when
            not (isNull url)
            && url.Length <= 77
            && Regex.IsMatch(url, padraoUrl)
            && parametros.Amount.IsNone
            && parametros.Txid.IsNone ->
            Some (escreverTlv "25" url)
        | _ -> None

    let nome = paraCampoAscii 25 parametros.MerchantName
    let cidade = paraCampoAscii 15 parametros.MerchantCity

    let valor =
        match parametros.Amount with
        | None -> Some ""
        | Some numero -> formatarValor numero |> Option.map (escreverTlv "54")

    let txid =
        match parametros.Txid with
        | None -> Some "***"
        | Some texto when not (isNull texto) && Regex.IsMatch(texto, padraoTxid) -> Some texto
        | Some _ -> None

    match identificador, valor, txid with
    | Some identificador, Some valor, Some txid when nome <> "" && cidade <> "" ->
        let conta = escreverTlv "00" guiPix + identificador
        let espaco = min tamanhoMaximoDescricao (tamanhoMaximoTemplate - conta.Length - 4)
        let descricao =
            match parametros.Description with
            | Some texto when espaco > 0 -> paraCampoAscii espaco texto
            | _ -> ""
        let payload =
            String.Join(
                "",
                [ escreverTlv "00" "01"
                  (if parametros.Url.IsSome then escreverTlv "01" "12" else "")
                  escreverTlv "26" (conta + (if descricao = "" then "" else escreverTlv "02" descricao))
                  escreverTlv "52" "0000"
                  escreverTlv "53" "986"
                  valor
                  escreverTlv "58" "BR"
                  escreverTlv "59" nome
                  escreverTlv "60" cidade
                  escreverTlv "62" (escreverTlv "05" txid)
                  "6304" ]
            )
        Some (payload + crc16 payload)
    | _ -> None
