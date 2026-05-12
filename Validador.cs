namespace ProjetoExtensaoAcademica;

public static class Validador
{
    public static string TextoObrigatorio(string valor, string nomeCampo)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ArgumentException($"{nomeCampo} é obrigatório.");
        }

        return valor.Trim();
    }

    public static T ObjetoObrigatorio<T>(T? objeto, string nomeCampo) where T : class
    {
        if (objeto is null)
        {
            throw new ArgumentException($"{nomeCampo} é obrigatório.");
        }

        return objeto;
    }
}
