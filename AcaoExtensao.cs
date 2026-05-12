namespace ProjetoExtensaoAcademica;

public class AcaoExtensao
{
    private string _descricao = string.Empty;

    public string Descricao
    {
        get => _descricao;
        init => _descricao = Validador.TextoObrigatorio(value, "Descrição da ação de extensão");
    }

    public DateTime DataPrevista { get; init; }
    public bool Obrigatoria { get; init; }

    internal AcaoExtensao(string descricao, DateTime dataPrevista, bool obrigatoria)
    {
        Descricao = descricao;
        DataPrevista = dataPrevista;
        Obrigatoria = obrigatoria;
    }

    public override string ToString()
    {
        string tipo = Obrigatoria ? "Obrigatória" : "Opcional";
        return $"{Descricao} - {DataPrevista:dd/MM/yyyy} - {tipo}";
    }
}
