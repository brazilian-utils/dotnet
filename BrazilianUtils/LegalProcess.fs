module BrazilianUtils.LegalProcess

open System
open System.Text.RegularExpressions
open Helpers

// TYPE DEFINITIONS
type LegalProcessData = {
    id_tribunal: int[]
    id_foro: int[]
}

// DATA
let private legalProcessIds : Map<string, LegalProcessData> =
    Map.ofList [
        ("orgao_1", { 
            id_tribunal = [| 1 |]
            id_foro = [| 0 |]
        })
        ("orgao_2", { 
            id_tribunal = [| 2 |]
            id_foro = [| 0 |]
        })
        ("orgao_3", { 
            id_tribunal = [| 3 |]
            id_foro = [| 0 |]
        })
        ("orgao_4", { 
            id_tribunal = [| 1; 2; 3; 4; 5 |]
            id_foro = [| 
                5120; 4100; 4101; 8200; 8201; 8202; 3600; 3601; 3602; 3603; 3100; 7200;
                7201; 7202; 7203; 6181; 6182; 6183; 7205; 7206; 7207; 7208; 7209; 7211;
                7213; 7214; 7215; 7216; 6201; 5190; 9810; 9305; 6126; 9830; 4200; 6127;
                8300; 8302; 8303; 8304; 9330; 3700; 3701; 3702; 8308; 3200; 3201; 7310;
                6301; 6302; 6303; 6304; 6305; 6306; 6307; 9380; 6308; 6309; 6310; 6311;
                6312; 6313; 6314; 6315; 6316; 6317; 6318; 6319; 6320; 4300; 8400; 8401;
                8402; 9710; 3800; 3801; 3802; 3803; 3804; 3805; 3806; 3807; 3808; 3809;
                3810; 3811; 3300; 3301; 3302; 3303; 3304; 3305; 3306; 3307; 3308; 3309;
                3310; 3311; 3812; 3813; 3814; 3815; 6401; 9720; 8500; 8501; 8502; 3900;
                3901; 3902; 3903; 3904; 9700; 8000; 8001; 8002; 3400; 7000; 7001; 7002;
                7003; 7004; 7005; 7006; 7007; 7008; 7009; 7010; 7011; 7012; 6501; 7013;
                7014; 7015; 7016; 6001; 6002; 6003; 6004; 6005; 6006; 6007; 5001; 5002;
                5003; 5004; 5005; 9621; 4000; 4001; 8100; 8101; 8102; 8103; 3500; 3501;
                3502; 3503; 3504; 3000; 7100; 9661; 7101; 7102; 7103; 7104; 7105; 7106;
                7107; 7108; 7109; 7110; 7111; 7112; 7113; 7115; 7116; 7117; 7118; 7119;
                7120; 6100; 6102; 6103; 6104; 6105; 6106; 6107; 6108; 6109; 6110; 6111;
                6112; 6113; 6114; 6115; 6116; 6117; 6118; 6119; 6120; 6121; 6122; 6123;
                6124; 5101; 5102; 5103; 5104; 6125; 5106; 5107; 5108; 5109; 5110; 5111;
                5112; 5113; 5114; 5115; 5116; 5117; 5118; 5119
            |]
        })
        ("orgao_5", { 
            id_tribunal = [| 1; 2; 3; 4; 5; 6; 7; 8; 9; 10; 11; 12; 13; 14; 15; 16; 17; 18; 19; 20; 21; 22; 23; 24 |]
            id_foro = [| 
                0; 1; 2; 3; 4; 5; 6; 7; 8; 9; 10; 11; 12; 13; 14; 15; 16; 17; 18; 19; 20;
                21; 22; 23; 24; 25; 26; 27; 28; 29; 30; 31; 32; 33; 34; 35; 36; 37; 38;
                39; 40; 41; 42; 43; 44; 45; 46; 47; 48; 49; 50; 51; 52; 53; 54; 55; 56;
                57; 58; 59; 60; 61; 62; 63; 64; 65; 66; 67; 68; 69; 70; 71; 72; 73; 74;
                75; 76; 77; 78; 79; 80; 81; 82; 83; 84; 85; 86; 87; 88; 89; 90; 91; 92;
                93; 94; 95; 96; 97; 98; 99; 100; 101; 102; 103; 104; 105; 106; 107; 108;
                109; 110; 111; 112; 113; 114; 115; 116; 117; 118; 119; 120; 121; 122; 123;
                124; 125; 126; 127; 128; 129; 130; 131; 132; 133; 134; 135; 136; 137; 138;
                139; 140; 141; 142; 143; 144; 145; 146; 147; 148; 149; 150; 151; 152; 153;
                154; 155; 156; 157; 158; 161; 171; 172; 181; 182; 191; 192; 193; 194; 195;
                201; 202; 203; 204; 205; 206; 207; 211; 221; 222; 223; 224; 225; 226; 231;
                232; 233; 241; 242; 243; 244; 245; 246; 247; 251; 252; 253; 254; 255; 261;
                262; 263; 264; 271; 281; 282; 291; 292; 301; 302; 303; 304; 305; 311; 312;
                313; 314; 315; 316; 317; 318; 319; 321; 322; 325; 331; 332; 333; 341; 342;
                343; 351; 352; 361; 371; 372; 373; 381; 382; 383; 384; 391; 401; 402; 403;
                404; 411; 412; 413; 416; 421; 425; 426; 431; 432; 433; 434; 436; 441; 442;
                443; 444; 445; 446; 447; 451; 459; 461; 462; 463; 464; 465; 466; 471; 472;
                481; 482; 491; 492; 493; 501; 511; 512; 513; 521; 522; 531; 541; 551; 561;
                562; 567; 571; 581; 585; 594; 601; 611; 612; 621; 631; 641; 643; 651; 652;
                653; 654; 655; 656; 657; 658; 659; 660; 661; 662; 663; 664; 665; 666; 668;
                669; 670; 671; 672; 673; 678; 701; 702; 721; 731; 732; 733; 741; 749; 751;
                761; 771; 781; 791; 801; 802; 9000; 811; 812; 821; 831; 841; 851; 861;
                871; 872; 892; 895; 896; 897; 898; 899; 901; 902; 903; 904; 905; 965; 999
            |]
        })
        ("orgao_6", { 
            id_tribunal = [| 1; 2; 3; 4; 5; 6; 7; 8; 9; 10; 11; 12; 13; 14; 15; 16; 17; 18; 19; 20; 21; 22; 23; 24; 25; 26; 27 |]
            id_foro = [| 
                1; 2; 3; 4; 5; 6; 7; 8; 9; 10; 11; 12; 13; 14; 15; 16; 17; 18; 19; 20; 21;
                22; 23; 24; 25; 26; 27; 28; 29; 30; 31; 32; 33; 34; 35; 36; 37; 38; 39;
                40; 41; 42; 43; 44; 45; 46; 47; 48; 49; 50; 51; 52; 53; 54; 55; 56; 57;
                58; 59; 60; 61; 62; 63; 64; 65; 66; 67; 68; 69; 70; 71; 72; 73; 74; 75;
                76; 77; 78; 79; 80; 81; 82; 83; 84; 85; 86; 87; 88; 89; 90; 91; 92; 93;
                94; 95; 96; 97; 98; 99; 100; 101; 102; 103; 104; 105; 106; 107; 108; 109;
                110; 111; 112; 113; 114; 115; 116; 117; 118; 119; 120; 121; 122; 123; 124;
                125; 126; 127; 128; 129; 130; 131; 132; 133; 134; 135; 136; 137; 138; 139;
                140; 141; 142; 143; 144; 145; 146; 147; 148; 149; 150; 151; 152; 153; 154;
                155; 156; 157; 158; 159; 160; 161; 162; 163; 164; 165; 166; 167; 168; 169;
                170; 171; 172; 173; 174; 175; 176; 177; 178; 179; 180; 181; 182; 183; 184;
                185; 186; 187; 188; 189; 190; 191; 192; 193; 194; 195; 196; 197; 198; 199;
                200; 201; 202; 203; 204; 205; 206; 207; 208; 209; 210; 211; 212; 213; 214;
                215; 216; 217; 218; 219; 220; 221; 222; 223; 224; 225; 226; 227; 228; 229;
                230; 231; 232; 233; 234; 235; 236; 237; 238; 239; 240; 241; 242; 243; 244;
                245; 246; 247; 248; 249; 250; 251; 252; 253; 254; 255; 256; 257; 258; 259;
                260; 261; 262; 263; 264; 265; 266; 267; 268; 269; 270; 271; 272; 273; 274;
                275; 276; 277; 278; 279; 280; 281; 282; 283; 284; 285; 286; 287; 288; 289;
                290; 291; 292; 293; 294; 295; 296; 297; 298; 299; 300; 301; 302; 303; 304;
                305; 306; 307; 308; 309; 310; 311; 312; 313; 314; 315; 316; 317; 318; 319;
                320; 321; 322; 323; 324; 325; 326; 327; 328; 329; 330; 331; 332; 333; 334;
                335; 336; 337; 338; 339; 340; 341; 342; 343; 344; 345; 346; 347; 348; 349;
                350; 351; 352; 353; 354; 355; 356; 357; 358; 359; 360; 361; 362; 363; 364;
                365; 366; 367; 368; 369; 370; 371; 372; 373; 374; 375; 376; 377; 378; 379;
                380; 381; 382; 383; 384; 385; 386; 387; 388; 389; 390; 391; 392; 393; 394;
                395; 396; 397; 398; 399; 400; 401; 402; 403; 404; 405; 406; 407; 408; 409;
                410; 411; 412; 413; 414; 415; 416; 417; 418; 419; 420; 421; 422
            |]
        })
        ("orgao_7", { 
            id_tribunal = [| 1; 2; 3; 4; 5; 6; 7; 8; 9; 10; 11; 12 |]
            id_foro = [| 4; 101; 102; 103; 5; 201; 202; 203; 6; 301; 7; 303; 8; 401; 9; 10; 11; 12 |]
        })
        ("orgao_8", { 
            id_tribunal = [| 1; 2; 3; 4; 5; 6; 7; 8; 9; 10; 11; 12; 13; 14; 15; 16; 17; 18; 19; 20; 21; 22; 23; 24; 25; 26; 27 |]
            id_foro = [| 
                0; 1; 2; 3; 4; 5; 6; 7; 8; 9; 10; 11; 12; 13; 14; 15; 16; 17; 18; 19; 20;
                21; 22; 23; 24; 25; 26; 27; 28; 29; 30; 31; 32; 33; 34; 35; 36; 37; 38;
                39; 40; 41; 42; 43; 44; 45; 46; 47; 48; 49; 50; 51; 52; 53; 54; 55; 56;
                57; 58; 59; 60; 61; 6200; 62; 63; 64; 65; 66; 67; 68; 70; 69; 71; 72; 73;
                74; 75; 76; 77; 78; 79; 81; 80; 82; 83; 84; 85; 86; 87; 88; 89; 90; 92;
                91; 93; 94; 95; 96; 97; 98; 99; 100; 101; 102; 4200; 103; 104; 105; 106;
                107; 108; 109; 110; 111; 112; 113; 114; 115; 116; 117; 118; 119; 120; 121;
                122; 123; 124; 125; 126; 127; 128; 129; 130; 132; 133; 134; 136; 137; 138;
                131; 135; 141; 142; 139; 144; 145; 146; 140; 148; 4100; 149; 150; 2200;
                151; 152; 153; 6300; 154; 155; 156; 157; 158; 161; 162; 163; 164; 165;
                166; 167; 168; 169; 170; 172; 173; 174; 175; 176; 177; 178; 171; 180; 181;
                182; 179; 183; 184; 186; 187; 188; 189; 190; 191; 192; 193; 194; 195; 196;
                197; 198; 199; 200; 201; 202; 203; 4300; 204; 205; 206; 208; 209; 210;
                211; 212; 213; 214; 215; 216; 217; 218; 219; 220; 221; 222; 223; 224; 225;
                226; 227; 228; 229; 230; 231; 232; 233; 234; 235; 236; 237; 238; 239; 240;
                241; 242; 243; 244; 245; 246; 247; 248; 249; 250; 251; 2300; 252; 253;
                254; 6400; 255; 256; 257; 258; 259; 260; 261; 262; 263; 264; 265; 266;
                267; 268; 269; 270; 271; 272; 273; 274; 275; 276; 277; 278; 280; 281; 283;
                284; 279; 282; 287; 286; 288; 290; 291; 292; 294; 295; 296; 297; 299; 300;
                301; 302; 303; 4400; 306; 309; 310; 311; 312; 313; 315; 317; 318; 319;
                320; 321; 322; 323; 324; 325; 2100; 327; 326; 329; 330; 331; 332; 333;
                334; 335; 337; 338; 340; 341; 342; 343; 344; 346; 347; 348; 349; 350; 351;
                2400; 352; 355; 6500; 356; 358; 357; 360; 361; 362; 363; 366; 368; 369;
                370; 371; 372; 374; 377; 378; 380; 381; 382; 383; 384; 386; 388; 390; 391;
                392; 393; 394; 395; 396; 397; 398; 400; 401; 4500; 405; 404; 407; 408;
                410; 411; 412; 414; 415; 416; 417; 418; 420; 421; 422; 424; 426; 427; 428;
                429; 430; 431; 432; 433; 434; 435; 438; 439; 440; 441; 443; 444; 445; 446;
                447; 449; 450; 451; 2500; 452; 453; 6600; 456; 457; 459; 460; 461; 458;
                462; 464; 466; 467; 470; 471; 472; 473; 474; 476; 477; 479; 480; 481; 482;
                483; 484; 486; 487; 488; 490; 491; 493; 495; 498; 499; 500; 501; 4600;
                505; 506; 508; 510; 511; 512; 514; 515; 516; 517; 518; 520; 521; 522; 523;
                525; 526; 527; 528; 529; 530; 531; 533; 534; 538; 539; 540; 541; 542; 543;
                547; 549; 550; 551; 2600; 553; 554; 555; 6700; 556; 557; 558; 559; 560;
                561; 562; 563; 564; 565; 567; 568; 566; 570; 571; 572; 575; 576; 577; 579;
                580; 581; 582; 584; 586; 587; 588; 589; 590; 592; 595; 596; 597; 598; 600;
                601; 602; 603; 4700; 604; 606; 607; 609; 610; 611; 614; 615; 619; 620;
                621; 624; 625; 627; 628; 629; 630; 631; 634; 637; 638; 640; 642; 643; 646;
                647; 648; 650; 651; 2700; 653; 654; 655; 6800; 657; 659; 660; 663; 664;
                665; 666; 667; 668; 669; 670; 671; 672; 673; 674; 675; 676; 677; 678; 679;
                680; 681; 682; 683; 684; 685; 686; 687; 688; 689; 690; 691; 692; 693; 694;
                695; 696; 697; 698; 699; 700; 701; 702; 703; 4800; 704; 705; 707; 708;
                706; 710; 709; 713; 718; 143; 720; 730; 731; 147; 741; 740; 750; 751;
                2800; 6900; 760; 761; 770; 775; 778; 780; 781; 790; 159; 800; 4900; 160;
                9000; 9001; 9002; 9003; 9004; 9005; 9006; 9007; 9008; 9009; 810; 9010;
                820; 830; 831; 840; 850; 2900; 7000; 860; 870; 878; 879; 880; 881; 890;
                900; 902; 903; 5000; 904; 905; 906; 907; 908; 910; 911; 909; 920; 930;
                185; 940; 941; 950; 951; 3000; 7100; 960; 970; 980; 981; 990; 1000; 5100;
                1010; 1020; 1030; 1040; 207; 1050; 3100; 7200; 1060; 1070; 1071; 1080;
                1090; 1100; 5200; 1110; 1111; 1120; 1130; 1140; 1150; 3200; 7300; 1160;
                1161; 1170; 1171; 1180; 1190; 1200; 1201; 5300; 1210; 1211; 1220; 1230;
                1240; 1250; 3300; 7400; 1260; 1270; 1280; 1290; 1300; 5400; 1310; 1320;
                1330; 1340; 1350; 3400; 7500; 1360; 1370; 1380; 1390; 1400; 5500; 1410;
                1420; 1430; 1440; 1450; 3500; 7600; 1460; 1470; 1480; 1490; 1500; 5600;
                1510; 1520; 1530; 1540; 1550; 3600; 1560; 1570; 1580; 1590; 1600; 5700;
                1610; 1620; 1630; 3700; 7800; 5800; 3800; 5900; 9999; 3900; 6000; 4000;
                2000; 2001; 2002; 2003; 6100; 2004; 2005
            |]
        })
        ("orgao_9", { 
            id_tribunal = [| 21; 26; 13 |]
            id_foro = [| 0; 1; 2; 3; 4; 40; 10; 20; 21; 90; 91; 30 |]
        })
    ]

