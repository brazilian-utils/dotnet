module BrazilianUtils.Vin

open System

/// Transliteração de um caractere do VIN para seu valor numérico (regra
/// norte-americana). `I`, `O` e `Q` não são permitidos.
let private valorCaractere (c: char) : int option =
    match Char.ToUpper c with
    | d when d >= '0' && d <= '9' -> Some (int d - int '0')
    | 'A' -> Some 1
    | 'B' -> Some 2
    | 'C' -> Some 3
    | 'D' -> Some 4
    | 'E' -> Some 5
    | 'F' -> Some 6
    | 'G' -> Some 7
    | 'H' -> Some 8
    | 'J' -> Some 1
    | 'K' -> Some 2
    | 'L' -> Some 3
    | 'M' -> Some 4
    | 'N' -> Some 5
    | 'P' -> Some 7
    | 'R' -> Some 9
    | 'S' -> Some 2
    | 'T' -> Some 3
    | 'U' -> Some 4
    | 'V' -> Some 5
    | 'W' -> Some 6
    | 'X' -> Some 7
    | 'Y' -> Some 8
    | 'Z' -> Some 9
    | _ -> None

let private pesos = [| 8; 7; 6; 5; 4; 3; 2; 10; 0; 9; 8; 7; 6; 5; 4; 3; 2 |]

/// Verifica se um chassi (VIN) é válido: 17 letras e dígitos, sem I, O e Q.
/// `checkDigit` exige também o dígito verificador da 9ª posição, que só é
/// obrigatório na América do Norte, e um ano-modelo existente na 10ª.
///
/// Examples:
///     IsValidWithOptions "9BWZZZ377VT004251" None = true
///     IsValidWithOptions "9BWZZZ377VT004251" (Some true) = false
let IsValidWithOptions (value: string) (checkDigit: bool option) : bool =
    let texto = if isNull value then "" else value.Trim()
    let vin = texto.ToUpperInvariant()
    let valores = vin |> Seq.map valorCaractere |> Seq.toArray
    if vin.Length <> 17 || not (Seq.forall Char.IsAscii texto) || valores |> Array.exists Option.isNone || vin |> Seq.forall ((=) vin.[0]) then
        false
    elif checkDigit <> Some true then
        true
    else
        let resto = Array.fold2 (fun soma valor peso -> soma + Option.get valor * peso) 0 valores pesos % 11
        not ("UZ0".Contains vin.[9]) && vin.[8] = (if resto = 10 then 'X' else char (int '0' + resto))

/// Verifica se um chassi (VIN) é válido: 17 letras e dígitos, sem I, O e Q, e nem
/// todos iguais. Não confere o dígito verificador, que as regras brasileiras não
/// exigem (use `IsValidWithOptions`).
let IsValid (value: string) : bool = IsValidWithOptions value None
