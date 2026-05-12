using ProjetoExtensaoAcademica;

Console.OutputEncoding = System.Text.Encoding.UTF8;

static void MostrarTentativaInvalida(string titulo, Action acao)
{
    try
    {
        acao();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Tentativa inválida] {titulo}: {ex.Message}");
    }
}

Console.WriteLine("=== Sistema de Projeto de Extensão Acadêmica ===\n");

Professor coordenador = new("Professor Carlos Almeida");
Professor vice = new("Professora Mariana Costa");
Professor outroProfessor = new("Professor João Lima");

ComunidadeAtendida comunidade = new("Comunidade Vila Esperança");
AreaTematica area = new("Educação e Tecnologia");

Estudante estudante1 = new("Ana Souza");
Estudante estudante2 = new("Bruno Martins");
Estudante estudanteFora = new("Clara Oliveira");

ParceiroExterno parceiro1 = new("Escola Municipal Central");
ParceiroExterno parceiro2 = new("Associação de Moradores");
ParceiroExterno parceiroFora = new("Empresa Social Futuro");

ProjetoExtensao projeto = new(
    "Inclusão Digital na Comunidade",
    coordenador,
    comunidade,
    area);

projeto.DefinirViceCoordenador(vice);

projeto.AdicionarParticipante(estudante1);
projeto.AdicionarParticipante(estudante2);

projeto.AdicionarParceiro(parceiro1);
projeto.AdicionarParceiro(parceiro2);

AcaoExtensao acao1 = projeto.AdicionarAcao(
    "Diagnóstico inicial da comunidade",
    DateTime.Today.AddDays(7),
    true);

AcaoExtensao acao2 = projeto.AdicionarAcao(
    "Oficina prática de informática",
    DateTime.Today.AddDays(14),
    true);

AcaoExtensao acao3 = projeto.AdicionarAcao(
    "Apresentação de resultados",
    DateTime.Today.AddDays(30),
    false);

ProjetoExtensao outroProjeto = new(
    "Projeto de Leitura Comunitária",
    outroProfessor,
    new ComunidadeAtendida("Comunidade Jardim Novo"),
    new AreaTematica("Cultura"));

AcaoExtensao acaoDeOutroProjeto = outroProjeto.AdicionarAcao(
    "Roda de leitura",
    DateTime.Today.AddDays(5),
    true);

Console.WriteLine("Projeto criado com sucesso!");
Console.WriteLine($"Título: {projeto.Titulo}");
Console.WriteLine($"Coordenador: {projeto.Coordenador}");
Console.WriteLine($"Vice-coordenador: {projeto.ViceCoordenador}");
Console.WriteLine($"Comunidade: {projeto.Comunidade}");
Console.WriteLine($"Área temática: {projeto.AreaTematica}\n");

MostrarTentativaInvalida("definir o coordenador como vice-coordenador", () =>
{
    projeto.DefinirViceCoordenador(coordenador);
});

MostrarTentativaInvalida("adicionar estudante participante duplicado", () =>
{
    projeto.AdicionarParticipante(estudante1);
});

MostrarTentativaInvalida("adicionar parceiro externo duplicado", () =>
{
    projeto.AdicionarParceiro(parceiro1);
});

MostrarTentativaInvalida("registrar relatório para estudante que não participa", () =>
{
    projeto.RegistrarRelatorio(estudanteFora, acao1, "Relatório de estudante não participante.", true);
});

MostrarTentativaInvalida("registrar relatório para ação que não pertence ao projeto", () =>
{
    projeto.RegistrarRelatorio(estudante1, acaoDeOutroProjeto, "Relatório de ação externa.", true);
});

MostrarTentativaInvalida("criar objeto com texto obrigatório vazio", () =>
{
    _ = new ParceiroExterno("   ");
});

MostrarTentativaInvalida("remover parceiro que não está associado ao projeto", () =>
{
    projeto.RemoverParceiro(parceiroFora);
});

MostrarTentativaInvalida("consultar percentual antes do encerramento", () =>
{
    double percentual = projeto.CalcularPercentualAcoesConcluidas();
    Console.WriteLine(percentual);
});

MostrarTentativaInvalida("encerrar projeto sem relatório em ação obrigatória", () =>
{
    ProjetoExtensao projetoSemRelatorio = new(
        "Projeto Sem Relatório",
        new Professor("Professor Teste"),
        new ComunidadeAtendida("Comunidade Teste"),
        new AreaTematica("Saúde"));

    Estudante participante = new("Participante Teste");
    projetoSemRelatorio.AdicionarParticipante(participante);
    projetoSemRelatorio.AdicionarAcao("Ação obrigatória sem relatório", DateTime.Today.AddDays(2), true);
    projetoSemRelatorio.Encerrar();
});

Console.WriteLine("\nRegistrando relatórios válidos...");

projeto.RegistrarRelatorio(
    estudante1,
    acao1,
    "Foi realizado o diagnóstico inicial junto aos moradores da comunidade.",
    true);

projeto.RegistrarRelatorio(
    estudante2,
    acao2,
    "Foi realizada uma oficina prática de informática básica.",
    true);

projeto.RegistrarRelatorio(
    estudante1,
    acao3,
    "A apresentação de resultados ainda será complementada posteriormente.",
    false);

Console.WriteLine("Relatórios registrados com sucesso.\n");

projeto.Encerrar();
Console.WriteLine("Projeto encerrado com sucesso!");

Console.WriteLine($"Participantes: {projeto.Participantes.Count}");
Console.WriteLine($"Parceiros externos: {projeto.Parceiros.Count}");
Console.WriteLine($"Ações de extensão: {projeto.Acoes.Count}");
Console.WriteLine($"Relatórios: {projeto.Relatorios.Count}");
Console.WriteLine($"Percentual de ações concluídas: {projeto.CalcularPercentualAcoesConcluidas():F2}%\n");

MostrarTentativaInvalida("adicionar ação depois do projeto encerrado", () =>
{
    projeto.AdicionarAcao("Nova ação após encerramento", DateTime.Today.AddDays(40), false);
});
