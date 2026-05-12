namespace ProjetoExtensaoAcademica;

public class ComunidadeAtendida
{
    private string _nome = string.Empty;

    public string Nome
    {
        get => _nome;
        init => _nome = Validador.TextoObrigatorio(value, "Nome da comunidade atendida");
    }

    public ComunidadeAtendida(string nome)
    {
        Nome = nome;
    }

    public override string ToString()
    {
        return Nome;
    }
}