// FORMATTING
// ==========

/// Removes specific symbols from a given legal process.
///
/// This function takes a legal process as input and removes all occurrences
/// of the '.' and '-' characters from it.
///
/// Examples:
///     removeSymbols "123.45-678.901.234-56.7890" = "12345678901234567890"
///     removeSymbols "9876543-21.0987.6.54.3210" = "98765432109876543210"
let removeSymbols (legalProcess: string) : string =
    legalProcess.Replace(".", "").Replace("-", "")

/// Format a legal process ID into a standard format.
///
/// Examples:
///     formatLegalProcess "12345678901234567890" = Some "1234567-89.0123.4.56.7890"
///     formatLegalProcess "98765432109876543210" = Some "9876543-21.0987.6.54.3210"
///     formatLegalProcess "123" = None
[<System.Obsolete("Use `Format`.")>]
let formatLegalProcess (legalProcessId: string) : string option =
    if legalProcessId.Length = 20 && legalProcessId |> Seq.forall Char.IsDigit then
        let pattern = @"(\d{7})(\d{2})(\d{4})(\d)(\d{2})(\d{4})"
        let replacement = "$1-$2.$3.$4.$5.$6"
        let result = Regex.Replace(legalProcessId, pattern, replacement)
        Some result
    else
        None

/// Removes legal process formatting and keeps only digits, capped to 20 digits.
///
/// Examples:
///     parse "0002080-25.2012.5.15.0049" = "00020802520125150049"
[<System.Obsolete("Use `Parse`.")>]
let parse (value: string) : string =
    let apenasDigitos = Helpers.OnlyNumbers value
    if apenasDigitos.Length > 20 then apenasDigitos.Substring(0, 20) else apenasDigitos

