# ProjetoExtensaoAcademica

Trabalho de Programação Orientada a Objetos em C# sobre associações, invariantes, agregação e composição.

## O que o projeto contém

- Classes principais do domínio:
  - `Professor`
  - `Estudante`
  - `ComunidadeAtendida`
  - `AreaTematica`
  - `ProjetoExtensao`
  - `ParceiroExterno`
  - `AcaoExtensao`
  - `RelatorioAcao`
- Associação 1:1 obrigatória entre `ProjetoExtensao`, `Professor`, `ComunidadeAtendida` e `AreaTematica`.
- Associação 1:1 opcional com `ViceCoordenador`.
- Associação 1:N com estudantes participantes.
- Agregação com parceiros externos.
- Composição com ações de extensão e relatórios.
- Propriedades fixas com `init`, como `Nome`, `Titulo`, `Coordenador`, `Comunidade`, `AreaTematica`, `Descricao` e datas de criação/registro.
- Propriedades que mudam durante a execução continuam com `private set`, como `ViceCoordenador` e `Encerrado`.
- Validações com `ArgumentException` e `InvalidOperationException`.
- Demonstração funcional no `Program.cs` com exemplos válidos e inválidos usando `try/catch`.

## Como executar

No terminal, dentro da pasta do projeto, rode:

```bash
dotnet run
```

## Como subir no GitHub

```bash
git init
git add .
git commit -m "Trabalho de POO - Projeto de Extensão Acadêmica"
git branch -M main
git remote add origin https://github.com/SEU-USUARIO/ProjetoExtensaoAcademica.git
git push -u origin main
```

Antes de executar o último comando, crie um repositório vazio no GitHub com o nome `ProjetoExtensaoAcademica`.
