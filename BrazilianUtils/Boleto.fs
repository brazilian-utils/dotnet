module BrazilianUtils.Boleto

open System
open Helpers

type private PartialPosition(startPos: int, endPos: int, checkDigitPos: int) =
    member this.StartPos = startPos
    member this.EndPos = endPos
    member this.CheckDigitPos = checkDigitPos

type private Partial(value: int list, checkDigit: int) =
    member this.Value = value
    member this.CheckDigit = checkDigit

let private partialPositions =
    [ new PartialPosition(0, 8, 9)
      new PartialPosition(10, 19, 20)
      new PartialPosition(21, 30, 31) ]

let private calculatePartialDigit (value : int list) =
    let weights = [ 2; 1 ]
    let accumulatorRule index digit =
        let weight = weights.[index % 2]
        let res = digit * weight
        if res > 9 then 1 + (res % 10) else res
    value
    |> List.rev
    |> List.mapi accumulatorRule
    |> List.sum
    |> (fun x -> x % 10)
    |> (fun x -> (10 - x) % 10)

let private validatePartialCheckDigit (partial: Partial) =
    partial.Value
    |> calculatePartialDigit
    |> ((=) partial.CheckDigit)

let boletoWeights =
    let initialWeight = 2;
    let nextWeightRule value =
        match value with
        | value when value < 9 -> value + 1
        | _ -> initialWeight
    let nextWeight acc =
        acc
        |> Seq.last
        |> nextWeightRule
    [0..41]
    |> List.fold(fun acc elem ->  acc @ [acc |> nextWeight]) [initialWeight]
    |> List.rev

let private calculateBoletoDigit (value: int list) =
    let digitRule digit =
        match digit with
        | 0 | 1 -> 1
        | _ -> 11 - digit
    value
    |> calculateModulus11 boletoWeights
    |> digitRule

let private getPartials (dl : int list) =
    partialPositions
    |> Seq.map (fun p -> new Partial(dl.[p.StartPos..p.EndPos], dl.[p.CheckDigitPos]))

let private validateDigitableLinePartials dl =
    dl |> getPartials
    |> Seq.forall validatePartialCheckDigit

let private convertDigitableLineToBoleto (value: int list) =
    value.[0..3] @ value.[32..46] @ value.[4..8] @ value.[10..19] @ value.[21..30]

let private validateBoleto (boleto: int list) =
    boleto.[0..3] @ boleto.[5..43]
    |> calculateBoletoDigit
    |> ((=) boleto.[4])

let private validateDigitableLine dl  =
    let boleto = convertDigitableLineToBoleto dl
    validateDigitableLinePartials dl && validateBoleto boleto

//  Visible members
let IsValid value =
    let clearValue = stringToIntList value
    let digitableLineLength = 47
    let boletoLength = 44
    match clearValue.Length with
    | x when x = digitableLineLength -> clearValue |> validateDigitableLine
    | x when x = boletoLength -> clearValue |> validateBoleto
    | _ -> false

let private paraTexto (value: obj) : string =
    match value with
    | :? string as s -> s
    | :? int as i -> string i
    | :? int64 as i -> string i
    | _ -> ""

/// Remove a formatação do boleto e mantém apenas dígitos, limitado a 47
/// dígitos (48 para um boleto de arrecadação, reconhecido pelo primeiro
/// dígito "8").
let Parse (value: obj) : string =
    let apenasDigitos = OnlyNumbers (paraTexto value)
    let limite = if apenasDigitos.Length > 0 && apenasDigitos.[0] = '8' then 48 else 47
    if apenasDigitos.Length > limite then apenasDigitos.Substring(0, limite) else apenasDigitos

/// Formata a linha digitável de um boleto bancário
/// (`00000.00000 00000.000000 00000.000000 0 00000000000000`) ou, quando são 48
/// dígitos começados por 8, de um boleto de arrecadação (4 blocos de
/// `00000000000-0`), aplicando a máscara até onde os dígitos alcançarem. Aceita
/// texto ou número inteiro e não valida (use `IsValid`). `pad` preenche com zeros
/// à esquerda.
///
/// Examples:
///     FormatWithOptions "0019000009" None = "00190.00009"
let FormatWithOptions (value: obj) (pad: bool option) : string =
    let digitos = apenasDigitos (lerCodigo value)
    let mascara =
        if digitos.Length = 48 && digitos.[0] = '8' then
            "00000000000-0 00000000000-0 00000000000-0 00000000000-0"
        else
            "00000.00000 00000.000000 00000.000000 0 00000000000000"
    aplicarMascara mascara pad digitos

