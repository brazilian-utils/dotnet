module BrazilianUtils.BankAccount

open System
open Helpers

/// Parâmetros para a validação de uma conta bancária brasileira.
type IsValidBankAccountParams =
    { BankCode: string
      Agency: string
      Account: string
      Digit: string }

/// Bancos que não publicam a regra do dígito verificador: basta um dígito.
let private bancosSemRegraPublicada =
    set [ "077"; "085"; "102"; "136"; "197"; "208"; "212"; "290"; "318"; "323"; "336"; "380"; "403"; "623"; "655"; "707"
          "748"; "756" ]

// Tabelas padrão do algoritmo de Verhoeff (checksum de base 10 que detecta
// todas as trocas de dígito adjacente e a maioria das transposições).
let private tabelaD =
    [| [| 0;1;2;3;4;5;6;7;8;9 |]
       [| 1;2;3;4;0;6;7;8;9;5 |]
       [| 2;3;4;0;1;7;8;9;5;6 |]
       [| 3;4;0;1;2;8;9;5;6;7 |]
       [| 4;0;1;2;3;9;5;6;7;8 |]
       [| 5;9;8;7;6;0;4;3;2;1 |]
       [| 6;5;9;8;7;1;0;4;3;2 |]
       [| 7;6;5;9;8;2;1;0;4;3 |]
       [| 8;7;6;5;9;3;2;1;0;4 |]
       [| 9;8;7;6;5;4;3;2;1;0 |] |]

let private tabelaP =
    [| [| 0;1;2;3;4;5;6;7;8;9 |]
       [| 1;5;7;6;2;8;3;0;9;4 |]
       [| 5;8;0;3;7;9;6;1;4;2 |]
       [| 8;9;1;6;0;4;3;5;2;7 |]
       [| 9;4;5;3;1;2;6;8;7;0 |]
       [| 4;2;8;6;5;7;3;9;0;1 |]
       [| 2;7;9;3;8;0;6;4;1;5 |]
       [| 7;0;4;6;9;1;3;2;5;8 |] |]

/// Dígito que completa o número no algoritmo de Verhoeff.
let private digitoVerhoeff (numero: string) : int =
    let soma =
        numero
        |> Seq.rev
        |> Seq.indexed
        |> Seq.fold (fun soma (i, c) -> tabelaD.[soma].[tabelaP.[(i + 1) % 8].[int c - int '0']]) 0
    tabelaD.[soma] |> Array.findIndex ((=) 0)

/// Soma dos dígitos multiplicados pelos pesos, um a um.
let private somarComPesos (pesos: int list) (numero: string) : int =
    pesos |> List.mapi (fun i peso -> (int numero.[i] - int '0') * peso) |> List.sum

let private modulo10 (numero: string) : int =
    let soma =
        numero
        |> Seq.rev
        |> Seq.mapi (fun i c -> (int c - int '0') * (2 - i % 2))
        |> Seq.sumBy (fun produto -> produto / 10 + produto % 10)
    (10 - soma % 10) % 10

/// Onze menos o resto (0 quando o resto é 0), com os pesos de 2 a `maiorPeso` da
/// direita para a esquerda. O resultado pode ser 10.
let private modulo11 (maiorPeso: int) (numero: string) : int =
    let pesos = [ for i in numero.Length - 1 .. -1 .. 0 -> 2 + i % (maiorPeso - 1) ]
    (11 - somarComPesos pesos numero % 11) % 11

/// Escreve um dígito verificador, com outro texto no lugar de 10.
let private escrever (noLugarDe10: string) (digito: int) : string =
    if digito = 10 then noLugarDe10 else string digito

/// Regra de um banco: tamanhos aceitos da agência e da conta e os dígitos
/// verificadores possíveis para elas.
type private Regra =
    { Agencia: int * int
      Conta: int * int
      Digitos: string -> string -> string list }

let private santander agencia conta =
    let numero: string = agencia + "00" + conta
    let soma =
        [ 9; 7; 3; 1; 0; 0; 9; 7; 1; 3; 1; 9; 7; 3 ]
        |> List.mapi (fun i peso -> (int numero.[i] - int '0') * peso % 10)
        |> List.sum
    [ string ((10 - soma % 10) % 10) ]

let private banrisul _ conta =
    match somarComPesos [ 3; 2; 4; 7; 6; 5; 4; 3; 2 ] conta % 11 with
    | 0 -> [ "0" ]
    | 1 -> [ "6" ]
    | resto -> [ string (11 - resto) ]

