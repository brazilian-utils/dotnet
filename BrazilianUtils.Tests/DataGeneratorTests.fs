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

/// Monta um `.xlsx` com o nome e o XML das linhas de cada planilha.
let private criarXlsx (textos: string list) (planilhas: (string * string) list) : byte[] =
    use memoria = new MemoryStream()
    using (new System.IO.Compression.ZipArchive(memoria, System.IO.Compression.ZipArchiveMode.Create, true)) (fun zip ->
        let gravar (caminho: string) (xml: string) =
            use escritor = new StreamWriter((zip.CreateEntry caminho).Open())
            escritor.Write xml
        let ns = "xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\""
        let juntar (criar: int -> string * string -> string) = planilhas |> List.mapi criar |> String.concat ""
        juntar (fun i (nome, _) -> sprintf "<sheet name=\"%s\" sheetId=\"%d\" r:id=\"rId%d\"/>" nome (i + 1) i)
        |> sprintf
            "<workbook %s xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><sheets>%s</sheets></workbook>"
            ns
        |> gravar "xl/workbook.xml"
        juntar (fun i _ -> sprintf "<Relationship Id=\"rId%d\" Target=\"worksheets/sheet%d.xml\"/>" i i)
        |> sprintf "<Relationships>%s</Relationships>"
        |> gravar "xl/_rels/workbook.xml.rels"
        planilhas
        |> List.iteri (fun i (_, linhas) ->
            gravar
                (sprintf "xl/worksheets/sheet%d.xml" i)
                (sprintf "<worksheet %s><sheetData>%s</sheetData></worksheet>" ns linhas))
        if not textos.IsEmpty then
            textos
            |> List.map (sprintf "<si>%s</si>")
            |> String.concat ""
            |> sprintf "<sst %s>%s</sst>" ns
            |> gravar "xl/sharedStrings.xml")
    memoria.ToArray()

/// XML de uma linha com os textos nas próprias células, a partir da coluna A.
let private criarLinha (numero: int) (celulas: string list) : string =
    celulas
    |> List.mapi (fun i texto ->
        sprintf "<c r=\"%c%d\" t=\"inlineStr\"><is><t>%s</t></is></c>" (char (int 'A' + i)) numero texto)
    |> String.concat ""
    |> sprintf "<row r=\"%d\">%s</row>" numero

let private criarLinhas (linhas: string list list) : string =
    linhas |> List.mapi (fun i linha -> criarLinha (i + 1) linha) |> String.concat ""

[<Fact>]
let shouldReadXlsx () =
    let xlsx =
        criarXlsx
            [ "<t>simples</t>"; "<r><t>com </t></r><r><t>formato</t></r><rPh><t>fonética</t></rPh>" ]
            [ "Vazia", ""
              "Dados &amp; textos",
              "<row r=\"2\"><c r=\"A2\" t=\"s\"><v>1</v></c><c r=\"C2\"><v>45</v></c><c r=\"AA2\" t=\"s\"><v>0</v></c></row>" ]
    match Xlsx.ler xlsx with
    | [ "Vazia", []; "Dados & textos", [ []; linha ] ] ->
        Assert.Equal(27, linha.Length)
        Assert.Equal<string list>([ "com formato"; ""; "45" ], List.truncate 3 linha)
        Assert.Equal("simples", linha.[26])
    | planilhas -> failwithf "Planilhas inesperadas: %A" planilhas
    deveFalhar (fun () -> Xlsx.ler [| 1uy; 2uy |])

/// Um texto do convênio com os Anexos I a XXVI: o II com as linhas dadas e um
/// item em cada um dos outros.
let private criarConvenio (segmentos: string) (linhas: string) : string =
    let romanos =
        [ "III"; "IV"; "V"; "VI"; "VII"; "VIII"; "IX"; "X"; "XI"; "XII"; "XIII"; "XIV"; "XV"; "XVI"; "XVII"; "XVIII"
          "XIX"; "XX"; "XXI"; "XXII"; "XXIII"; "XXIV"; "XXV"; "XXVI" ]
    let anexo = sprintf "<p class=\"A6-1Subtitulo\">ANEXO %s</p><table>%s</table>"
    let outros =
        romanos
        |> List.mapi (fun i numero ->
            anexo numero (sprintf "<tr><td>1.0</td><td>%02d.001.00</td><td>1</td><td>Item</td></tr>" (i + 2)))
    let demais =
        [ for i in 2..25 -> sprintf "<tr><td>%02d</td><td>Segmento %d</td><td>%02d</td></tr>" i i i ] |> String.concat ""
    anexo "I" (segmentos + demais) + anexo "II" linhas + String.concat "" outros

