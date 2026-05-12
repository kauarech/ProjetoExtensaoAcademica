namespace ProjetoExtensaoAcademica;

public class ProjetoExtensao
{
    private readonly List<Estudante> _participantes = new();
    private readonly List<ParceiroExterno> _parceiros = new();
    private readonly List<AcaoExtensao> _acoes = new();
    private readonly List<RelatorioAcao> _relatorios = new();

    private string _titulo = string.Empty;
    private Professor _coordenador = null!;
    private ComunidadeAtendida _comunidade = null!;
    private AreaTematica _areaTematica = null!;

    public string Titulo
    {
        get => _titulo;
        init => _titulo = Validador.TextoObrigatorio(value, "Título do projeto");
    }

    public Professor Coordenador
    {
        get => _coordenador;
        init => _coordenador = Validador.ObjetoObrigatorio(value, "Professor coordenador");
    }

    public Professor? ViceCoordenador { get; private set; }

    public ComunidadeAtendida Comunidade
    {
        get => _comunidade;
        init => _comunidade = Validador.ObjetoObrigatorio(value, "Comunidade atendida");
    }

    public AreaTematica AreaTematica
    {
        get => _areaTematica;
        init => _areaTematica = Validador.ObjetoObrigatorio(value, "Área temática");
    }

    public DateTime DataCriacao { get; init; }
    public bool Encerrado { get; private set; }

    public IReadOnlyCollection<Estudante> Participantes => _participantes.AsReadOnly();
    public IReadOnlyCollection<ParceiroExterno> Parceiros => _parceiros.AsReadOnly();
    public IReadOnlyCollection<AcaoExtensao> Acoes => _acoes.AsReadOnly();
    public IReadOnlyCollection<RelatorioAcao> Relatorios => _relatorios.AsReadOnly();

    public ProjetoExtensao(
        string titulo,
        Professor coordenador,
        ComunidadeAtendida comunidade,
        AreaTematica areaTematica)
    {
        Titulo = titulo;
        Coordenador = coordenador;
        Comunidade = comunidade;
        AreaTematica = areaTematica;
        DataCriacao = DateTime.Today;
        Encerrado = false;
    }

    public void DefinirViceCoordenador(Professor professor)
    {
        ValidarProjetoAberto();

        professor = Validador.ObjetoObrigatorio(professor, "Professor vice-coordenador");

        if (ReferenceEquals(professor, Coordenador))
        {
            throw new InvalidOperationException("O vice-coordenador não pode ser o mesmo professor coordenador.");
        }

        ViceCoordenador = professor;
    }

    public void AdicionarParticipante(Estudante estudante)
    {
        ValidarProjetoAberto();

        estudante = Validador.ObjetoObrigatorio(estudante, "Estudante participante");

        if (_participantes.Contains(estudante))
        {
            throw new InvalidOperationException("Este estudante já participa do projeto.");
        }

        _participantes.Add(estudante);
    }

    public void RemoverParticipante(Estudante estudante)
    {
        ValidarProjetoAberto();

        estudante = Validador.ObjetoObrigatorio(estudante, "Estudante participante");

        if (!_participantes.Contains(estudante))
        {
            throw new InvalidOperationException("Este estudante não está associado ao projeto.");
        }

        bool possuiAcaoObrigatoria = _acoes.Any(acao => acao.Obrigatoria);

        if (possuiAcaoObrigatoria && _participantes.Count == 1)
        {
            throw new InvalidOperationException("Não é possível remover o último participante de um projeto que já possui ação obrigatória.");
        }

        _participantes.Remove(estudante);
    }

    public void AdicionarParceiro(ParceiroExterno parceiro)
    {
        ValidarProjetoAberto();

        parceiro = Validador.ObjetoObrigatorio(parceiro, "Parceiro externo");

        if (_parceiros.Contains(parceiro))
        {
            throw new InvalidOperationException("Este parceiro externo já está associado ao projeto.");
        }

        _parceiros.Add(parceiro);
    }

    public void RemoverParceiro(ParceiroExterno parceiro)
    {
        ValidarProjetoAberto();

        parceiro = Validador.ObjetoObrigatorio(parceiro, "Parceiro externo");

        if (!_parceiros.Contains(parceiro))
        {
            throw new InvalidOperationException("Este parceiro externo não está associado ao projeto.");
        }

        _parceiros.Remove(parceiro);
    }

