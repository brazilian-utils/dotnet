/// Gera as tabelas de `BrazilianUtils/Data` a partir das fontes oficiais.
///
///     dotnet run --project BrazilianUtils.DataGenerator            (todas)
///     dotnet run --project BrazilianUtils.DataGenerator -- bank    (só as citadas)
module BrazilianUtils.DataGenerator.Program

open System
open Common

let private geradores : (string * (unit -> Tabela list)) list =
    [ "area-code", (fun () -> [ AreaCode.gerar () ])
      "bank", (fun () -> [ Bank.gerar () ])
      "cbo", (fun () -> [ Cbo.gerar () ])
      "cest", (fun () -> [ Cest.gerar () ])
      "cid10", (fun () -> [ Cid10.gerar () ])
      "class-trib", ClassTrib.gerar
      "isbn", (fun () -> [ Isbn.gerar () ])
      "nbs", (fun () -> [ Nbs.gerar () ])
      "ncm", (fun () -> [ Ncm.gerar () ])
      "service-item", (fun () -> [ ServiceItem.gerar () ]) ]

let private executar (nome: string, gerar: unit -> Tabela list) : bool =
    try
        let hoje = DateOnly.FromDateTime DateTime.UtcNow
        for tabela in gerar () do
            printfn "%s" (gravar pastaDeDados.Value hoje tabela)
        true
    with ex ->
        eprintfn "%s: %s" nome ex.Message
        false

[<EntryPoint>]
let main argumentos =
    let nomes = geradores |> List.map fst
    match argumentos |> Array.tryFind (fun nome -> not (List.contains nome nomes)) with
    | Some desconhecido ->
        eprintfn "Tabela desconhecida: %s. Use: %s" desconhecido (String.Join(", ", nomes))
        2
    | None ->
        let escolhidos =
            geradores |> List.filter (fun (nome, _) -> argumentos.Length = 0 || Array.contains nome argumentos)
        // Uma fonte fora do ar não impede as outras.
        if escolhidos |> List.map executar |> List.forall id then 0 else 1