// OPERATIONS
// ==========

/// Checksum to compute the verification digit for a Legal Process ID number.
/// `basenum` needs to be a digit without the verification id.
///
/// Examples:
///     checksum 1234567L = "50"
///     checksum 9876543L = "88"
let private checksum (basenum: int64) : string =
    // Apply modulo before multiplying by 100 to avoid int64 overflow
    // (a * b) % m = ((a % m) * (b % m)) % m
    let remainder = (basenum % 97L) * 100L % 97L
    let result = 98L - remainder
    result.ToString().PadLeft(2, '0')

/// Segmento do Poder Judiciário de cada dígito "J" e os tribunais ("TR") dele.
let private segmentos =
    [ "1", ("supreme-federal-court", [ 0 ])
      "2", ("national-council-of-justice", [ 0 ])
      "3", ("superior-court-of-justice", [ 0 ])
      "4", ("federal", [ 1..6 ] @ [ 90 ])
      "5", ("labor", [ 0..24 ] @ [ 90 ])
      "6", ("electoral", [ 0..27 ])
      "7", ("military", [ 0..12 ])
      "8", ("state", [ 1..27 ])
      "9", ("state-military", [ 13; 21; 26 ]) ]
    |> Map.ofList

let private formato = formatoDeDigitos [ 7; 2; 4; 1; 2; 4 ]