[<Fact>]
let shouldReadCest () =
    let segmentos =
        "<tr><td>ITEM</td><td>NOME</td><td>CÓDIGO</td></tr>"
        + "<tr><td>01</td><td>Auto<!-- <b>x</b> -->pe&ccedil;as</td><td>01</td></tr>"
        + "<tr><td class=\"A9-1verde\">01</td><td>Nome anterior</td><td>01</td></tr>"
    let linhas =
        [ "<tr><td>1.0</td><td><p>01.001.00</p></td><td>3815.12.10</td><td>Catalisadores  de\n<b>milho verde</b>; .</td></tr>"
          "<tr><td class=\"A9-2verde\">1.0</td><td>01.001.00</td><td>1</td><td>Superada pela cor</td></tr>"
          "<tr><td class=\"A9Remissao\">Redação anterior dada ao item 1.0, efeitos até 31.12.17.</td></tr>"
          "<tr><td>1.0</td><td>01.001.00</td><td>1</td><td>Superada pela nota</td></tr>"
          "<tr><td class=\"A9Remissao\">Nova redação, efeitos a partir de 1º.01.18.</td></tr>"
          "<tr><td>2.0</td><td>01.002.00</td><td>1</td><td>Nova</td></tr>"
          "<tr><td>3.0</td><td>01.003.00</td><td>1</td><td>REVOGADO</td></tr>" ]
        |> String.concat "\n"
    let ler = criarConvenio segmentos >> Cest.ler hoje >> emTexto
    let itens = ler linhas
    Assert.Equal<string list>(
        [ "0100100|Catalisadores de milho verde|Autopeças"; "0100200|Nova|Autopeças"; "0200100|Item|Segmento 2" ],
        List.truncate 3 itens
    )
    Assert.Equal(26, itens.Length)
    // Redação que ainda não vale, segmentos misturados, sem descrição e anexo ausente.
    deveFalhar (fun () -> ler (linhas + "<tr><td class=\"A9Remissao\">Nova redação, efeitos a partir de 30.09.26.</td></tr>"))
    Assert.Equal(26, (ler (linhas + "<tr><td class=\"A9Remissao\">Nova redação, efeitos a partir de 29.09.26.</td></tr>")).Length)
    deveFalhar (fun () -> ler (linhas + "<tr><td>4.0</td><td>02.004.00</td><td>1</td><td>X</td></tr>"))
    deveFalhar (fun () -> ler (linhas + "<tr><td>4.0</td><td>01.004.00</td><td>1</td><td>.</td></tr>"))
    deveFalhar (fun () -> Cest.ler hoje "<html></html>")

[<Fact>]
let shouldReadNbs () =
    let cabecalho = "NBS 2.0;DESCRIÇÃO\r\n"
    let itens =
        Nbs.ler (
            cabecalho
            + "1.01;Serviços de construção\r\n"
            + "1.0101.1;Subposição\r\n"
            + "1.0101.11.00;\"Edificações \"\"residenciais\"\"\nde um pavimento\"\r\n"
            + "1.0101.12.00;Um; dois\r\n"
        )
    Assert.Equal<string list>([ "101011100|Edificações \"residenciais\" de um pavimento"; "101011200|Um; dois" ], emTexto itens)
    deveFalhar (fun () -> Nbs.ler "NBS 3.0;DESCRIÇÃO\r\n1.0101.11.00;X")

