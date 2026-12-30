module BrazilianUtils.Tests.DataGeneratorTests

open System
open System.IO
open System.Text.Json.Nodes
open BrazilianUtils.DataGenerator
open BrazilianUtils.DataGenerator.Common
open Xunit

let private hoje = DateOnly(2026, 9, 29)

let private emTexto (itens: JsonObject list) =
    itens |> List.map (fun item -> String.Join("|", item |> Seq.map (fun campo -> campo.Value.ToString())))

let private tabela (itens: (string * string) list) : Tabela =
    { Arquivo = "teste.json"
      Fontes = [ "https://example.com" ]
      Nota = "Teste."
      Minimo = 1
      Extras = []
      Itens = itens |> List.map (fun (codigo, nome) -> criarItem [ "code", codigo; "name", nome ]) }

let private deveFalhar (executar: unit -> 'a) =
    Assert.ThrowsAny<exn>(fun () -> executar () |> ignore) |> ignore

let private comPasta (testar: string -> unit) =
    let pasta = Directory.CreateTempSubdirectory "brazilian-utils-"
    try testar pasta.FullName finally pasta.Delete true

[<Fact>]
let shouldReadCsv () =
    let linhas = lerCsv ';' "a;\"b;\"\"c\"\"\nd\"\r\n\r\ne;f"
    Assert.Equal<string list list>([ [ "a"; "b;\"c\"\nd" ]; [ "e"; "f" ] ], linhas)
    deveFalhar (fun () -> lerCsv ';' "a;\"b")

[<Fact>]
let shouldWriteTableOnlyWhenDataChanges () =
    comPasta (fun pasta ->
        let arquivo = Path.Combine(pasta, "teste.json")
        gravar pasta hoje (tabela [ "2", "é"; "1", "a" ]) |> ignore
        let primeiro = File.ReadAllText arquivo
        Assert.Equal(
            """{"source":"https://example.com","fetchedAt":"2026-09-29","coverage":"full","note":"Teste.","count":2,"data":[{"code":"1","name":"a"},{"code":"2","name":"é"}]}""",
            primeiro
        )
        let resumo = gravar pasta (hoje.AddDays 1) (tabela [ "1", "a"; "2", "é" ])
        Assert.Contains("sem mudança", resumo)
        Assert.Equal(primeiro, File.ReadAllText arquivo)
        let resumo = gravar pasta (hoje.AddDays 1) (tabela [ "1", "a"; "3", "c" ])
        Assert.Contains("1 novos, 1 removidos", resumo)
        Assert.Contains("2026-09-30", File.ReadAllText arquivo))

[<Fact>]
let shouldNotWriteIncompleteOrRepeatedTable () =
    comPasta (fun pasta ->
        gravar pasta hoje (tabela [ "1", "a" ]) |> ignore
        let antes = File.ReadAllText(Path.Combine(pasta, "teste.json"))
        for itens in [ []; [ "1", "a"; "1", "b" ] ] do
            deveFalhar (fun () -> gravar pasta hoje (tabela itens))
        Assert.Equal(antes, File.ReadAllText(Path.Combine(pasta, "teste.json")))
        Assert.Equal(1, (Directory.GetFiles pasta).Length))

[<Fact>]
let shouldOnlyAddCodes () =
    let atuais = (tabela [ "1", "antigo"; "2", "saiu da fonte" ]).Itens
    let daFonte = (tabela [ "1", "outro nome"; "3", "novo" ]).Itens
    Assert.Equal<string list>([ "1|antigo"; "2|saiu da fonte"; "3|novo" ], emTexto (acrescentar atuais daFonte))

[<Fact>]
let shouldReadBanks () =
    let cabecalho = "ISPB,Nome_Reduzido,Número_Código,Participa_da_Compe,Acesso_Principal,Nome_Extenso,Início_da_Operação\r\n"
    let itens =
        Bank.ler (
            cabecalho
            + "00000000,BCO DO BRASIL S.A.,001,Sim,RSFN,Banco do Brasil S.A.,22/04/2002\r\n"
            + "00038121,Selic,n/a,Não,RSFN,Banco Central do Brasil - Selic,22/04/2002\r\n"
            + "00000208,BRB,70,Sim,RSFN,\"BRB, BANCO DE BRASILIA S.A. \",22/04/2002\r\n"
        )
    Assert.Equal<string list>([ "001|00000000|Banco do Brasil S.A."; "070|00000208|BRB, BANCO DE BRASILIA S.A." ], emTexto itens)
    deveFalhar (fun () -> Bank.ler "<html></html>")
    deveFalhar (fun () -> Bank.ler (cabecalho + "123,X,001,Sim,RSFN,X,"))
    // Poucos bancos: a fonte está incompleta.
    deveFalhar (fun () -> serializar hoje (Bank.montar cabecalho))

[<Fact>]
let shouldReadCbo () =
    let itens = Cbo.ler "CODIGO;TITULO\r\n010105;Oficial general da aeronáutica\r\n212405;Analista; de sistemas\r\n"
    Assert.Equal<string list>([ "010105|Oficial general da aeronáutica"; "212405|Analista; de sistemas" ], emTexto itens)
    deveFalhar (fun () -> Cbo.ler "COD;TITULO\n010105;X")
    deveFalhar (fun () -> Cbo.ler "CODIGO;TITULO\n0101;X")

[<Fact>]
let shouldReadNcm () =
    let item codigo descricao inicio fim =
        sprintf """{"Codigo":"%s","Descricao":"%s","Data_Inicio":"%s","Data_Fim":"%s"}""" codigo descricao inicio fim
    let json itens = sprintf """{"Nomenclaturas":[%s]}""" (String.Join(",", (itens: string list)))
    let itens =
        Ncm.ler hoje (
            json
                [ item "01" "Animais vivos." "01/04/2022" "31/12/9999"
                  item "0101.21.00" "-- Reprodutores de <i>raça pura</i>" "01/04/2022" "31/12/9999"
                  item "8518.10.20" "Vence hoje" "01/04/2022" "29/09/2026"
                  item "8518.10.30" "Venceu ontem" "01/04/2022" "28/09/2026"
                  item "8518.10.40" "Começa amanhã" "30/09/2026" "31/12/9999" ]
        )
    Assert.Equal<string list>([ "01012100|Reprodutores de raça pura"; "85181020|Vence hoje" ], emTexto itens)
    deveFalhar (fun () -> Ncm.ler hoje (json [ item "0101.21.00" "X" "31/02/2022" "31/12/9999" ]))

/// O arquivo da CBO fica no repositório, então o gerador roda por inteiro.
[<Fact>]
let shouldGenerateTheCurrentCbo () =
    let gerada = Cbo.gerar ()
    let atual = lerItensAtuais pastaDeDados.Value "cbo.json"
    Assert.Equal<string list>(emTexto atual, emTexto (gerada.Itens |> List.sortBy obterCodigo))

[<Fact>]
let shouldFillMissingNcmDescription () =
    let codigos = [ for i in 0..9999 -> sprintf "%04d.10.00" i ]
    let json =
        codigos
        |> List.map (sprintf """{"Codigo":"%s","Descricao":"da fonte","Data_Inicio":"01/04/2022","Data_Fim":"31/12/9999"}""")
        |> String.concat ","
        |> sprintf """{"Nomenclaturas":[%s]}"""
    let atuais =
        [ criarItem [ "code", "00001000"; "description", "atual" ]
          criarItem [ "code", "00011000" ]
          criarItem [ "code", "99999999" ] ]
    let itens = (Ncm.montar hoje atuais json).Itens |> List.map (fun item -> obterCodigo item, item) |> Map.ofList
    Assert.Equal(10001, itens.Count)
    Assert.Equal("atual", itens.["00001000"].["description"].GetValue<string>())
    Assert.Equal("da fonte", itens.["00011000"].["description"].GetValue<string>())
    Assert.False(itens.["99999999"].ContainsKey "description")

[<Fact>]
let shouldReadMunicipalityAreaCodes () =
    let cabecalho =
        "CO_MUNICIPIO;SG_UF;NO_UF;NO_MUNICIPIO;CN;DT_INICIO_VIGENCIA;DT_FIM_VIGENCIA;DE_ALTERACAO_REGULAMENTAR;VIGENTE\n"
    let csv =
        cabecalho
        + "1100015;RO;Rondônia;\"Alta Floresta D'Oeste\";69;01/01/2000;;;Sim\n"
        + "3550308;SP;São Paulo;São Paulo;11;01/01/2000;;;Sim\n"
        + "3550308;SP;São Paulo;São Paulo;12;01/01/1990;31/12/1999;;Não\n"
    Assert.Equal<string list>([ "1100015|69"; "3550308|11" ], emTexto (AreaCode.ler csv))
    deveFalhar (fun () -> AreaCode.ler "CO_MUNICIPIO;SG_UF\n1100015;RO")
    deveFalhar (fun () -> AreaCode.ler (cabecalho + "1100015;RO;Rondônia;X;60;;;;Sim"))
    // Um município a mais ou a menos que a tabela de municípios.
    deveFalhar (fun () -> AreaCode.montar (Set.ofList [ "1100015" ]) csv)

[<Fact>]
let shouldReadFileInsideZip () =
    use memoria = new MemoryStream()
    using (new System.IO.Compression.ZipArchive(memoria, System.IO.Compression.ZipArchiveMode.Create, true)) (fun zip ->
        use escritor = new StreamWriter((zip.CreateEntry "a.csv").Open())
        escritor.Write "conteúdo")
    Assert.Equal("conteúdo", lerUtf8 (lerArquivoDoZip "a.csv" (memoria.ToArray())))
    deveFalhar (fun () -> lerArquivoDoZip "b.csv" (memoria.ToArray()))

[<Fact>]
let shouldKeepLastRowOfRepeatedCode () =
    let itens = (tabela [ "1", "primeira"; "2", "b"; "1", "última" ]).Itens
    Assert.Equal<string list>([ "2|b"; "1|última" ], emTexto (manterUltimo itens))