/// Verifica se um número de processo judicial (padrão CNJ) é válido, com ou sem
/// máscara: 20 dígitos, segmento e tribunal existentes e os dois dígitos
/// verificadores corretos.
///
/// Examples:
///     IsValid "0002080-25.2012.5.15.0049" = true
///     IsValid "00020802520125150040" = false
let IsValid (value: string) : bool =
    if isNull value || not (formato.IsMatch(value.Trim())) then
        false
    else
        let processo = apenasDigitos value
        match Map.tryFind (processo.Substring(13, 1)) segmentos with
        | None -> false
        | Some (_, tribunais) ->
            List.contains (int (processo.Substring(14, 2))) tribunais
            && checksum (int64 (processo.Substring(0, 7) + processo.Substring(9))) = processo.Substring(7, 2)

/// Formata um processo judicial no padrão `0000000-00.0000.0.00.0000`, aplicando
/// a máscara até onde os dígitos alcançarem. Aceita texto ou número inteiro e não
/// valida (use `IsValid`). `pad` preenche com zeros à esquerda.
///
/// Examples:
///     FormatWithOptions "20802520125150049" (Some true) = "0002080-25.2012.5.15.0049"
let FormatWithOptions (value: obj) (pad: bool option) : string =
    formatarCodigo "0000000-00.0000.0.00.0000" pad value

