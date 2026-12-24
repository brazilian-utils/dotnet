module BrazilianUtils.Cest

open Helpers

type CestInfo =
    { Code: string
      Description: string
      Segment: string }

let private tamanho = 7
let private padrao = @"\A[0-9]{2}[\s.\-/]*[0-9]{3}[\s.\-/]*[0-9]{2}\z"

/// Tabela CEST (Anexos II a XXVI do Convênio ICMS 142/18), carregada uma única
/// vez a partir do recurso incorporado `cest.json`.
let private tabela =
    carregarTabela "cest.json" (fun item ->
        { Code = item.GetProperty("code").GetString()
          Description = item.GetProperty("description").GetString()
          Segment = item.GetProperty("segment").GetString() })

/// Consulta um código CEST, com a descrição e o segmento da mercadoria, na
/// tabela do Convênio ICMS 142/18. Um código revogado devolve None.
let Get (value: obj) : CestInfo option =
    match lerCodigoParaConsulta tamanho padrao value with
    | None -> None
    | Some codigo ->
        match tabela.Value.TryGetValue(codigo) with
        | true, item -> Some item
        | false, _ -> None

/// Valida se um código CEST existe na tabela do Convênio ICMS 142/18.
let IsValid (value: obj) : bool = Get value |> Option.isSome

/// Formata um código CEST no padrão `NN.NNN.NN`, aplicando a máscara até onde
/// os dígitos alcançarem. Não valida o código (use `IsValid`). `pad` preenche
/// com zeros à esquerda até 7 dígitos.
///
/// Examples:
///     Format "0100100" None = "01.001.00"
///     Format 100100 (Some true) = "01.001.00"
let Format (value: obj) (pad: bool option) : string = formatarCodigo "00.000.00" pad value

/// Remove a formatação do CEST e mantém apenas dígitos, limitado a 7 dígitos.
/// Nada é preenchido com zeros.
let Parse (value: obj) : string = digitosDoCodigo tamanho value