/// Formata um boleto com sua máscara impressa. Não valida (use `IsValid`).
///
/// - Linha digitável de cobrança bancária (47 dígitos): agrupada como
///   `00000.00000 00000.000000 00000.000000 0 00000000000000`.
/// - Linha digitável de arrecadação (48 dígitos, começa com "8"): quatro
///   blocos de 11 dígitos, cada um seguido de seu dígito verificador.
let Format (value: obj) : string =
    let digitos = Parse value
    if digitos = "" then
        ""
    else
        let mutable resultado = digitos
        let aplicar posicoes separadores =
            List.iter2
                (fun posicao separador ->
                    if resultado.Length > posicao then
                        resultado <- resultado.Substring(0, posicao) + separador + resultado.Substring(posicao))
                posicoes
                separadores
        if digitos.[0] = '8' then
            aplicar [ 11; 13; 25; 27; 39; 41; 53 ] [ "-"; " "; "-"; " "; "-"; " "; "-" ]
        else
            aplicar [ 5; 11; 17; 24; 30; 37; 39 ] [ "."; " "; "."; " "; "."; " "; " " ]
        resultado

/// Gera uma linha digitável de cobrança bancária (47 dígitos) aleatória e
/// válida, construída para satisfazer `IsValid` por construção (não apenas
/// por tentativa e erro).
let Generate () : string =
    let random = Random()
    let gerarDigitos n = List.init n (fun _ -> random.Next(0, 10))
    let banco = gerarDigitos 3
    let moeda = [ 9 ]
    let campo1Parte = gerarDigitos 5
    let campo2 = gerarDigitos 10
    let campo3 = gerarDigitos 10
    let fatorVencimento = [ 0; 0; 0; 0 ] // sem fator de vencimento (valor < 1000)
    let valor = gerarDigitos 10

    let baseParaDac = banco @ moeda @ fatorVencimento @ valor @ campo1Parte @ campo2 @ campo3
    let dac = calculateBoletoDigit baseParaDac
    let dv1 = calculatePartialDigit (banco @ moeda @ campo1Parte)
    let dv2 = calculatePartialDigit campo2
    let dv3 = calculatePartialDigit campo3

    banco @ moeda @ campo1Parte @ [ dv1 ] @ campo2 @ [ dv2 ] @ campo3 @ [ dv3 ] @ [ dac ] @ fatorVencimento @ valor
    |> List.map string
    |> String.concat ""

/// Dados de um boleto. `Type`, `Segment`, `Value` e `HasEffectiveValue` só são
/// preenchidos em um boleto de arrecadação (convênios e tributos), e `Ispb` só
/// em um boleto que identifica a instituição pelo ISPB.
type BoletoInfo =
    { /// Valor em centavos.
      Amount: int64
      ExpirationDate: DateTime option
      BankCode: string
      Ispb: string option
      Type: string option
      Segment: int option
      Value: decimal option
      HasEffectiveValue: bool option }

/// Módulo 11 da arrecadação: pesos 2 a 9 a partir da direita; resto 0 ou 1 vira 0.
let private calcularModulo11Arrecadacao (value: int list) =
    let soma = value |> List.rev |> List.mapi (fun i digito -> digito * (i % 8 + 2)) |> List.sum
    match soma % 11 with
    | 0 | 1 -> 0
    | resto -> 11 - resto

/// Lê um boleto de arrecadação (linha digitável de 48 dígitos ou código de
/// barras de 44) e devolve os 44 dígitos do código de barras, com os dígitos
/// verificadores conferidos.
let private lerArrecadacao (digitos: int list) : int list option =
    let calcularDigito =
        // O identificador de valor diz também qual módulo o boleto usa.
        match digitos |> List.tryItem 2 with
        | Some 6 | Some 7 -> Some calculatePartialDigit
        | Some 8 | Some 9 -> Some calcularModulo11Arrecadacao
        | _ -> None
    match calcularDigito with
    | Some calcular when digitos.[0] = 8 && digitos.[1] <> 0 && digitos.[1] <> 8 ->
        let codigoDeBarras =
            match digitos.Length with
            | 44 -> Some digitos
            | 48 ->
                let blocos = digitos |> List.chunkBySize 12
                if blocos |> List.forall (fun bloco -> calcular bloco.[0..10] = bloco.[11]) then
                    Some (blocos |> List.collect (fun bloco -> bloco.[0..10]))
                else
                    None
            | _ -> None
        codigoDeBarras
        |> Option.filter (fun codigo -> calcular (codigo.[0..2] @ codigo.[4..43]) = codigo.[3])
    | _ -> None

let private dataBaseDoFator = DateTime(1997, 10, 7)
let private cicloDoFator = 9000

