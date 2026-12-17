# Validações de Testes Unitários com C # #

![C#](https://img.shields.io/badge/C%23-.NET%2010-purple)
![.NET](https://img.shields.io/badge/.NET-10-blueviolet)
![xUnit](https://img.shields.io/badge/Tests-xUnit-green)
![Status](https://img.shields.io/badge/Status-Concluído-success)

## Sobre o projeto ##

Este projeto foi desenvolvido como parte da trilha de estudos de .NET da Digital Innovation One (DIO).

O objetivo é aplicar conhecimentos de testes unitários com C#, utilizando o framework xUnit para implementar e verificar validações de dados de usuários.

A aplicação foi estruturada para demonstrar a importância dos testes automatizados na identificação de comportamentos inesperados e na melhoria da qualidade do software.

## Objetivos do projeto ##

- Desenvolver validações utilizando C#.
- Aplicar conceitos de testes unitários.
- Implementar testes para diferentes cenários.
- Verificar entradas válidas e inválidas.
- Utilizar testes parametrizados com xUnit.
- Praticar organização de soluções .NET.

## Tecnologias utilizadas ##

| Tecnologia | Finalidade |
| --- | --- |
| C# | Linguagem de programação |
| .NET 10 | Plataforma de desenvolvimento |
| xUnit | Framework de testes unitários |
| PowerShell | Terminal e gerenciamento do projeto |
| Git | Controle de versão |

## Funcionalidades implementadas ##

### 1. Validação de nome ###

- Verifica se o nome foi informado.
- Exige pelo menos três caracteres.
- Desconsidera espaços nas extremidades para a contagem.

### 2. Validação de e-mail ###

- Verifica se o campo está preenchido.
- Analisa a estrutura do endereço.
- Rejeita endereços considerados inválidos pela implementação.

### 3. Validação de idade ###

- Estabelece 18 anos como idade mínima.
- Aceita idades iguais ou superiores a 18 anos.
- Rejeita idades inferiores ao limite.

## Estrutura do projeto ##

```text
Validações de Testes Unitários com C#/
│
├── ValidacoesTestesUnitarios/
│   ├── ValidadorUsuario.cs
│   ├── Class1.cs
│   └── ValidacoesTestesUnitarios.csproj
│
├── ValidacoesTestesUnitarios.Tests/
│   ├── UnitTest1.cs
│   └── ValidacoesTestesUnitarios.Tests.csproj
│
├── ValidacoesTestesUnitarios.sln
└── README.md
```

## Como executar o projeto ##

### Pré-requisitos ###

- Windows ou sistema operacional compatível.
- .NET SDK 10.
- PowerShell.

### 1. Restaurar dependências ###

```powershell
dotnet restore
```

### 2. Compilar a solução ###

```powershell
dotnet build
```

### 3. Executar os testes unitários ###

```powershell
dotnet test
```

## Resultados dos testes ##

O projeto possui 25 casos de testes automatizados, distribuídos entre três categorias.

| Categoria | Quantidade |
| --- | ---: |
| Validação de nome | 7 |
| Validação de e-mail | 13 |
| Validação de idade | 5 |
| **Total** | **25** |

### Última execução confirmada ###

- Total de testes: 25
- Testes aprovados: 25
- Testes com falha: 0
- Testes ignorados: 0

**Resultado: 100% dos testes aprovados.**

## Conhecimentos desenvolvidos ##

Durante o desenvolvimento foram praticados:

- Criação de soluções e projetos .NET.
- Desenvolvimento de classes em C#.
- Referenciamento entre projetos.
- Implementação de validações.
- Testes unitários com xUnit.
- Utilização de `[Theory]` e `[InlineData]`.
- Execução e análise de testes automatizados.
- Organização de projetos para portfólio.

## Evidências de execução ##

Os resultados dos testes podem ser registrados por meio de capturas de tela do terminal, demonstrando a execução e a aprovação dos 25 casos de teste.

Projeto desenvolvido como parte da trilha .NET da Digital Innovation One (DIO).

**Desenvolvido com C#, .NET 10 e xUnit.**

⭐ Obrigada por visitar este projeto!