/// Formata um processo judicial no padrão `0000000-00.0000.0.00.0000`, aplicando
/// a máscara até onde os dígitos alcançarem. Não valida (use `IsValid`).
///
/// Examples:
///     Format "00020802520125150049" = "0002080-25.2012.5.15.0049"
let Format (value: obj) : string = FormatWithOptions value None

/// Remove a formatação do processo judicial e mantém apenas dígitos, limitado a
/// 20 dígitos.
let Parse (value: obj) : string = digitosDoCodigo 20 value

/// Check if a legal process ID is valid.
///
/// This function does not verify if the legal process ID is a real legal
/// process ID; it only validates the format of the string.
///
/// Examples:
///     isValid "68476506020233030000" = true
///     isValid "51808233620233030000" = true
///     isValid "123" = false
[<System.Obsolete("Use `IsValid`.")>]
let isValid (legalProcessId: string) : bool =
    try
        let cleanId = removeSymbols legalProcessId
        
        if cleanId.Length <> 20 || not (cleanId |> Seq.forall Char.IsDigit) then
            false
        else
            let nnnnnnn = cleanId.Substring(0, 7)
            let dd = cleanId.Substring(7, 2)
            let aaaa = cleanId.Substring(9, 4)
            let j = cleanId.Substring(13, 1)
            let tr = cleanId.Substring(14, 2)
            let oooo = cleanId.Substring(16, 4)
            
            match Map.tryFind $"orgao_{j}" legalProcessIds with
            | None -> false
            | Some processData ->
                let validTribunal = processData.id_tribunal |> Array.contains (int tr)
                let validForo = processData.id_foro |> Array.contains (int oooo)
                let validProcess = validTribunal && validForo
                
                // Concatenate: NNNNNNN + AAAA + J + TT + OOOO (13 digits, excluding DD)
                let baseNum = nnnnnnn + aaaa + j + tr + oooo
                let calculatedChecksum = checksum (int64 baseNum)
                
                calculatedChecksum = dd && validProcess
    with
    | _ -> false

