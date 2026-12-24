module BrazilianUtils.Bank

open System

type BankInfo =
    { Code: string
      Ispb: string
      Name: string }

/// Participantes do STR (Sistema de Transferência de Reservas) com código
/// COMPE, publicados pelo Banco Central do Brasil.
let internal bancos =
    [ { Code = "001"; Ispb = "00000000"; Name = "Banco do Brasil S.A." }
      { Code = "003"; Ispb = "04902979"; Name = "BANCO DA AMAZONIA S.A." }
      { Code = "004"; Ispb = "07237373"; Name = "Banco do Nordeste do Brasil S.A." }
      { Code = "007"; Ispb = "33657248"; Name = "BANCO NACIONAL DE DESENVOLVIMENTO ECONOMICO E SOCIAL" }
      { Code = "010"; Ispb = "81723108"; Name = "CREDICOAMO CREDITO RURAL COOPERATIVA" }
      { Code = "011"; Ispb = "61809182"; Name = "UBS (BRASIL) CORRETORA DE VALORES S.A." }
      { Code = "012"; Ispb = "04866275"; Name = "Banco Inbursa S.A." }
      { Code = "014"; Ispb = "09274232"; Name = "STATE STREET BRASIL S.A. - BANCO COMERCIAL" }
      { Code = "015"; Ispb = "02819125"; Name = "UBS BB CORRETORA DE CÂMBIO, TÍTULOS E VALORES MOBILIÁRIOS S.A." }
      { Code = "016"; Ispb = "04715685"; Name = "COOPERATIVA DE CRÉDITO MÚTUO DOS DESPACHANTES DE TRÂNSITO DE SANTA CATARINA E RIO GRANDE DO SUL - SICOOB CREDITRAN" }
      { Code = "017"; Ispb = "42272526"; Name = "BNY Mellon Banco S.A." }
      { Code = "018"; Ispb = "57839805"; Name = "Banco Tricury S.A." }
      { Code = "021"; Ispb = "28127603"; Name = "BANESTES S.A. BANCO DO ESTADO DO ESPIRITO SANTO" }
      { Code = "023"; Ispb = "53720128"; Name = "CONTA SIMPLES SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "024"; Ispb = "10866788"; Name = "Banco Bandepe S.A." }
      { Code = "025"; Ispb = "03323840"; Name = "Banco Alfa S.A." }
      { Code = "033"; Ispb = "90400888"; Name = "BANCO SANTANDER (BRASIL) S.A." }
      { Code = "036"; Ispb = "06271464"; Name = "Banco Bradesco BBI S.A." }
      { Code = "037"; Ispb = "04913711"; Name = "Banco do Estado do Pará S.A." }
      { Code = "040"; Ispb = "03609817"; Name = "Banco Cargill S.A." }
      { Code = "041"; Ispb = "92702067"; Name = "Banco do Estado do Rio Grande do Sul S.A." }
      { Code = "047"; Ispb = "13009717"; Name = "Banco do Estado de Sergipe S.A." }
      { Code = "060"; Ispb = "04913129"; Name = "CONFIDENCE SOCIEDADE CORRETORA DE CAMBIO S.A." }
      { Code = "063"; Ispb = "04184779"; Name = "Banco Bradescard S.A." }
      { Code = "064"; Ispb = "04332281"; Name = "GOLDMAN SACHS DO BRASIL BANCO MULTIPLO S.A." }
      { Code = "065"; Ispb = "48795256"; Name = "Banco AndBank (Brasil) S.A." }
      { Code = "066"; Ispb = "02801938"; Name = "BANCO MORGAN STANLEY S.A." }
      { Code = "069"; Ispb = "61033106"; Name = "Banco Crefisa S.A." }
      { Code = "070"; Ispb = "00000208"; Name = "BRB - BANCO DE BRASILIA S.A." }
      { Code = "074"; Ispb = "03017677"; Name = "Banco J. Safra S.A." }
      { Code = "075"; Ispb = "03532415"; Name = "BANCO ABN AMRO CLEARING S.A." }
      { Code = "076"; Ispb = "07656500"; Name = "Banco KDB do Brasil S.A." }
      { Code = "077"; Ispb = "00416968"; Name = "Banco Inter S.A." }
      { Code = "078"; Ispb = "34111187"; Name = "Haitong Banco de Investimento do Brasil S.A." }
      { Code = "079"; Ispb = "09516419"; Name = "PICPAY BANK - BANCO MÚLTIPLO S.A" }
      { Code = "080"; Ispb = "73622748"; Name = "BT CORRETORA DE CÂMBIO LTDA." }
      { Code = "081"; Ispb = "10264663"; Name = "BancoSeguro S.A." }
      { Code = "082"; Ispb = "07679404"; Name = "BANCO TOPÁZIO S.A." }
      { Code = "083"; Ispb = "10690848"; Name = "Banco da China Brasil S.A." }
      { Code = "084"; Ispb = "02398976"; Name = "SISPRIME DO BRASIL - COOPERATIVA DE CRÉDITO" }
      { Code = "085"; Ispb = "05463212"; Name = "Cooperativa Central de Crédito - Ailos" }
      { Code = "088"; Ispb = "11476673"; Name = "BANCO RANDON S.A." }
      { Code = "089"; Ispb = "62109566"; Name = "CREDISAN COOPERATIVA DE CRÉDITO" }
      { Code = "093"; Ispb = "07945233"; Name = "PÓLOCRED   SOCIEDADE DE CRÉDITO AO MICROEMPREENDEDOR E À EMPRESA DE PEQUENO PORTE LTDA." }
      { Code = "094"; Ispb = "11758741"; Name = "Banco Finaxis S.A." }
      { Code = "095"; Ispb = "11703662"; Name = "BANCO TRAVELEX S.A." }
      { Code = "096"; Ispb = "00997185"; Name = "Banco B3 S.A." }
      { Code = "097"; Ispb = "04632856"; Name = "CREDISIS - CENTRAL DE COOPERATIVAS DE CRÉDITO" }
      { Code = "099"; Ispb = "03046391"; Name = "UNIPRIME CENTRAL NACIONAL - CENTRAL NACIONAL DE COOPERATIVA DE CREDITO" }
      { Code = "100"; Ispb = "00806535"; Name = "Planner Corretora de Valores S.A." }
      { Code = "101"; Ispb = "62287735"; Name = "WARREN RENA DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS LTDA" }
      { Code = "102"; Ispb = "02332886"; Name = "XP INVESTIMENTOS CORRETORA DE CÂMBIO,TÍTULOS E VALORES MOBILIÁRIOS S/A" }
      { Code = "104"; Ispb = "00360305"; Name = "CAIXA ECONOMICA FEDERAL" }
      { Code = "105"; Ispb = "07652226"; Name = "Lecca Crédito, Financiamento e Investimento S/A" }
      { Code = "107"; Ispb = "15114366"; Name = "Banco Bocom BBM S.A." }
      { Code = "111"; Ispb = "36113876"; Name = "OLIVEIRA TRUST DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIARIOS S.A." }
      { Code = "113"; Ispb = "61723847"; Name = "NEON CORRETORA DE TÍTULOS E VALORES MOBILIÁRIOS S.A." }
      { Code = "119"; Ispb = "13720915"; Name = "Banco Western Union do Brasil S.A." }
      { Code = "120"; Ispb = "33603457"; Name = "BANCO RODOBENS S.A." }
      { Code = "121"; Ispb = "10664513"; Name = "Banco Agibank S.A." }
      { Code = "122"; Ispb = "33147315"; Name = "Banco Bradesco BERJ S.A." }
      { Code = "124"; Ispb = "15357060"; Name = "Banco Woori Bank do Brasil S.A." }
      { Code = "125"; Ispb = "45246410"; Name = "BANCO GENIAL S.A." }
      { Code = "126"; Ispb = "13220493"; Name = "BR Partners Banco de Investimento S.A." }
      { Code = "127"; Ispb = "09512542"; Name = "Codepe Corretora de Valores e Câmbio S.A." }
      { Code = "128"; Ispb = "19307785"; Name = "BRAZA BANK S.A. BANCO DE CÂMBIO" }
      { Code = "129"; Ispb = "18520834"; Name = "UBS BB BANCO DE INVESTIMENTO S.A." }
      { Code = "130"; Ispb = "09313766"; Name = "CARUANA S.A. - SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO" }
      { Code = "131"; Ispb = "61747085"; Name = "TULLETT PREBON BRASIL CORRETORA DE VALORES E CÂMBIO LTDA" }
      { Code = "132"; Ispb = "17453575"; Name = "ICBC do Brasil Banco Múltiplo S.A." }
      { Code = "133"; Ispb = "10398952"; Name = "CONFEDERAÇÃO NACIONAL DAS COOPERATIVAS CENTRAIS DE CRÉDITO E ECONOMIA FAMILIAR E SOLIDÁRIA - CRESOL CONFEDERAÇÃO" }
      { Code = "134"; Ispb = "33862244"; Name = "BGC LIQUIDEZ DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS LTDA" }
      { Code = "136"; Ispb = "00315557"; Name = "COOPERATIVA CENTRAL DE CRÉDITO UNICRED DO BRASIL - UNICRED DO BRASIL" }
      { Code = "138"; Ispb = "10853017"; Name = "GET MONEY SOCIEDADE CORRETORA DE CÂMBIO S.A." }
      { Code = "139"; Ispb = "55230916"; Name = "Intesa Sanpaolo Brasil S.A. - Banco Múltiplo" }
      { Code = "140"; Ispb = "62169875"; Name = "NU INVESTIMENTOS S.A. - CORRETORA DE TÍTULOS E VALORES MOBILIÁRIOS" }
      { Code = "141"; Ispb = "09526594"; Name = "BANCO MASTER DE INVESTIMENTO S.A. - EM LIQUIDAÇÃO EXTRAJUDICIAL" }
      { Code = "142"; Ispb = "16944141"; Name = "Broker Brasil Corretora de Câmbio Ltda." }
      { Code = "143"; Ispb = "02992317"; Name = "INTEX BANK BANCO DE CÂMBIO S.A." }
      { Code = "144"; Ispb = "13059145"; Name = "EBURY BANCO DE CÂMBIO S.A." }
      { Code = "145"; Ispb = "50579044"; Name = "LEVYCAM - CORRETORA DE CAMBIO E VALORES LTDA." }
      { Code = "146"; Ispb = "24074692"; Name = "GUITTA CORRETORA DE CAMBIO LTDA." }
      { Code = "149"; Ispb = "15581638"; Name = "Facta Financeira S.A. - Crédito Financiamento e Investimento" }
      { Code = "157"; Ispb = "09105360"; Name = "ICAP do Brasil Corretora de Títulos e Valores Mobiliários Ltda." }
      { Code = "159"; Ispb = "05442029"; Name = "Casa do Crédito S.A. Sociedade de Crédito ao Microempreendedor" }
      { Code = "173"; Ispb = "13486793"; Name = "APEX GROUP DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS S.A." }
      { Code = "174"; Ispb = "43180355"; Name = "PEFISA S.A. - CRÉDITO, FINANCIAMENTO E INVESTIMENTO" }
      { Code = "180"; Ispb = "02685483"; Name = "CM CAPITAL MARKETS CORRETORA DE CÂMBIO, TÍTULOS E VALORES MOBILIÁRIOS LTDA" }
      { Code = "183"; Ispb = "09210106"; Name = "SOCRED S.A. - SOCIEDADE DE CRÉDITO AO MICROEMPREENDEDOR E À EMPRESA DE PEQUENO PORTE" }
      { Code = "188"; Ispb = "33775974"; Name = "ATIVA INVESTIMENTOS S.A. CORRETORA DE TÍTULOS, CÂMBIO E VALORES" }
      { Code = "189"; Ispb = "07512441"; Name = "HS FINANCEIRA S/A CREDITO, FINANCIAMENTO E INVESTIMENTOS" }
      { Code = "190"; Ispb = "03973814"; Name = "SERVICOOP - COOPERATIVA DE CRÉDITO DOS SERVIDORES PÚBLICOS ESTADUAIS E MUNICIPAIS DO RIO GRANDE DO SUL" }
      { Code = "191"; Ispb = "04257795"; Name = "Nova Futura Corretora de Títulos e Valores Mobiliários Ltda." }
      { Code = "194"; Ispb = "20155248"; Name = "UNIDA DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS LTDA." }
      { Code = "195"; Ispb = "07799277"; Name = "VALOR S/A SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO" }
      { Code = "196"; Ispb = "32648370"; Name = "FAIR SOCIEDADE CORRETORA DE CÂMBIO S.A." }
      { Code = "197"; Ispb = "16501555"; Name = "STONE INSTITUIÇÃO DE PAGAMENTO S.A." }
      { Code = "208"; Ispb = "30306294"; Name = "Banco BTG Pactual S.A." }
      { Code = "212"; Ispb = "92894922"; Name = "Banco Original S.A." }
      { Code = "213"; Ispb = "54403563"; Name = "Banco Arbi S.A." }
      { Code = "217"; Ispb = "91884981"; Name = "Banco John Deere S.A." }
      { Code = "218"; Ispb = "71027866"; Name = "Banco BS2 S.A." }
      { Code = "222"; Ispb = "75647891"; Name = "BANCO CRÉDIT AGRICOLE BRASIL S.A." }
      { Code = "224"; Ispb = "58616418"; Name = "Banco Fibra S.A." }
      { Code = "233"; Ispb = "62421979"; Name = "BANCO BMG SOLUÇÕES FINANCEIRAS S.A." }
      { Code = "237"; Ispb = "60746948"; Name = "Banco Bradesco S.A." }
      { Code = "241"; Ispb = "31597552"; Name = "BANCO CLASSICO S.A." }
      { Code = "243"; Ispb = "33923798"; Name = "BANCO MASTER S/A - EM LIQUIDAÇÃO EXTRAJUDICIAL" }
      { Code = "246"; Ispb = "28195667"; Name = "Banco ABC Brasil S.A." }
      { Code = "249"; Ispb = "61182408"; Name = "Banco Investcred Unibanco S.A." }
      { Code = "250"; Ispb = "50585090"; Name = "BANCO BMG CONSIGNADO S.A." }
      { Code = "254"; Ispb = "14388334"; Name = "PARANÁ BANCO S.A." }
      { Code = "259"; Ispb = "08609934"; Name = "MONEYCORP BANCO DE CÂMBIO S.A." }
      { Code = "260"; Ispb = "18236120"; Name = "NU PAGAMENTOS S.A. - INSTITUIÇÃO DE PAGAMENTO" }
      { Code = "265"; Ispb = "33644196"; Name = "Banco Fator S.A." }
      { Code = "266"; Ispb = "33132044"; Name = "BANCO CEDULA S.A." }
      { Code = "268"; Ispb = "14511781"; Name = "BARI COMPANHIA HIPOTECÁRIA" }
      { Code = "269"; Ispb = "53518684"; Name = "BANCO HSBC S.A." }
      { Code = "271"; Ispb = "27842177"; Name = "BPY CORRETORA DE CÂMBIO, TÍTULOS E VALORES MOBILIÁRIOS S.A." }
      { Code = "272"; Ispb = "00250699"; Name = "AGK CORRETORA DE CAMBIO S.A." }
      { Code = "273"; Ispb = "08253539"; Name = "COOPERATIVA DE CREDITO SULCREDI AMPLEA" }
      { Code = "274"; Ispb = "11581339"; Name = "BMP SOCIEDADE DE CRÉDITO AO MICROEMPREENDEDOR E A EMPRESA DE PEQUENO PORTE LTDA." }
      { Code = "276"; Ispb = "11970623"; Name = "BANCO SENFF S.A." }
      { Code = "278"; Ispb = "27652684"; Name = "Genial Investimentos Corretora de Valores Mobiliários S.A." }
      { Code = "280"; Ispb = "23862762"; Name = "WILL FINANCEIRA S.A. CRÉDITO, FINANCIAMENTO E INVESTIMENTO - EM LIQUIDAÇÃO EXTRAJUDICIAL" }
      { Code = "281"; Ispb = "76461557"; Name = "Cooperativa de Crédito Rural Coopavel" }
      { Code = "283"; Ispb = "89960090"; Name = "RB INVESTIMENTOS DISTRIBUIDORA DE TITULOS E VALORES MOBILIARIOS LIMITADA" }
      { Code = "288"; Ispb = "62237649"; Name = "CAROL DISTRIBUIDORA DE TITULOS E VALORES MOBILIARIOS LTDA." }
      { Code = "289"; Ispb = "94968518"; Name = "EFX CORRETORA DE CÂMBIO LTDA." }
      { Code = "290"; Ispb = "08561701"; Name = "PAGSEGURO INTERNET INSTITUIÇÃO DE PAGAMENTO S.A." }
      { Code = "292"; Ispb = "28650236"; Name = "GALAPAGOS CAPITAL DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS S.A." }
      { Code = "293"; Ispb = "71590442"; Name = "Lastro RDV Distribuidora de Títulos e Valores Mobiliários Ltda." }
      { Code = "296"; Ispb = "04062902"; Name = "OZ CORRETORA DE CÂMBIO S.A." }
      { Code = "298"; Ispb = "17772370"; Name = "VIPS CORRETORA DE CÂMBIO S.A." }
      { Code = "299"; Ispb = "04814563"; Name = "BANCO AFINZ S.A. - BANCO MÚLTIPLO" }
      { Code = "300"; Ispb = "33042151"; Name = "Banco de la Nacion Argentina" }
      { Code = "301"; Ispb = "13370835"; Name = "DOCK INSTITUIÇÃO DE PAGAMENTO S.A." }
      { Code = "305"; Ispb = "40353377"; Name = "FOURTRADE CORRETORA DE CÂMBIO LTDA." }
      { Code = "307"; Ispb = "03751794"; Name = "Terra Investimentos Distribuidora de Títulos e Valores Mobiliários Ltda." }
      { Code = "310"; Ispb = "22610500"; Name = "VORTX DISTRIBUIDORA DE TITULOS E VALORES MOBILIARIOS LTDA." }
      { Code = "312"; Ispb = "07693858"; Name = "HSCM - SOCIEDADE DE CRÉDITO AO MICROEMPREENDEDOR E À EMPRESA DE PEQUENO PORTE LTDA." }
      { Code = "318"; Ispb = "61186680"; Name = "Banco BMG S.A." }
      { Code = "319"; Ispb = "11495073"; Name = "OM DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS LTDA" }
      { Code = "320"; Ispb = "07450604"; Name = "BANK OF CHINA (BRASIL) BANCO MÚLTIPLO S/A" }
      { Code = "321"; Ispb = "18188384"; Name = "CREFAZ SOCIEDADE DE CRÉDITO AO MICROEMPREENDEDOR E A EMPRESA DE PEQUENO PORTE S.A." }
      { Code = "322"; Ispb = "01073966"; Name = "Cooperativa de Crédito Rural de Abelardo Luz - Sulcredi/Crediluz" }
      { Code = "323"; Ispb = "10573521"; Name = "MERCADO PAGO INSTITUIÇÃO DE PAGAMENTO LTDA." }
      { Code = "324"; Ispb = "21332862"; Name = "CARTOS SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "326"; Ispb = "03311443"; Name = "MEUTUDO S.A - SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO" }
      { Code = "329"; Ispb = "32402502"; Name = "QI Sociedade de Crédito Direto S.A." }
      { Code = "330"; Ispb = "00556603"; Name = "BANCO BARI DE INVESTIMENTOS E FINANCIAMENTOS S.A." }
      { Code = "331"; Ispb = "13673855"; Name = "OSLO CAPITAL DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS S.A" }
      { Code = "332"; Ispb = "13140088"; Name = "ACESSO SOLUÇÕES DE PAGAMENTO S.A. - INSTITUIÇÃO DE PAGAMENTO" }
      { Code = "334"; Ispb = "15124464"; Name = "BANCO BESA S.A." }
      { Code = "335"; Ispb = "27098060"; Name = "Banco Digio S.A." }
      { Code = "336"; Ispb = "31872495"; Name = "Banco C6 S.A." }
      { Code = "341"; Ispb = "60701190"; Name = "ITAÚ UNIBANCO S.A." }
      { Code = "342"; Ispb = "32997490"; Name = "Creditas Sociedade de Crédito Direto S.A." }
      { Code = "348"; Ispb = "33264668"; Name = "Banco XP S.A." }
      { Code = "349"; Ispb = "27214112"; Name = "AL5 S.A. SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO" }
      { Code = "350"; Ispb = "01330387"; Name = "COOPERATIVA DE CRÉDITO POPULAR DO BRASIL - CREHNOR" }
      { Code = "352"; Ispb = "29162769"; Name = "SANTANDER CORRETORA DE TÍTULOS E VALORES MOBILIÁRIOS S.A." }
      { Code = "355"; Ispb = "34335592"; Name = "ÓTIMO SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "358"; Ispb = "09464032"; Name = "MIDWAY S.A. - SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO" }
      { Code = "359"; Ispb = "05351887"; Name = "ZEMA CRÉDITO, FINANCIAMENTO E INVESTIMENTO S/A" }
      { Code = "360"; Ispb = "02276653"; Name = "TRINUS CAPITAL DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS S.A." }
      { Code = "362"; Ispb = "01027058"; Name = "CIELO S.A. - INSTITUIÇÃO DE PAGAMENTO" }
      { Code = "363"; Ispb = "62285390"; Name = "QI CORRETORA DE TÍTULOS E VALORES MOBILIÁRIOS S.A." }
      { Code = "364"; Ispb = "09089356"; Name = "EFÍ S.A. - INSTITUIÇÃO DE PAGAMENTO" }
      { Code = "365"; Ispb = "68757681"; Name = "SIMPAUL CORRETORA DE CAMBIO E VALORES MOBILIARIOS  S.A." }
      { Code = "366"; Ispb = "61533584"; Name = "BANCO SOCIETE GENERALE BRASIL S.A." }
      { Code = "368"; Ispb = "08357240"; Name = "Banco CSF S.A." }
      { Code = "370"; Ispb = "61088183"; Name = "Banco Mizuho do Brasil S.A." }
      { Code = "373"; Ispb = "35977097"; Name = "UP.P SOCIEDADE DE EMPRÉSTIMO ENTRE PESSOAS S.A." }
      { Code = "374"; Ispb = "27351731"; Name = "REALIZE SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO S.A." }
      { Code = "376"; Ispb = "33172537"; Name = "BANCO J.P. MORGAN S.A." }
      { Code = "377"; Ispb = "17826860"; Name = "BMS SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "378"; Ispb = "01852137"; Name = "BANCO BRASILEIRO DE CRÉDITO SOCIEDADE ANÔNIMA" }
      { Code = "379"; Ispb = "01658426"; Name = "COOPERFORTE COOPERATIVA DE CRÉDITO E INVESTIMENTOS LTDA" }
      { Code = "380"; Ispb = "22896431"; Name = "PICPAY INSTITUIçãO DE PAGAMENTO S.A." }
      { Code = "381"; Ispb = "60814191"; Name = "BANCO MERCEDES-BENZ DO BRASIL S.A." }
      { Code = "382"; Ispb = "04307598"; Name = "FIDÚCIA SOCIEDADE DE CRÉDITO AO MICROEMPREENDEDOR E À EMPRESA DE PEQUENO PORTE LIMITADA." }
      { Code = "383"; Ispb = "21018182"; Name = "EBANX INSTITUICAO DE PAGAMENTOS LTDA." }
      { Code = "384"; Ispb = "11165756"; Name = "GLOBAL FINANÇAS SOCIEDADE DE CRÉDITO AO MICROEMPREENDEDOR E À EMPRESA DE PEQUENO PORTE LTDA." }
      { Code = "385"; Ispb = "03844699"; Name = "COOPERATIVA DE ECONOMIA E CREDITO MUTUO DOS TRABALHADORES PORTUARIOS DA GRANDE VITORIA - CREDESTIVA." }
      { Code = "386"; Ispb = "30680829"; Name = "NU FINANCEIRA S.A. - Sociedade de Crédito, Financiamento e Investimento" }
      { Code = "387"; Ispb = "03215790"; Name = "Banco Toyota do Brasil S.A." }
      { Code = "389"; Ispb = "17184037"; Name = "Banco Mercantil do Brasil S.A." }
      { Code = "390"; Ispb = "59274605"; Name = "BANCO GM S.A." }
      { Code = "391"; Ispb = "08240446"; Name = "COOPERATIVA DE CREDITO RURAL DE IBIAM - SULCREDI/IBIAM" }
      { Code = "393"; Ispb = "59109165"; Name = "Banco Volkswagen S.A." }
      { Code = "394"; Ispb = "07207996"; Name = "Banco Bradesco Financiamentos S.A." }
      { Code = "395"; Ispb = "08673569"; Name = "F.D'GOLD - DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS LTDA." }
      { Code = "396"; Ispb = "13884775"; Name = "MAGALUPAY INSTITUIÇÃO DE PAGAMENTO S.A." }
      { Code = "397"; Ispb = "34088029"; Name = "LISTO SOCIEDADE DE CREDITO DIRETO S.A." }
      { Code = "398"; Ispb = "31749596"; Name = "IDEAL CORRETORA DE TÍTULOS E VALORES MOBILIÁRIOS S.A." }
      { Code = "399"; Ispb = "01701201"; Name = "Kirton Bank S.A. - Banco Múltiplo" }
      { Code = "400"; Ispb = "05491616"; Name = "COOPERATIVA DE CRÉDITO, POUPANÇA E SERVIÇOS FINANCEIROS - EM LIQUIDAÇÃO EXTRAJUDICIAL" }
      { Code = "401"; Ispb = "15111975"; Name = "IUGU INSTITUIÇÃO DE PAGAMENTO S.A." }
      { Code = "402"; Ispb = "36947229"; Name = "COBUCCIO S/A - SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTOS" }
      { Code = "403"; Ispb = "37880206"; Name = "CORA SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO S.A." }
      { Code = "404"; Ispb = "37241230"; Name = "SUMUP SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO S.A." }
      { Code = "406"; Ispb = "37715993"; Name = "ACCREDITO - SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "407"; Ispb = "00329598"; Name = "SEFER INVESTIMENTOS DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS LTDA - EM LIQUIDAÇÃO EXTRAJUDICIAL" }
      { Code = "408"; Ispb = "36586946"; Name = "BONUSPAGO SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "410"; Ispb = "05684234"; Name = "PLANNER SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "411"; Ispb = "05192316"; Name = "Via Certa Financiadora S.A. - Crédito, Financiamento e Investimentos" }
      { Code = "412"; Ispb = "15173776"; Name = "SOCIAL BANK BANCO MÚLTIPLO S/A" }
      { Code = "413"; Ispb = "01858774"; Name = "BANCO BV S.A." }
      { Code = "414"; Ispb = "37526080"; Name = "LEND SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "415"; Ispb = "17157777"; Name = "BANCO NACIONAL S.A." }
      { Code = "416"; Ispb = "19324634"; Name = "LAMARA SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "418"; Ispb = "37414009"; Name = "ZIPDIN SOLUÇÕES DIGITAIS SOCIEDADE DE CRÉDITO DIRETO S/A" }
      { Code = "419"; Ispb = "38129006"; Name = "NUMBRS SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "421"; Ispb = "39343350"; Name = "LAR COOPERATIVA DE CRÉDITO - LAR CREDI" }
      { Code = "422"; Ispb = "58160789"; Name = "Banco Safra S.A." }
      { Code = "423"; Ispb = "00460065"; Name = "COLUNA S/A DISTRIBUIDORA DE TITULOS E VALORES MOBILIÁRIOS" }
      { Code = "425"; Ispb = "03881423"; Name = "SOCINAL S.A. - CRÉDITO, FINANCIAMENTO E INVESTIMENTO" }
      { Code = "426"; Ispb = "11285104"; Name = "NEON FINANCEIRA - SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO S.A" }
      { Code = "427"; Ispb = "27302181"; Name = "COOPERATIVA DE CRÉDITO DOS SERVIDORES DA UNIVERSIDADE FEDERAL DO ESPIRITO SANTO" }
      { Code = "428"; Ispb = "39664698"; Name = "CREDSYSTEM SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "430"; Ispb = "00204963"; Name = "COOPERATIVA DE CREDITO RURAL SEARA - CREDISEARA" }
      { Code = "433"; Ispb = "44077014"; Name = "BR-CAPITAL DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS S.A." }
      { Code = "435"; Ispb = "38224857"; Name = "DELFINANCE SOCIEDADE DE CREDITO DIRETO S.A." }
      { Code = "438"; Ispb = "67030395"; Name = "TRUSTEE DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS LTDA. - EM LIQUIDAÇÃO EXTRAJUDICIAL" }
      { Code = "439"; Ispb = "16695922"; Name = "ID CORRETORA DE TÍTULOS E VALORES MOBILIÁRIOS S.A." }
      { Code = "440"; Ispb = "82096447"; Name = "CREDI&GENTE - COOPERATIVA DE CRÉDITO E INVESTIMENTOS" }
      { Code = "443"; Ispb = "39416705"; Name = "OCTA SOCIEDADE DE CRÉDITO DIRETO S.A. - EM LIQUIDAÇÃO EXTRAJUDICIAL" }
      { Code = "444"; Ispb = "40654622"; Name = "TRINUS SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "445"; Ispb = "35551187"; Name = "PLANTAE S.A. - CRÉDITO, FINANCIAMENTO E INVESTIMENTO" }
      { Code = "447"; Ispb = "12392983"; Name = "MIRAE ASSET (BRASIL) CORRETORA DE CÂMBIO, TÍTULOS  E VALORES MOBILIÁRIOS LTDA." }
      { Code = "448"; Ispb = "39669186"; Name = "HEMERA DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS LTDA." }
      { Code = "449"; Ispb = "37555231"; Name = "DM SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "450"; Ispb = "13203354"; Name = "FITS INSTITUIÇÃO DE PAGAMENTO S.A." }
      { Code = "451"; Ispb = "40475846"; Name = "J17 - SOCIEDADE DE CRÉDITO DIRETO S/A" }
      { Code = "452"; Ispb = "39676772"; Name = "CREDIFIT SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "454"; Ispb = "41592532"; Name = "MÉRITO DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS LTDA." }
      { Code = "455"; Ispb = "38429045"; Name = "VIS DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS LTDA" }
      { Code = "456"; Ispb = "60498557"; Name = "Banco MUFG Brasil S.A." }
      { Code = "457"; Ispb = "39587424"; Name = "UY3 SOCIEDADE DE CRÉDITO DIRETO S/A" }
      { Code = "458"; Ispb = "07253654"; Name = "HEDGE INVESTMENTS DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS LTDA." }
      { Code = "460"; Ispb = "42047025"; Name = "UNAVANTI SOCIEDADE DE CRÉDITO DIRETO S/A" }
      { Code = "461"; Ispb = "19540550"; Name = "ASAAS GESTÃO FINANCEIRA INSTITUIÇÃO DE PAGAMENTO S.A." }
      { Code = "462"; Ispb = "39908427"; Name = "STARK SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "463"; Ispb = "40434681"; Name = "AZUMI DISTRIBUIDORA DE TíTULOS E VALORES MOBILIáRIOS LTDA." }
      { Code = "464"; Ispb = "60518222"; Name = "Banco Sumitomo Mitsui Brasileiro S.A." }
      { Code = "465"; Ispb = "40083667"; Name = "CAPITAL CONSIG SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "467"; Ispb = "33886862"; Name = "MASTER S/A CORRETORA DE CÂMBIO, TÍTULOS E VALORES MOBILIÁRIOS - EM LIQUIDAÇÃO EXTRAJUDICIAL" }
      { Code = "468"; Ispb = "04862600"; Name = "PORTOSEG S.A. - CREDITO, FINANCIAMENTO E INVESTIMENTO" }
      { Code = "469"; Ispb = "07138049"; Name = "PICPAY INVEST DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS LTDA" }
      { Code = "470"; Ispb = "18394228"; Name = "CDC SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "473"; Ispb = "33466988"; Name = "Banco Caixa Geral - Brasil S.A." }
      { Code = "475"; Ispb = "10371492"; Name = "Banco Yamaha Motor do Brasil S.A." }
      { Code = "476"; Ispb = "45860531"; Name = "IDEA MAKER INSTITUICAO DE PAGAMENTO LTDA" }
      { Code = "477"; Ispb = "33042953"; Name = "Citibank N.A." }
      { Code = "478"; Ispb = "11760553"; Name = "GAZINCRED S.A. SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO" }
      { Code = "479"; Ispb = "60394079"; Name = "Banco ItauBank S.A." }
      { Code = "481"; Ispb = "43599047"; Name = "SUPERLÓGICA SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "482"; Ispb = "42259084"; Name = "ARTTA SOCIEDADE DE CRÉDITO DIRETO S.A" }
      { Code = "484"; Ispb = "36864992"; Name = "APEX DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS S.A." }
      { Code = "487"; Ispb = "62331228"; Name = "DEUTSCHE BANK S.A. - BANCO ALEMAO" }
      { Code = "488"; Ispb = "46518205"; Name = "JPMorgan Chase Bank, National Association" }
      { Code = "495"; Ispb = "44189447"; Name = "Banco de La Provincia de Buenos Aires" }
      { Code = "496"; Ispb = "45283173"; Name = "BBVA BRASIL BANCO DE INVESTIMENTO S.A." }
      { Code = "505"; Ispb = "32062580"; Name = "BANCO UBS (BRASIL) S.A." }
      { Code = "506"; Ispb = "42066258"; Name = "RJI CORRETORA DE TITULOS E VALORES MOBILIARIOS LTDA" }
      { Code = "507"; Ispb = "37229413"; Name = "SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO EFÍ S.A." }
      { Code = "508"; Ispb = "61384004"; Name = "AVENUE SECURITIES BANCO DE INVESTIMENTO S.A." }
      { Code = "509"; Ispb = "13935893"; Name = "CELCOIN INSTITUICAO DE PAGAMENTO S.A." }
      { Code = "510"; Ispb = "39738065"; Name = "FFCRED SOCIEDADE DE CRÉDITO DIRETO S.A.." }
      { Code = "511"; Ispb = "44683140"; Name = "MAGNUM SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "512"; Ispb = "36266751"; Name = "FINVEST DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS LTDA." }
      { Code = "513"; Ispb = "44728700"; Name = "ATF SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "514"; Ispb = "73302408"; Name = "EXIM SOCIEDADE CORRETORA DE CÂMBIO LTDA" }
      { Code = "516"; Ispb = "36583700"; Name = "PLACARPAY S.A. - SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO" }
      { Code = "517"; Ispb = "03816413"; Name = "PAGUEVELOZ INSTITUIÇÃO DE PAGAMENTO LTDA." }
      { Code = "518"; Ispb = "37679449"; Name = "MERCADO CRÉDITO SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO S.A." }
      { Code = "519"; Ispb = "40768766"; Name = "LIONS TRUST DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS LTDA." }
      { Code = "520"; Ispb = "44705774"; Name = "SOMAPAY SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "521"; Ispb = "44019481"; Name = "PEAK SOCIEDADE DE EMPRÉSTIMO ENTRE PESSOAS S.A." }
      { Code = "522"; Ispb = "47593544"; Name = "RED SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "523"; Ispb = "44292580"; Name = "HR DIGITAL - SOCIEDADE DE CRÉDITO DIRETO S/A" }
      { Code = "524"; Ispb = "45854066"; Name = "WNT CAPITAL DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS S.A." }
      { Code = "525"; Ispb = "34265629"; Name = "INTERCAM CORRETORA DE CÂMBIO LTDA." }
      { Code = "526"; Ispb = "46026562"; Name = "MONETARIE SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "527"; Ispb = "44478623"; Name = "ATICCA - SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "528"; Ispb = "34829992"; Name = "CBSF DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS S.A.- EM LIQUIDAÇÃO EXTRAJUDICIAL" }
      { Code = "529"; Ispb = "17079937"; Name = "PINBANK BRASIL INSTITUIÇÃO DE PAGAMENTO S.A." }
      { Code = "530"; Ispb = "47873449"; Name = "SER FINANCE SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "531"; Ispb = "34337707"; Name = "BMP SOCIEDADE DE CRÉDITO DIRETO S.A" }
      { Code = "532"; Ispb = "45745537"; Name = "FUTURO SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "533"; Ispb = "22575466"; Name = "SRM BANK INSTITUIÇÃO DE PAGAMENTO S/A" }
      { Code = "534"; Ispb = "00714671"; Name = "EWALLY INSTITUIÇÃO DE PAGAMENTO S.A." }
      { Code = "535"; Ispb = "39519944"; Name = "OPEA SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "536"; Ispb = "20855875"; Name = "NEON PAGAMENTOS S.A. - INSTITUIÇÃO DE PAGAMENTO" }
      { Code = "537"; Ispb = "45756448"; Name = "SELECT CREDIT SOCIEDADE DE CRÉDITO AO MICROEMPREENDEDOR E À EMPRESA DE PEQUENO PORTE LTDA." }
      { Code = "538"; Ispb = "20251847"; Name = "SUDACRED SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "539"; Ispb = "00122327"; Name = "SANTINVEST S.A. - CREDITO, FINANCIAMENTO E INVESTIMENTOS" }
      { Code = "540"; Ispb = "04849745"; Name = "HBI SOCIEDADE DE CRÉDITO DIRETO S/A." }
      { Code = "541"; Ispb = "00954288"; Name = "FUNDO GARANTIDOR DE CREDITOS - FGC" }
      { Code = "542"; Ispb = "18189547"; Name = "CLOUDWALK INSTITUIÇÃO DE PAGAMENTO E SERVICOS LTDA" }
      { Code = "543"; Ispb = "92825397"; Name = "COOPERATIVA DE ECONOMIA E CRÉDITO MÚTUO DOS ELETRICITÁRIOS E DOS TRABALHADORES DAS EMPRESAS DO SETOR DE ENERGIA - COOPCRECE" }
      { Code = "544"; Ispb = "38593706"; Name = "MULTICRED SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "546"; Ispb = "30980539"; Name = "OKTO INSTITUIÇÃO DE PAGAMENTO S.A." }
      { Code = "547"; Ispb = "45331622"; Name = "BNK DIGITAL SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "548"; Ispb = "06249129"; Name = "RPW S/A SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO" }
      { Code = "550"; Ispb = "32074986"; Name = "BEETELLER INSTITUIÇÃO DE PAGAMENTO LTDA." }
      { Code = "551"; Ispb = "48967968"; Name = "VERT DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS LTDA" }
      { Code = "552"; Ispb = "32192325"; Name = "UZZIPAY INSTITUIÇÃO DE PAGAMENTO S.A." }
      { Code = "553"; Ispb = "48707451"; Name = "PERCAPITAL SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "554"; Ispb = "28811341"; Name = "BANCO STONEX S.A." }
      { Code = "555"; Ispb = "02682287"; Name = "PAN FINANCEIRA S.A. - SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTOS" }
      { Code = "556"; Ispb = "40333582"; Name = "SAYGO CORRETORA DE CÂMBIO S.A." }
      { Code = "557"; Ispb = "30944783"; Name = "PAGPRIME INSTITUICAO DE PAGAMENTO LTDA" }
      { Code = "559"; Ispb = "49288113"; Name = "KANASTRA FINANCEIRA S.A, CREDITO, FINANCIAMENTO E INVESTIMENTO" }
      { Code = "560"; Ispb = "21995256"; Name = "MAG INSTITUICAO DE PAGAMENTO LTDA" }
      { Code = "561"; Ispb = "20757199"; Name = "PAY4FUN INSTITUICAO DE PAGAMENTO S.A." }
      { Code = "562"; Ispb = "18684408"; Name = "AZIMUT BRASIL DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS LTDA" }
      { Code = "563"; Ispb = "40276692"; Name = "PROTEGE CASH INSTITUIÇÃO DE PAGAMENTO S.A." }
      { Code = "564"; Ispb = "63019146"; Name = "ANKOR CAPITAL - SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO S/A" }
      { Code = "565"; Ispb = "74014747"; Name = "ÁGORA CORRETORA DE TITULOS E VALORES MOBILIARIOS S.A." }
      { Code = "566"; Ispb = "23114447"; Name = "FLAGSHIP INSTITUICAO DE PAGAMENTO LTDA" }
      { Code = "567"; Ispb = "33040601"; Name = "MERCANTIL FINANCEIRA S.A. - SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO." }
      { Code = "568"; Ispb = "49933388"; Name = "BRCONDOS SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "569"; Ispb = "12473687"; Name = "CONTA PRONTA INSTITUICAO DE PAGAMENTO LTDA" }
      { Code = "571"; Ispb = "50489148"; Name = "MONTE BRAVO CORRETORA DE TÍTULOS E VALORES MOBILIÁRIOS S.A." }
      { Code = "572"; Ispb = "51414521"; Name = "ALL IN CRED SOCIEDADE DE CREDITO DIRETO S.A." }
      { Code = "573"; Ispb = "18282093"; Name = "OXY COMPANHIA HIPOTECÁRIA" }
      { Code = "574"; Ispb = "48756121"; Name = "A55 SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "575"; Ispb = "48584954"; Name = "DGBK CREDIT S.A. - SOCIEDADE DE CRÉDITO DIRETO." }
      { Code = "576"; Ispb = "11351086"; Name = "MERCADO BITCOIN INSTITUICAO DE PAGAMENTO LTDA" }
      { Code = "577"; Ispb = "10663610"; Name = "DESENVOLVE SP - AGÊNCIA DE FOMENTO DO ESTADO DE SÃO PAULO S.A." }
      { Code = "579"; Ispb = "49555647"; Name = "QUADRA SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "585"; Ispb = "50946592"; Name = "SETHI SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "586"; Ispb = "35810871"; Name = "Z1 INSTITUIÇÃO DE PAGAMENTO LTDA." }
      { Code = "587"; Ispb = "37678915"; Name = "FIDD DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS LTDA." }
      { Code = "588"; Ispb = "20308187"; Name = "AVANCARD PROVER INSTITUIÇÃO DE PAGAMENTO LTDA" }
      { Code = "589"; Ispb = "51212088"; Name = "G5 SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "590"; Ispb = "40473435"; Name = "REPASSES FINANCEIROS E SOLUCOES TECNOLOGICAS INSTITUICAO DE PAGAMENTO S.A." }
      { Code = "591"; Ispb = "02671743"; Name = "BANVOX DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS LTDA - EM LIQUIDAÇÃO EXTRAJUDICIAL" }
      { Code = "592"; Ispb = "45548763"; Name = "INSTITUIÇÃO DE PAGAMENTOS MAPS LTDA." }
      { Code = "593"; Ispb = "27084098"; Name = "TRANSFEERA INSTITUIÇÃO DE PAGAMENTO S.A" }
      { Code = "594"; Ispb = "48703388"; Name = "ASA SOCIEDADE DE CRÉDITO FINANCIAMENTO E INVESTIMENTO S.A." }
      { Code = "595"; Ispb = "19468242"; Name = "IFOOD PAGO INSTITUIÇÃO DE PAGAMENTO S.A." }
      { Code = "596"; Ispb = "39696395"; Name = "CACTVS INSTITUICAO DE PAGAMENTO S.A" }
      { Code = "597"; Ispb = "34747388"; Name = "ISSUER INSTITUICAO DE PAGAMENTO LTDA." }
      { Code = "598"; Ispb = "50626276"; Name = "KONECT SOCIEDADE DE CRÉDITO DIRETO S/A" }
      { Code = "599"; Ispb = "36321990"; Name = "AGORACRED S/A SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO" }
      { Code = "600"; Ispb = "59118133"; Name = "Banco Luso Brasileiro S.A." }
      { Code = "604"; Ispb = "31895683"; Name = "Banco Industrial do Brasil S.A." }
      { Code = "610"; Ispb = "78626983"; Name = "Banco VR S.A." }
      { Code = "611"; Ispb = "61820817"; Name = "Banco Paulista S.A." }
      { Code = "612"; Ispb = "31880826"; Name = "Banco Guanabara S.A." }
      { Code = "613"; Ispb = "60850229"; Name = "Omni Banco S.A." }
      { Code = "614"; Ispb = "52440987"; Name = "SANTS SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "615"; Ispb = "37470405"; Name = "SMART SOLUTIONS GROUP INSTITUICAO DE PAGAMENTO LTDA" }
      { Code = "619"; Ispb = "49931906"; Name = "TRIO INSTITUICAO DE PAGAMENTO LTDA." }
      { Code = "620"; Ispb = "51342763"; Name = "REVOLUT SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "623"; Ispb = "59285411"; Name = "Banco Pan S.A." }
      { Code = "626"; Ispb = "61348538"; Name = "BANCO C6 CONSIGNADO S.A." }
      { Code = "630"; Ispb = "58497702"; Name = "BANCO LETSBANK S.A. - EM LIQUIDAÇÃO EXTRAJUDICIAL" }
      { Code = "632"; Ispb = "52586293"; Name = "Z-ON SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "633"; Ispb = "68900810"; Name = "Banco Rendimento S.A." }
      { Code = "634"; Ispb = "17351180"; Name = "BANCO TRIANGULO S.A." }
      { Code = "636"; Ispb = "40112555"; Name = "GIRO - SOCIEDADE DE CRÉDITO DIRETO S/A" }
      { Code = "637"; Ispb = "60889128"; Name = "BANCO SOFISA S.A." }
      { Code = "643"; Ispb = "62144175"; Name = "Banco Pine S.A." }
      { Code = "644"; Ispb = "54647259"; Name = "321 SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "646"; Ispb = "91669747"; Name = "DM SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO S.A" }
      { Code = "651"; Ispb = "25104230"; Name = "PAGARE INSTITUICAO DE PAGAMENTO S.A." }
      { Code = "653"; Ispb = "61024352"; Name = "BANCO PLENO S.A. - EM LIQUIDAÇÃO EXTRAJUDICIAL" }
      { Code = "654"; Ispb = "92874270"; Name = "BANCO DIGIMAIS S.A." }
      { Code = "655"; Ispb = "59588111"; Name = "Banco Votorantim S.A." }
      { Code = "659"; Ispb = "35210410"; Name = "ONEKEY PAYMENTS INSTITUICAO DE PAGAMENTO SA" }
      { Code = "660"; Ispb = "34471744"; Name = "PAGME INSTITUIÇÃO DE PAGAMENTO LTDA." }
      { Code = "661"; Ispb = "55428859"; Name = "FREEX SOCIEDADE CORRETORA DE CÂMBIO S.A." }
      { Code = "662"; Ispb = "32708748"; Name = "WE PAY OUT INSTITUICAO DE PAGAMENTO LTDA." }
      { Code = "663"; Ispb = "44782130"; Name = "ACTUAL DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS S.A." }
      { Code = "665"; Ispb = "20018183"; Name = "STARK BANK S.A. - INSTITUICAO DE PAGAMENTO" }
      { Code = "668"; Ispb = "48632754"; Name = "CELCOIN SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "669"; Ispb = "47133056"; Name = "TRANSFERO INSTITUICAO DE PAGAMENTO LTDA." }
      { Code = "670"; Ispb = "11491029"; Name = "BSN PAGAMENTOS INSTITUIÇÃO DE PAGAMENTO LTDA" }
      { Code = "671"; Ispb = "26264220"; Name = "ZERO INSTITUIÇÃO DE PAGAMENTO S.A." }
      { Code = "672"; Ispb = "53505601"; Name = "STONE SOCIEDADE DE CREDITO, FINANCIAMENTO E INVESTIMENTO S.A." }
      { Code = "673"; Ispb = "08482873"; Name = "COOPERATIVA DE CRÉDITO RURAL DO AGRESTE ALAGOANO - COOPERAGRE" }
      { Code = "674"; Ispb = "27970567"; Name = "HINOVA PAY INSTITUICAO DE PAGAMENTO S.A." }
      { Code = "675"; Ispb = "30723871"; Name = "CASAS BAHIA PAY INSTITUIÇÃO DE PAGAMENTO LTDA." }
      { Code = "676"; Ispb = "35479592"; Name = "DUFRIO FINANCEIRA, CRÉDITO, FINANCIAMENTO E INVESTIMENTOS S.A." }
      { Code = "677"; Ispb = "33630661"; Name = "GOWD INSTITUIÇÃO DE PAGAMENTO LTDA." }
      { Code = "678"; Ispb = "45716916"; Name = "FIDEM SOCIEDADE DE CRÉDITO DIRETO S/A" }
      { Code = "679"; Ispb = "36690516"; Name = "PAY INSTITUICAO DE PAGAMENTO S.A." }
      { Code = "680"; Ispb = "55823094"; Name = "DELTA GLOBAL SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "681"; Ispb = "50871921"; Name = "MT INSTITUICAO DE PAGAMENTO SA" }
      { Code = "682"; Ispb = "46505612"; Name = "MONERY INSTITUICAO DE PAGAMENTO S.A." }
      { Code = "683"; Ispb = "30507541"; Name = "BRASIL CASH INSTITUICAO DE PAGAMENTO S.A" }
      { Code = "684"; Ispb = "56392166"; Name = "HARMOS S.A. - SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO" }
      { Code = "685"; Ispb = "26615279"; Name = "TYCOON TECHNOLOGY INSTITUICAO DE PAGAMENTO S.A" }
      { Code = "686"; Ispb = "12481100"; Name = "BIZ INSTITUIÇÃO DE PAGAMENTO S.A." }
      { Code = "687"; Ispb = "35340796"; Name = "INCO SOCIEDADE DE EMPRÉSTIMO ENTRE PESSOAS S.A." }
      { Code = "688"; Ispb = "43978697"; Name = "KIKAI SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "690"; Ispb = "16814330"; Name = "BK INSTITUIÇÃO DE PAGAMENTO S.A." }
      { Code = "691"; Ispb = "49686505"; Name = "WASU - WALLET SUPPORT INSTITUIÇÃO DE PAGAMENTO LTDA" }
      { Code = "692"; Ispb = "56198117"; Name = "ZYDI SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "693"; Ispb = "32820711"; Name = "EFEX INSTITUIÇÃO DE PAGAMENTO S.A." }
      { Code = "694"; Ispb = "54811417"; Name = "WOOVI INSTITUICAO DE PAGAMENTO LTDA" }
      { Code = "695"; Ispb = "35523352"; Name = "BEES INSTITUICAO DE PAGAMENTO LTDA." }
      { Code = "696"; Ispb = "50032584"; Name = "LOAN BRASIL SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "697"; Ispb = "45056494"; Name = "JM CORRETORA DE CÂMBIO LTDA." }
      { Code = "698"; Ispb = "58367961"; Name = "BIT SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "699"; Ispb = "59396084"; Name = "BFC SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "700"; Ispb = "53822116"; Name = "MW INSTITUICAO DE PAGAMENTO LTDA" }
      { Code = "701"; Ispb = "51118615"; Name = "INTEGRAÇÃO DE CRÉDITO E COBRANÇA SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "703"; Ispb = "10440482"; Name = "GETNET ADQUIRÊNCIA E SERVIÇOS PARA MEIOS DE PAGAMENTO S.A. INSTITUIÇÃO DE PAGAMENTO" }
      { Code = "704"; Ispb = "44663846"; Name = "FESTOR INSTITUIÇÃO DE PAGAMENTO LTDA." }
      { Code = "707"; Ispb = "62232889"; Name = "Banco Daycoval S.A." }
      { Code = "708"; Ispb = "33588252"; Name = "BANCO INDUSCRED DE INVESTIMENTO S.A." }
      { Code = "712"; Ispb = "78632767"; Name = "OURIBANK S.A. BANCO MÚLTIPLO" }
      { Code = "714"; Ispb = "00411939"; Name = "FINAMAX S.A. - CREDITO, FINANCIAMENTO E INVESTIMENTO" }
      { Code = "719"; Ispb = "33884941"; Name = "BANCO MASTER MÚLTIPLO S.A. - EM LIQUIDAÇÃO EXTRAJUDICIAL" }
      { Code = "741"; Ispb = "00517645"; Name = "BANCO RIBEIRAO PRETO S.A." }
      { Code = "743"; Ispb = "00795423"; Name = "Banco Semear S.A." }
      { Code = "745"; Ispb = "33479023"; Name = "Banco Citibank S.A." }
      { Code = "747"; Ispb = "01023570"; Name = "Banco Rabobank International Brasil S.A." }
      { Code = "748"; Ispb = "01181521"; Name = "BANCO COOPERATIVO SICREDI S.A." }
      { Code = "751"; Ispb = "29030467"; Name = "Scotiabank Brasil S.A. Banco Múltiplo" }
      { Code = "752"; Ispb = "01522368"; Name = "Banco BNP Paribas Brasil S.A." }
      { Code = "753"; Ispb = "74828799"; Name = "Novo Banco Continental S.A. - Banco Múltiplo" }
      { Code = "754"; Ispb = "76543115"; Name = "Banco Sistema S.A." }
      { Code = "755"; Ispb = "62073200"; Name = "Bank of America Merrill Lynch Banco Múltiplo S.A." }
      { Code = "756"; Ispb = "02038232"; Name = "BANCO COOPERATIVO SICOOB S.A. - BANCO SICOOB" }
      { Code = "757"; Ispb = "02318507"; Name = "BANCO KEB HANA DO BRASIL S.A." }
      { Code = "759"; Ispb = "42963742"; Name = "BANSUR JM SOCIEDADE DE CRÉDITO DIRETO S/A" }
      { Code = "760"; Ispb = "34139916"; Name = "EMCASH SERVIÇOS FINANCEIROS SOCIEDADE DE EMPRÉSTIMO ENTRE PESSOAS S.A." }
      { Code = "761"; Ispb = "53842122"; Name = "URBANO S.A. - SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO" }
      { Code = "763"; Ispb = "56106523"; Name = "VUE INSTITUIÇÃO DE PAGAMENTO S.A." }
      { Code = "764"; Ispb = "04306351"; Name = "INDEPENDÊNCIA COOPERATIVA DE CRÉDITO E INVESTIMENTO - INDEPENDÊNCIA COOPERATIVA DE CRÉDITO" }
      { Code = "765"; Ispb = "37753531"; Name = "PAGSMILE INSTITUIÇÃO DE PAGAMENTO LTDA." }
      { Code = "766"; Ispb = "52833288"; Name = "LB PAY INSTITUIÇÃO DE PAGAMENTO LTDA" }
      { Code = "767"; Ispb = "62264924"; Name = "QORE DISTRIBUIDORA DE TITULOS E VALORES MOBILIÁRIOS LTDA" }
      { Code = "768"; Ispb = "20443996"; Name = "BECKER FINANCEIRA S.A. - CRÉDITO, FINANCIAMENTO E INVESTIMENTO" }
      { Code = "769"; Ispb = "24313102"; Name = "99PAY INSTITUICAO DE PAGAMENTO S.A." }
      { Code = "770"; Ispb = "38320462"; Name = "V3 INSTITUICAO DE PAGAMENTO S.A." }
      { Code = "771"; Ispb = "57824223"; Name = "WX INSTITUICAO DE PAGAMENTO LTDA" }
      { Code = "772"; Ispb = "20833992"; Name = "COOPERATIVA DE CRÉDITO MÚTUO DOS EMPREGADOS DO CENTRO UNIVERSITÁRIO NEWTON PAIVA LTDA. - CREDIPAIVA" }
      { Code = "773"; Ispb = "53908413"; Name = "KIWIFY INSTITUICAO DE PAGAMENTO LTDA" }
      { Code = "774"; Ispb = "33959738"; Name = "MOVA SOCIEDADE DE EMPRÉSTIMO ENTRE PESSOAS S.A." }
      { Code = "775"; Ispb = "47381104"; Name = "CONTAAZUL INSTITUICAO DE PAGAMENTO LTDA." }
      { Code = "778"; Ispb = "58674454"; Name = "PB SOCIEDADE DE CREDITO DIRETO S.A." }
      { Code = "780"; Ispb = "12102128"; Name = "SAFETYPAY BRASIL INSTITUICAO DE PAGAMENTO LTDA" }
      { Code = "781"; Ispb = "58006471"; Name = "BARU DISTRIBUIDORA DE TÍTULOS E VALORES MOBILIÁRIOS LTDA." }
      { Code = "783"; Ispb = "31680151"; Name = "SWAP INSTITUIÇÃO DE PAGAMENTO S.A." }
      { Code = "785"; Ispb = "53058329"; Name = "LA FINTECA INSTITUICAO DE PAGAMENTO LTDA" }
      { Code = "786"; Ispb = "52076716"; Name = "AWX BRASIL  INSTITUICAO DE PAGAMENTO LTDA" }
      { Code = "787"; Ispb = "10789035"; Name = "ATTRUS INSTITUIÇÃO DE PAGAMENTO S/A" }
      { Code = "788"; Ispb = "35713491"; Name = "PROTOTYPE INSTITUICAO DE PAGAMENTO S.A." }
      { Code = "789"; Ispb = "57654096"; Name = "APUSDIGITAL INSTITUICAO DE PAGAMENTO LTDA" }
      { Code = "790"; Ispb = "54024532"; Name = "MAX INSTITUIÇÃO DE PAGAMENTO LTDA" }
      { Code = "791"; Ispb = "62448932"; Name = "MULTIPLIKE FINANCEIRA S.A. SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO" }
      { Code = "792"; Ispb = "44921281"; Name = "NIXFIN SOCIEDADE DE CRÉDITO DIRETO S.A." }
      { Code = "793"; Ispb = "61021673"; Name = "MAGALUPAY - SOCIEDADE DE CRÉDITO, FINANCIAMENTO E INVESTIMENTO S.A." }
      { Code = "794"; Ispb = "44323831"; Name = "ATUAL SOCIEDADE CORRETORA DE CÂMBIO LTDA" }
      { Code = "795"; Ispb = "52067630"; Name = "BANCO TRATON BRASIL S.A." }
      { Code = "804"; Ispb = "32343119"; Name = "MÊNTORE INSTITUIÇÃO DE PAGAMENTO S.A." } ]

let private paraTexto (value: obj) : string =
    match value with
    | :? string as s -> s.Trim()
    | :? int as i -> string i
    | :? int64 as i -> string i
    | _ -> ""

/// Índice numérico de um campo da lista. Quando o valor se repete, vale o
/// primeiro banco.
let private indexarPor (campo: BankInfo -> string) =
    lazy (
        let dicionario = System.Collections.Generic.Dictionary<int, BankInfo>()
        for banco in bancos do
            dicionario.TryAdd(int (campo banco), banco) |> ignore
        dicionario
    )

/// Códigos COMPE da lista, com os 3 dígitos.
let internal codigosCompe = lazy (bancos |> List.map (fun b -> b.Code) |> System.Collections.Generic.HashSet)

let private bancoPorCodigo = indexarPor (fun b -> b.Code)
let private bancoPorIspb = indexarPor (fun b -> b.Ispb)

let private procurar (indice: Lazy<System.Collections.Generic.Dictionary<int, BankInfo>>) (numero: int) =
    match indice.Value.TryGetValue(numero) with
    | true, banco -> Some banco
    | false, _ -> None

/// Consulta um banco pelo código COMPE (3 dígitos, aceita sem zeros à
/// esquerda ou como número).
let GetByCode (code: obj) : BankInfo option =
    let texto = paraTexto code
    match Int32.TryParse(texto) with
    | false, _ -> None
    | true, numero -> procurar bancoPorCodigo numero

/// Consulta um banco pelo ISPB (8 dígitos, com ou sem zeros à esquerda).
let GetByIspb (value: obj) : BankInfo option =
    let texto = paraTexto value
    match Int32.TryParse(texto) with
    | false, _ -> None
    | true, numero -> procurar bancoPorIspb numero

/// Retorna todos os bancos com código COMPE publicados pelo Banco Central.
let List () : BankInfo list = bancos