/// Uma conta de 12 dígitos (com a operação) pode ter o dígito calculado com ou
/// sem a agência.
let private caixa agencia (conta: string) =
    let calcular = modulo11 9 >> escrever "0"
    if conta.Length = 12 then [ calcular conta; calcular (agencia + conta) ] else [ calcular (agencia + conta) ]

let private nubank _ (conta: string) =
    let semZeros = conta.TrimStart '0'
    [ string (digitoVerhoeff (if semZeros = "" then "0" else semZeros)) ]

let private hsbc agencia conta =
    [ somarComPesos [ 8; 9; 2; 3; 4; 5; 6; 7; 8; 9 ] (agencia + conta) % 11 |> escrever "0" ]

let private citibank _ conta =
    [ (11 - somarComPesos [ 11; 10; 9; 8; 7; 6; 5; 4; 3; 2 ] conta % 11) % 11 |> escrever "0" ]

let private regras =
    Map.ofList
        [ "001", { Agencia = 4, 5; Conta = 8, 10; Digitos = fun _ conta -> [ modulo11 9 conta |> escrever "X" ] }
          "033", { Agencia = 4, 4; Conta = 8, 8; Digitos = santander }
          "041", { Agencia = 4, 4; Conta = 9, 9; Digitos = banrisul }
          "104", { Agencia = 4, 4; Conta = 11, 12; Digitos = caixa }
          "237", { Agencia = 4, 4; Conta = 7, 7; Digitos = fun _ conta -> [ modulo11 7 conta |> escrever "P" ] }
          "260", { Agencia = 4, 4; Conta = 5, 13; Digitos = nubank }
          "341", { Agencia = 4, 4; Conta = 5, 5; Digitos = fun agencia conta -> [ string (modulo10 (agencia + conta)) ] }
          "399", { Agencia = 4, 4; Conta = 6, 6; Digitos = hsbc }
          "745", { Agencia = 4, 4; Conta = 10, 10; Digitos = citibank } ]

/// Bancos sem regra conhecida: módulo 10 ou 11 da conta, ou os dois em seguida
/// quando são 2 dígitos.
let private digitosGenericos (conta: string) (quantidade: int) : string list =
    let primeiro = modulo10 conta
    if quantidade = 2 then
        [ string primeiro + escrever "0" (modulo11 9 (conta + string primeiro)) ]
    else
        // No módulo 11 dos boletos, 0 e 10 viram 1.
        match modulo11 9 conta with
        | 0 -> [ string primeiro; "0"; "1" ]
        | 10 -> [ string primeiro; "1" ]
        | outro -> [ string primeiro; string outro ]

/// Valida uma conta bancária pelo banco, a agência, a conta e o dígito
/// verificador. A formatação é ignorada.
///
/// - O banco precisa ter código COMPE (o mesmo de `Bank.GetByCode`).
/// - Banco do Brasil, Santander, Banrisul, Caixa, Bradesco, Nubank, Itaú, HSBC e
///   Citibank usam a regra que publicam, com o tamanho de agência e conta dela.
///   O dígito pode ser `X` no Banco do Brasil e `P` no Bradesco.
/// - Bancos que não publicam a regra: basta o dígito ser um número.
/// - Os outros: módulo 10 ou módulo 11 da conta, ou os dois em seguida quando são
///   2 dígitos.
///
/// Não consulta se a conta existe.
let IsValid (parametros: IsValidBankAccountParams) : bool =
    let codigo = apenasDigitos (lerCodigo parametros.BankCode)
    let agencia = apenasDigitos (lerCodigo parametros.Agency)
    let conta = apenasDigitos (lerCodigo parametros.Account)
    let digito =
        (lerCodigo parametros.Digit).ToUpperInvariant()
        |> String.filter (fun c -> Char.IsAsciiDigit c || c = 'P' || c = 'X')
    let cabe (minimo, maximo) (texto: string) = texto.Length >= minimo && texto.Length <= maximo

    if not (Bank.codigosCompe.Value.Contains codigo && cabe (1, 5) agencia && cabe (1, 13) conta && cabe (1, 2) digito) then
        false
    else
        match Map.tryFind codigo regras with
        | Some regra ->
            cabe regra.Agencia agencia
            && cabe regra.Conta conta
            && List.contains digito (regra.Digitos agencia conta)
        | None when bancosSemRegraPublicada.Contains codigo -> digito.Length = 1 && Char.IsAsciiDigit digito.[0]
        | None -> List.contains digito (digitosGenericos conta digito.Length)