/// Opções para a geração de um número de processo jurídico aleatório.
type GenerateLegalProcessOptions =
    { Year: int option
      Court: int option }

/// Gera um número de processo judicial aleatório e válido (20 dígitos, sem
/// formatação). `Year` vai do ano atual a 9999 e `Court` é o segmento do Poder
/// Judiciário, de 1 a 9; sem eles, usa o ano atual e um segmento sorteado.
/// Devolve None quando um dos dois é inválido.
let Generate (options: GenerateLegalProcessOptions option) : string option =
    let anoAtual = DateTime.Now.Year
    let ano = options |> Option.bind (fun o -> o.Year) |> Option.defaultValue anoAtual
    let segmento = options |> Option.bind (fun o -> o.Court) |> Option.defaultWith (fun () -> Random.Shared.Next(1, 10))
    match Map.tryFind (string segmento) segmentos with
    | Some (_, tribunais) when ano >= anoAtual && ano <= 9999 ->
        let sequencial = sortearDigitos 7
        let tribunal = tribunais.[Random.Shared.Next tribunais.Length]
        let resto = $"{ano}{segmento}{tribunal:D2}{sortearDigitos 4}"
        Some (sequencial + checksum (int64 (sequencial + resto)) + resto)
    | _ -> None

/// Generate a random legal process ID number.
///
/// Args:
///     options.Year: The year for the legal process ID (default is the current year).
///                   The year should not be in the past.
///     options.Court: The organization/segment code (1-9, "J") for the legal process ID
///                    (default is random).
///
/// Examples:
///     generate (Some { Year = Some 2023; Court = Some 5 }) = Some "51659517020235080562"
///     generate None = Some "88031888120233030000"
///     generate (Some { Year = Some 2022; Court = Some 10 }) = None
[<System.Obsolete("Use `Generate`.")>]
let generate (options: GenerateLegalProcessOptions option) : string option =
    try
        let random = Random()
        let currentYear = DateTime.Now.Year
        let year = options |> Option.bind (fun o -> o.Year)
        let orgao = options |> Option.bind (fun o -> o.Court)
        let selectedYear = defaultArg year currentYear
        let selectedOrgao = defaultArg orgao (random.Next(1, 10))
        
        if selectedYear < currentYear || selectedOrgao < 1 || selectedOrgao > 9 then
            None
        else
            match Map.tryFind $"orgao_{selectedOrgao}" legalProcessIds with
            | None -> None
            | Some processData ->
                let trIndex = random.Next(0, processData.id_tribunal.Length)
                let tr = processData.id_tribunal.[trIndex].ToString().PadLeft(2, '0')
                
                let foroIndex = random.Next(0, processData.id_foro.Length)
                let oooo = processData.id_foro.[foroIndex].ToString().PadLeft(4, '0')
                
                let nnnnnnn = random.Next(0, 10000000).ToString().PadLeft(7, '0')
                let aaaa = selectedYear.ToString()
                let j = selectedOrgao.ToString()
                
                // Concatenate: NNNNNNN + AAAA + J + TT + OOOO (13 digits for checksum calculation)
                let baseNum = nnnnnnn + aaaa + j + tr + oooo
                let dd = checksum (int64 baseNum)
                
                // Final format: NNNNNNN DD AAAA J TT OOOO
                Some $"{nnnnnnn}{dd}{aaaa}{j}{tr}{oooo}"
    with
    | ex ->
        eprintfn "Error generating legal process: %s" ex.Message
        None

