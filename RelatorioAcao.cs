namespace ProjetoExtensaoAcademica;

public class RelatorioAcao
{
    private string _descricao = string.Empty;

    public Estudante Estudante { get; init; }
    public AcaoExtensao Acao { get; init; }

    public string Descricao
    {
        get => _descricao;
        init => _descricao = Validador.TextoObrigatorio(value, "Texto do relatório da ação");
    }

    public bool Concluida { get; init; }
    public DateTime DataRegistro { get; init; }

    internal RelatorioAcao(Estudante estudante, AcaoExtensao acao, string descricao, bool concluida)
    {
        Estudante = Validador.ObjetoObrigatorio(estudante, "Estudante do relatório");
        Acao = Validador.ObjetoObrigatorio(acao, "Ação do relatório");
        Descricao = descricao;
        Concluida = concluida;
        DataRegistro = DateTime.Now;
    }

    public override string ToString()
    {
        string status = Concluida ? "Concluída" : "Não concluída";
        return $"{Acao.Descricao} - {Estudante.Nome} - {status}";
    }
}