[<Fact>]
let shouldReadServiceItems () =
    let cabecalho = [ "CÓDIGO DE TRIBUTAÇÃO NACIONAL"; "ITEM"; "SUBITEM"; "DESDOBRO NACIONAL"; "DESCRIÇÃO" ]
    let linhas =
        [ [ "010000"; "1"; "0"; "0"; "Serviços de informática" ]
          [ "010100"; "1"; "1"; "0"; " Análise  de sistemas. " ]
          [ "010101"; "1"; "1"; "1"; "Desdobramento" ]
          [ "400100"; "40"; "01"; "0"; "Obras de arte" ]
          [ "990100"; "99"; "1"; "0"; "Fora da lei" ]
          [ "010200"; "1"; "2"; "0"; "" ]
          [] ]
    Assert.Equal<string list>([ "0101|Análise de sistemas."; "4001|Obras de arte" ], emTexto (ServiceItem.ler (cabecalho :: linhas)))
    deveFalhar (fun () -> ServiceItem.ler linhas)
    let xlsx = criarXlsx [] [ "Capa", ""; "LISTA.SERV.NAC.", criarLinhas (cabecalho :: linhas) ]
    Assert.Equal(2, (ServiceItem.montar xlsx).Itens.Length)
    deveFalhar (fun () -> ServiceItem.montar (criarXlsx [] [ "Capa", "" ]))