/// Campos da numeração única de um processo judicial (Resolução CNJ 65/2008).
type LegalProcessInfo =
    { SequentialNumber: string
      CheckDigits: string
      Year: int
      Segment: string
      SegmentCode: string
      TribunalCode: string
      OriginUnit: string }

/// Extrai os campos de um número de processo judicial: número sequencial,
/// dígitos verificadores, ano de ajuizamento, segmento do Judiciário (nome e
/// código), tribunal e unidade de origem.
///
/// Confere os dígitos verificadores, o segmento e o tribunal. A unidade de
/// origem é devolvida como está escrita, sem conferir se existe: neste ponto é
/// menos restrita que `isValid`, que só aceita as unidades da sua lista.
///
/// Examples:
///     (GetInfo "0002080-25.2012.5.15.0049").Value.Segment = "labor"
let GetInfo (value: string) : LegalProcessInfo option =
    if not (IsValid value) then
        None
    else
        let digitos = apenasDigitos value
        let codigoSegmento = digitos.Substring(13, 1)
        Some
            { SequentialNumber = digitos.Substring(0, 7)
              CheckDigits = digitos.Substring(7, 2)
              Year = int (digitos.Substring(9, 4))
              Segment = fst segmentos.[codigoSegmento]
              SegmentCode = codigoSegmento
              TribunalCode = digitos.Substring(14, 2)
              OriginUnit = digitos.Substring(16) }
