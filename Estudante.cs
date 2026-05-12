namespace ProjetoExtensaoAcademica;

public class Estudante
{
    private string _nome = string.Empty;

    public string Nome
    {
        get => _nome;
        init => _nome = Validador.TextoObrigatorio(value, "Nome do estudante");
    }

    public Estudante(string nome)
    {
        Nome = nome;
    }

    public override string ToString()
    {
        return Nome;
    }
}