[<Fact>]
let shouldFindServiceItemsWorkbook () =
    let anexo nome = @"{""url"":""https:\u002F\u002Fwww.gov.br\u002Fnfse\u002Fdocs\u002F" + nome + @"""}"
    let html =
        anexo "a.pdf"
        + anexo "anexo_b-nbs2-lista_servico_nacional-snnfse-v1-01-20260122.xlsx"
        + anexo "anexo-b-nbs2-lista-servico-nacional-snnfse-v1.02-20260601.xlsx"
        + anexo "anexo-b-nbs2-lista-servico-nacional-snnfse-v1.01-20260122.xlsx"
    Assert.Equal(
        "https://www.gov.br/nfse/docs/anexo-b-nbs2-lista-servico-nacional-snnfse-v1.02-20260601.xlsx/@@download/file",
        ServiceItem.lerEndereco html
    )
    deveFalhar (fun () -> ServiceItem.lerEndereco "<a href=\"/nfse/a.pdf\"></a>")

[<Fact>]
let shouldFindNewestClassTribWorkbook () =
    let link conteudo titulo = sprintf "<a href=\"exibirArquivo.aspx?conteudo=%s\"><span>%s</span></a>\n" conteudo titulo
    let html =
        link "a=" "Tabela de Código de Classificação Tributária do IBS/CBS - Publicada em 30/12/2025"
        + link "b c=" "Tabela de Classificação  Tributária do IBS e CBS - Publicada em 23/06/2026"
        + link "d=" "Tabela de CFOP - Publicada em 01/07/2026"
    Assert.Equal(
        ("https://www.nfe.fazenda.gov.br/portal/exibirArquivo.aspx?conteudo=b+c=",
         "Tabela de Classificação Tributária do IBS e CBS - Publicada em 23/06/2026"),
        ClassTrib.lerVersaoMaisRecente html
    )
    deveFalhar (fun () -> ClassTrib.lerVersaoMaisRecente (link "d=" "Tabela de CFOP - Publicada em 01/07/2026"))

[<Fact>]
let shouldReadClassTrib () =
    let cabecalho =
        [ "CST-IBS/CBS"; "Descrição CST-IBS/CBS"; "cClassTrib"; "Nome cClassTrib"; "Descrição  cClassTrib"; "dIniVig"; "dFimVig" ]
    let ler linhas =
        let xlsx =
            criarXlsx
                []
                [ "CST", criarLinhas [ [ "CST-IBS/CBS"; "Descrição CST-IBS/CBS" ]; [ "000"; "Tributação integral" ]; [ "200"; "Alíquota reduzida" ] ]
                  "cClassTrib", criarLinhas (cabecalho :: linhas) ]
        let csts, classificacoes = ClassTrib.ler hoje xlsx
        emTexto csts, emTexto classificacoes
    // 46294 é 29/09/2026.
    let linhas =
        [ [ "000"; "Tributação integral"; "000001"; "Nome"; "Descrição"; "45658"; "" ]
          [ "200"; "Alíquota reduzida em 60%"; "200001"; "Último dia"; "D"; "45658"; "46294" ]
          [ "200"; "Alíquota zero"; "200002"; "Encerrada"; "D"; "45658"; "46293" ]
          [ "200"; "Alíquota zero"; "200003"; "Futura"; "D"; "46295"; "" ] ]
    let csts, classificacoes = ler linhas
    Assert.Equal<string list>([ "000|Tributação integral"; "200|Alíquota reduzida" ], csts)
    Assert.Equal<string list>([ "000001|Nome|Descrição"; "200001|Último dia|D" ], classificacoes)
    deveFalhar (fun () -> ler [ [ "000"; "X"; "200001"; "CST errado"; "D" ] ])
    deveFalhar (fun () -> ler [ [ "999"; "X"; "999001"; "CST que não existe"; "D" ] ])
    deveFalhar (fun () -> ler [ [ "000"; "X"; "000001"; ""; "Sem nome" ] ])
    deveFalhar (fun () -> ler [ [ "000"; "X"; "000001"; "Nome"; "D"; "01/01/2026" ] ])

[<Fact>]
let shouldReadCid10 () =
    let categorias = "CAT;CLASSIF;DESCRICAO;DESCRABREV\r\nA00;;Cólera;A00 Cólera\r\nA35;;Outros tipos de \"tétano\";X\r\n;;Sem código;X\r\n"
    let subcategorias = "SUBCAT;CLASSIF;RESTRSEXO;CAUSAOBITO;DESCRICAO\r\nA000;;;;Cólera clássica\r\nA35;;;;Outros tipos de \"tétano\"\r\n"
    Assert.Equal<(string * string) list>([ "A00", "Cólera"; "A35", "Outros tipos de \"tétano\"" ], Cid10.ler "CAT" categorias)
    let itens = emTexto (Cid10.montar categorias subcategorias).Itens
    Assert.Equal<string list>(
        [ "A00|Cólera"; "A000|Cólera clássica"; "A35|Outros tipos de \"tétano\""; "U07|Uso emergencial do U07" ],
        List.truncate 4 itens
    )
    Assert.Equal(7, itens.Length)
    deveFalhar (fun () -> Cid10.ler "SUBCAT" categorias)

let private criarRangeMessage (regras: (string * string) list) : string =
    let regras =
        regras
        |> List.map (fun (faixa, tamanho) -> sprintf "<Rule><Range>%s</Range><Length>%s</Length></Rule>" faixa tamanho)
        |> String.concat ""
    "<?xml version=\"1.0\" encoding=\"utf-8\"?><!DOCTYPE ISBNRangeMessage [<!ELEMENT ISBNRangeMessage ANY>]>"
    + "<ISBNRangeMessage><MessageDate>Sun, 27 Sep 2026</MessageDate>"
    + "<EAN.UCCPrefixes><EAN.UCC><Prefix>978</Prefix><Agency>International ISBN Agency</Agency><Rules>"
    + "<Rule><Range>0000000-5999999</Range><Length>1</Length></Rule></Rules></EAN.UCC></EAN.UCCPrefixes>"
    + "<RegistrationGroups><Group><Prefix>978-65</Prefix><Agency>Brazil &amp; X</Agency><Rules>"
    + regras
    + "</Rules></Group></RegistrationGroups></ISBNRangeMessage>"

[<Fact>]
let shouldReadIsbnRanges () =
    // De 0200000 a 1999999 a agência não cita nada, e o resto não foi atribuído.
    let tabela = Isbn.montar (criarRangeMessage [ "0000000-0199999", "2"; "2000000-2999999", "3"; "3000000-3000000", "7" ])
    Assert.Equal<string list>([ "978-65|Brazil & X|012,10,23,30000007,0" ], emTexto tabela.Itens)
    Assert.Equal("""{"978":"51,0"}""", (tabela.Extras |> List.head |> snd).ToJsonString())
    Assert.Contains("Sun, 27 Sep 2026", tabela.Nota)
    deveFalhar (fun () -> Isbn.montar (criarRangeMessage [ "0000000-1999999", "2"; "1000000-2999999", "3" ]))
    deveFalhar (fun () -> Isbn.montar (criarRangeMessage [ "0000-1999", "2" ]))
    deveFalhar (fun () -> Isbn.montar "<html></html>")