/// Data de vencimento de um fator. O fator voltou a 1000 em 22/02/2025, depois
/// de 9999, então o mesmo fator serve a uma data a cada 9000 dias: vale a que
/// estiver entre 3000 dias antes e 5500 dias depois da data de referência.
let private calcularVencimento (fator: int) (referencia: DateTime) : DateTime option =
    if fator < 1000 then
        None
    else
        let dias = (referencia.Date - dataBaseDoFator).Days - fator
        let ciclo = max 0 (int (floor (float dias / float cicloDoFator)))
        let candidatos =
            [ ciclo; ciclo + 1 ]
            |> List.map (fun c -> c * cicloDoFator + fator)
            |> List.filter (fun dias -> dias <= (DateTime.MaxValue - dataBaseDoFator).Days)
            |> List.map (fun dias -> dataBaseDoFator.AddDays(float dias))
        let diferenca (data: DateTime) = (data - referencia.Date).Days
        candidatos
        |> List.tryFind (fun data -> diferenca data >= -3000 && diferenca data <= 5500)
        |> Option.orElse (Some (candidatos |> List.minBy (fun data -> abs (diferenca data))))

/// Extrai os dados de um boleto (linha digitável ou código de barras): valor em
/// centavos, vencimento, banco e, em um boleto de arrecadação, o segmento e se
/// o valor é efetivo. Devolve None quando o boleto é inválido.
///
/// `referenceDate` (padrão: hoje) resolve o vencimento, porque o fator de
/// vencimento se repete a cada 9000 dias. Diferente de `IsValid`, reconhece o
/// boleto de arrecadação, exige o código de moeda 9 (real) e rejeita letras em
/// volta dos dígitos.
///
/// Examples:
///     (GetInfo "00190000090114971860168524522114675860000102656" None).Value.Amount = 102656L
let GetInfo (value: string) (referenceDate: DateTime option) : BoletoInfo option =
    let padrao = @"\A[0-9]+(?:[\s.\-/]+[0-9]+)*\z"
    if isNull value || not (System.Text.RegularExpressions.Regex.IsMatch(value.Trim(), padrao)) then
        None
    else
        let digitos = stringToIntList value
        let paraNumero (parte: int list) = parte |> List.fold (fun total digito -> total * 10L + int64 digito) 0L
        match lerArrecadacao digitos with
        | Some codigo ->
            let valor = paraNumero codigo.[4..14]
            Some
                { Amount = valor
                  ExpirationDate = None
                  BankCode = ""
                  Ispb = None
                  Type = Some "arrecadacao"
                  Segment = Some codigo.[1]
                  Value = Some (decimal valor / 100M)
                  HasEffectiveValue = Some (codigo.[2] = 6 || codigo.[2] = 8) }
        | None ->
            let codigoDeBarras =
                match digitos.Length with
                | 47 when validateDigitableLine digitos -> Some (convertDigitableLineToBoleto digitos)
                // Um código de barras que começa com 8 é sempre de arrecadação.
                | 44 when digitos.[0] <> 8 && validateBoleto digitos -> Some digitos
                | _ -> None
            match codigoDeBarras with
            | None -> None
            | Some codigo ->
                // Sem código COMPE, a instituição vem como 988, moeda 0 e fator
                // 0000, e o ISPB ocupa o lugar do valor.
                let usaIspb = codigo.[0..3] = [ 9; 8; 8; 0 ] && codigo.[5..10] |> List.forall ((=) 0)
                if not usaIspb && codigo.[3] <> 9 then
                    None
                else
                    let texto (parte: int list) = parte |> List.map string |> String.concat ""
                    Some
                        { Amount = if usaIspb then 0L else paraNumero codigo.[9..18]
                          ExpirationDate =
                            calcularVencimento (int (paraNumero codigo.[5..8])) (defaultArg referenceDate DateTime.Today)
                          BankCode = texto codigo.[0..2]
                          Ispb = if usaIspb then Some (texto codigo.[11..18]) else None
                          Type = None
                          Segment = None
                          Value = None
                          HasEffectiveValue = None }

/// Gera a linha digitável de um boleto aleatório e válido, sem formatação.
/// `tipo` é "bancario" (o padrão, 47 dígitos) ou "arrecadacao" (48 dígitos).
let GenerateWithOptions (tipo: string option) : string =
    if tipo <> Some "arrecadacao" then
        Generate()
    else
        let calcular, identificador =
            if Random.Shared.Next 2 = 0 then
                calculatePartialDigit, Random.Shared.Next(6, 8)
            else
                calcularModulo11Arrecadacao, Random.Shared.Next(8, 10)

        let inicio = [ 8; Random.Shared.Next(1, 8); identificador ]
        let corpo = generateRandomNumbers 40
        let codigo = inicio @ [ calcular (inicio @ corpo) ] @ corpo
        codigo
        |> List.chunkBySize 11
        |> List.collect (fun bloco -> bloco @ [ calcular bloco ])
        |> List.map string
        |> String.concat ""