    public AcaoExtensao AdicionarAcao(string descricao, DateTime dataPrevista, bool obrigatoria)
    {
        ValidarProjetoAberto();

        descricao = Validador.TextoObrigatorio(descricao, "Descrição da ação de extensão");

        if (dataPrevista.Date < DataCriacao.Date)
        {
            throw new ArgumentException("A data prevista da ação não pode ser anterior à data de criação do projeto.");
        }

        if (_acoes.Any(acao => string.Equals(acao.Descricao, descricao, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Já existe uma ação com essa descrição no projeto.");
        }

        AcaoExtensao acao = new(descricao, dataPrevista, obrigatoria);
        _acoes.Add(acao);
        return acao;
    }

    public RelatorioAcao RegistrarRelatorio(Estudante estudante, AcaoExtensao acao, string descricao, bool concluida)
    {
        ValidarProjetoAberto();

        estudante = Validador.ObjetoObrigatorio(estudante, "Estudante do relatório");
        acao = Validador.ObjetoObrigatorio(acao, "Ação do relatório");
        descricao = Validador.TextoObrigatorio(descricao, "Texto do relatório da ação");

        if (!_participantes.Contains(estudante))
        {
            throw new InvalidOperationException("O estudante informado não participa deste projeto.");
        }

        if (!_acoes.Contains(acao))
        {
            throw new InvalidOperationException("A ação informada não pertence a este projeto.");
        }

        bool jaRegistrou = _relatorios.Any(relatorio =>
            ReferenceEquals(relatorio.Estudante, estudante) && ReferenceEquals(relatorio.Acao, acao));

        if (jaRegistrou)
        {
            throw new InvalidOperationException("Este estudante já registrou relatório para esta ação.");
        }

        RelatorioAcao relatorio = new(estudante, acao, descricao, concluida);
        _relatorios.Add(relatorio);
        return relatorio;
    }

    public void Encerrar()
    {
        if (Encerrado)
        {
            throw new InvalidOperationException("O projeto já está encerrado.");
        }

        ValidarAssociacoesObrigatorias();
        ValidarViceCoordenador();
        ValidarParticipantesParaEncerramento();
        ValidarParceirosSemDuplicidade();
        ValidarAcoesParaEncerramento();

        Encerrado = true;
    }

    public double CalcularPercentualAcoesConcluidas()
    {
        if (!Encerrado)
        {
            throw new InvalidOperationException("O percentual de ações concluídas só pode ser consultado após o encerramento do projeto.");
        }

        if (_acoes.Count == 0)
        {
            return 0;
        }

        int quantidadeConcluida = _acoes.Count(acao =>
            _relatorios.Any(relatorio => ReferenceEquals(relatorio.Acao, acao) && relatorio.Concluida));

        return quantidadeConcluida * 100.0 / _acoes.Count;
    }

    private void ValidarProjetoAberto()
    {
        if (Encerrado)
        {
            throw new InvalidOperationException("Não é possível alterar um projeto encerrado.");
        }
    }

    private void ValidarAssociacoesObrigatorias()
    {
        Validador.ObjetoObrigatorio(Coordenador, "Professor coordenador");
        Validador.ObjetoObrigatorio(Comunidade, "Comunidade atendida");
        Validador.ObjetoObrigatorio(AreaTematica, "Área temática");
    }

    private void ValidarViceCoordenador()
    {
        if (ViceCoordenador is not null && ReferenceEquals(ViceCoordenador, Coordenador))
        {
            throw new InvalidOperationException("O vice-coordenador não pode ser igual ao coordenador.");
        }
    }

    private void ValidarParticipantesParaEncerramento()
    {
        if (_participantes.Count == 0)
        {
            throw new InvalidOperationException("O projeto precisa ter pelo menos um estudante participante para ser encerrado.");
        }

        if (_participantes.Distinct().Count() != _participantes.Count)
        {
            throw new InvalidOperationException("O projeto possui estudantes participantes duplicados.");
        }
    }

    private void ValidarParceirosSemDuplicidade()
    {
        if (_parceiros.Distinct().Count() != _parceiros.Count)
        {
            throw new InvalidOperationException("O projeto possui parceiros externos duplicados.");
        }
    }

    private void ValidarAcoesParaEncerramento()
    {
        if (!_acoes.Any(acao => acao.Obrigatoria))
        {
            throw new InvalidOperationException("O projeto precisa ter pelo menos uma ação obrigatória para ser encerrado.");
        }

        bool possuiAcaoDuplicada = _acoes
            .GroupBy(acao => acao.Descricao, StringComparer.OrdinalIgnoreCase)
            .Any(grupo => grupo.Count() > 1);

        if (possuiAcaoDuplicada)
        {
            throw new InvalidOperationException("O projeto possui ações de extensão duplicadas.");
        }

        bool existeObrigatoriaSemRelatorio = _acoes
            .Where(acao => acao.Obrigatoria)
            .Any(acao => !_relatorios.Any(relatorio => ReferenceEquals(relatorio.Acao, acao)));

        if (existeObrigatoriaSemRelatorio)
        {
            throw new InvalidOperationException("Todas as ações obrigatórias precisam ter relatório registrado antes do encerramento.");
        }
    }
}
