module BrazilianUtils.VoterId

open System

/// <summary>
/// Check if a Brazilian voter id number is valid.
/// It does not verify if the voter id actually exists.
///
/// References:
/// - https://pt.wikipedia.org/wiki/T%C3%ADtulo_de_eleitor
/// - http://clubes.obmep.org.br/blog/a-matematica-nos-documentos-titulo-de-eleitor/
/// </summary>
/// <param name="voterId">String representing the voter id to be verified.</param>
/// <returns>True if the voter id is valid. False otherwise.</returns>
let isValid (voterId: string) : bool =
    
    let getSequentialNumber (id: string) : string =
        id.[..7]
    
    let getFederativeUnion (id: string) : string =
        id.[id.Length - 4..id.Length - 3]
    
    let getVerifyingDigits (id: string) : string =
        id.[id.Length - 2..]
    
    let isFederativeUnionValid (federativeUnion: string) : bool =
        let validUnions = [1..28] |> List.map (sprintf "%02d")
        List.contains federativeUnion validUnions
    
    let isLengthValid (id: string) : bool =
        let fu = getFederativeUnion id
        match id.Length with
        | 12 -> true
        | 13 -> fu = "01" || fu = "02"  // SP and MG edge case
        | _ -> false
    
    let calculateVd1 (sequentialNumber: string) (federativeUnion: string) : int =
        let weights = [2; 3; 4; 5; 6; 7; 8; 9]
        let sum = 
            sequentialNumber
            |> Seq.take 8
            |> Seq.map (string >> int)
            |> Seq.zip weights
            |> Seq.sumBy (fun (w, d) -> w * d)
        
        let rest = sum % 11
        match rest with
        | 0 when federativeUnion = "01" || federativeUnion = "02" -> 1
        | 10 -> 0
        | _ -> rest
    
    let calculateVd2 (federativeUnion: string) (vd1: int) : int =
        let weights = [7; 8; 9]
        let digits = [int (string federativeUnion.[0]); int (string federativeUnion.[1]); vd1]
        
        let sum = 
            List.zip weights digits
            |> List.sumBy (fun (w, d) -> w * d)
        
        let rest = sum % 11
        match rest with
        | 0 when federativeUnion = "01" || federativeUnion = "02" -> 1
        | 10 -> 0
        | _ -> rest
    
    // Main validation logic
    if isNull voterId || String.IsNullOrWhiteSpace(voterId) then
        false
    elif not (voterId |> Seq.forall Char.IsDigit) then
        false
    elif not (isLengthValid voterId) then
        false
    else
        let sequentialNumber = getSequentialNumber voterId
        let federativeUnion = getFederativeUnion voterId
        let verifyingDigits = getVerifyingDigits voterId
        
        if not (isFederativeUnionValid federativeUnion) then
            false
        else
            let vd1 = calculateVd1 sequentialNumber federativeUnion
            let vd2 = calculateVd2 federativeUnion vd1
            
            vd1 = int (string verifyingDigits.[0]) && 
            vd2 = int (string verifyingDigits.[1])


/// <summary>
/// Generates a random valid Brazilian voter registration.
/// </summary>
/// <param name="federativeUnion">Federative union for the voter id that will be generated. 
/// The default value "ZZ" is used for voter IDs issued to foreigners.</param>
/// <returns>A randomly generated valid voter ID for the given federative union, or None if invalid.</returns>
let generate (federativeUnion: string) : string option =
    let ufs = 
        Map.ofList [
            "SP", "01"; "MG", "02"; "RJ", "03"; "RS", "04";
            "BA", "05"; "PR", "06"; "CE", "07"; "PE", "08";
            "SC", "09"; "GO", "10"; "MA", "11"; "PB", "12";
            "PA", "13"; "ES", "14"; "PI", "15"; "RN", "16";
            "AL", "17"; "MT", "18"; "MS", "19"; "DF", "20";
            "SE", "21"; "AM", "22"; "RO", "23"; "AC", "24";
            "AP", "25"; "RR", "26"; "TO", "27"; "ZZ", "28"
        ]
    
    let isFederativeUnionValid (fu: string) : bool =
        let validUnions = [1..28] |> List.map (sprintf "%02d")
        List.contains fu validUnions
    
    let calculateVd1 (sequentialNumber: string) (fu: string) : int =
        let weights = [2; 3; 4; 5; 6; 7; 8; 9]
        let sum = 
            sequentialNumber
            |> Seq.take 8
            |> Seq.map (string >> int)
            |> Seq.zip weights
            |> Seq.sumBy (fun (w, d) -> w * d)
        
        let rest = sum % 11
        match rest with
        | 0 when fu = "01" || fu = "02" -> 1
        | 10 -> 0
        | _ -> rest
    
    let calculateVd2 (fu: string) (vd1: int) : int =
        let weights = [7; 8; 9]
        let digits = [int (string fu.[0]); int (string fu.[1]); vd1]
        
        let sum = 
            List.zip weights digits
            |> List.sumBy (fun (w, d) -> w * d)
        
        let rest = sum % 11
        match rest with
        | 0 when fu = "01" || fu = "02" -> 1
        | 10 -> 0
        | _ -> rest
    
    let ufUpper = federativeUnion.ToUpper()
    match Map.tryFind ufUpper ufs with
    | Some ufNumber when isFederativeUnionValid ufNumber ->
        let random = Random()
        let sequentialNumber = random.Next(0, 100000000).ToString().PadLeft(8, '0')
        let vd1 = calculateVd1 sequentialNumber ufNumber
        let vd2 = calculateVd2 ufNumber vd1
        Some (sprintf "%s%s%d%d" sequentialNumber ufNumber vd1 vd2)
    | _ -> None


