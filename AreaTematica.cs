namespace ProjetoExtensaoAcademica;

public class AreaTematica
{
    private string _nome = string.Empty;

    public string Nome
    {
        get => _nome;
        init => _nome = Validador.TextoObrigatorio(value, "Nome da área temática");
    }

    public AreaTematica(string nome)
    {
        Nome = nome;
    }

    public override string ToString()
    {
        return Nome;
    }
}
