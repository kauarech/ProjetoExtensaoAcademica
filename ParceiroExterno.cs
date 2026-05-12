namespace ProjetoExtensaoAcademica;

public class ParceiroExterno
{
    private string _nome = string.Empty;

    public string Nome
    {
        get => _nome;
        init => _nome = Validador.TextoObrigatorio(value, "Nome do parceiro externo");
    }

    public ParceiroExterno(string nome)
    {
        Nome = nome;
    }

    public override string ToString()
    {
        return Nome;
    }
}