/// <summary>
/// Format a voter ID for display with visual spaces.
///
/// This function takes a numeric voter ID string as input and adds standard
/// formatting for display purposes.
/// </summary>
/// <param name="voterId">A numeric voter ID string.</param>
/// <returns>A formatted voter ID string with standard visual spacing, or None if the input is invalid.</returns>
/// <example>
/// <code>
/// formatVoterId "690847092828" // Returns: Some "6908 4709 28 28"
/// formatVoterId "163204010922" // Returns: Some "1632 0401 09 22"
/// </code>
/// </example>
let formatVoterId (voterId: string) : string option =
    if not (isValid voterId) then
        None
    elif voterId.Length = 13 then
        // Caso especial SP/MG: 8 dígitos sequenciais + 1 dígito extra + UF (2) + DVs (2)
        sprintf "%s %s %s %s %s"
            voterId.[..3]
            voterId.[4..7]
            voterId.[8..8]
            voterId.[9..10]
            voterId.[11..12]
        |> Some
    else
        sprintf "%s %s %s %s"
            voterId.[..3]
            voterId.[4..7]
            voterId.[8..9]
            voterId.[10..11]
        |> Some

let private paraTexto (value: obj) : string =
    match value with
    | :? string as s -> s
    | :? int as i -> string i
    | :? int64 as i -> string i
    | _ -> ""

/// Remove a formatação do título de eleitor e mantém apenas dígitos,
/// limitado a 12 dígitos (13 quando os dígitos de UF são SP ou MG).
let Parse (value: obj) : string =
    let apenasDigitos = paraTexto value |> Seq.filter Char.IsDigit |> Seq.toArray |> String
    let ehSpOuMg =
        apenasDigitos.Length >= 11
        && (apenasDigitos.Substring(9, 2) = "01" || apenasDigitos.Substring(9, 2) = "02")
    let limite = if ehSpOuMg then 13 else 12
    if apenasDigitos.Length > limite then apenasDigitos.Substring(0, limite) else apenasDigitos

/// Remove os símbolos de formatação (espaço e ponto; mantém o restante).
let RemoveSymbols (value: string) : string =
    if isNull value then "" else value.Replace(" ", "").Replace(".", "")

/// Dados que os dígitos de um título de eleitor informam.
type VoterIdInfo =
    { SequentialNumber: string
      FederativeUnion: string
      StateCode: string option
      CheckDigits: string }

/// Estados na ordem do código do TSE: 01 é SP, 27 é TO; 28 é o exterior.
let private estadosPorCodigoTse =
    [ "SP"; "MG"; "RJ"; "RS"; "BA"; "PR"; "CE"; "PE"; "SC"; "GO"; "MA"; "PB"; "PA"; "ES"
      "PI"; "RN"; "AL"; "MT"; "MS"; "DF"; "SE"; "AM"; "RO"; "AC"; "AP"; "RR"; "TO" ]

/// Extrai os campos de um título de eleitor: o número sequencial, o código do
/// TSE para a unidade da federação, a sigla do estado (None para o código 28,
/// de títulos emitidos no exterior) e os dígitos verificadores.
///
/// Os zeros à esquerda do número sequencial podem ser omitidos. Devolve None
/// quando o título é inválido.
///
/// Examples:
///     (GetInfo "1023 8501 06 71").Value.StateCode = Some "PR"
let GetInfo (value: string) : VoterIdInfo option =
    let s = @"[\s.\-/]*"
    let padrao = $@"\A{s}(?:(?:[0-9]{{1,4}}{s})?[0-9]{{4}}|[0-9]{{1,3}}){s}[0-9]{{2}}{s}[0-9]{{2}}{s}\z"
    if isNull value || not (System.Text.RegularExpressions.Regex.IsMatch(value, padrao)) then
        None
    else
        let titulo = (value |> String.filter Char.IsAsciiDigit).PadLeft(12, '0')
        if not (isValid titulo) then
            None
        else
            let unidade = titulo.Substring(8, 2)
            Some
                { SequentialNumber = titulo.Substring(0, 8)
                  FederativeUnion = unidade
                  StateCode = estadosPorCodigoTse |> List.tryItem (int unidade - 1)
                  CheckDigits = titulo.Substring(10) }
