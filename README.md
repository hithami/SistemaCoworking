# Sistema de Agendamento de Salas — Coworking

Sistema desktop desenvolvido em **C# Windows Forms** com banco de dados **PostgreSQL** para gerenciamento de salas e agendamentos de um espaço coworking.

![Menu](docs/menu.png)

---

## Sumário

* [Sobre o projeto](#-sobre-o-projeto)
* [Telas](#️-telas)
* [Tecnologias](#️-tecnologias)
* [Quick Start](#-quick-start)
* [Banco de dados](#️-banco-de-dados)
* [Estrutura do projeto](#-estrutura-do-projeto)
* [Funcionalidades](#️-funcionalidades)
* [Regras de negócio](#-regras-de-negócio)

---

## 📌 Sobre o projeto

Aplicação desktop que permite o cadastro e gerenciamento de salas e agendamentos de um espaço coworking. O sistema garante que não haja sobreposição de agendamentos, registra todas as operações em log e impede a exclusão de salas com agendamentos futuros.

O projeto foi desenvolvido seguindo uma arquitetura em camadas (Models, Repositories, Forms), separando responsabilidades e evitando código espaguete.

- **Status:** Concluído

---

## Telas

### Menu principal
![Menu](docs/menu.png)

### Gerenciamento de salas
![Salas](docs/salas.png)

### Agendamentos
![Agendamentos](docs/agendamentos.png)

---

## Tecnologias

- **C#** — linguagem principal
- **.NET 8** — framework
- **Windows Forms** — interface desktop
- **PostgreSQL** — banco de dados
- **Npgsql** — biblioteca de conexão com PostgreSQL

---

## Quick Start

### Pré-requisitos

- [Visual Studio 2022](https://visualstudio.microsoft.com/)
- [PostgreSQL](https://www.postgresql.org/download/) (porta padrão 5432)
- [.NET 8](https://dotnet.microsoft.com/en-us/download)

### Passo a passo

**1. Clone o repositório**
```bash
git clone https://github.com/hithami/SistemaCoworking.git
```

**2. Configure o banco de dados**

Abra o pgAdmin ou seu cliente PostgreSQL, crie um banco chamado `sistema_coworking` e execute o script:
```
banco.sql
```

**3. Configure a conexão**

Em `CoworkingTeste/Conexao.cs`, substitua `SUA_SENHA` pela sua senha do PostgreSQL:
```csharp
private string stringConexao =
    "Host=localhost;Port=5432;Username=postgres;Password=SUA_SENHA;Database=sistema_coworking";
```

**4. Rode o projeto**

Abra a solution `CoworkingTeste.sln` no Visual Studio 2022 e pressione `F5`.

---

## Banco de dados

### Tabelas

| Tabela | Descrição |
|--------|-----------|
| `sala` | Cadastro de salas do coworking |
| `agendamento` | Agendamentos vinculados às salas |
| `log_operacao` | Log automático de todas as operações |

### Triggers e funções

| Nome | Descrição |
|------|-----------|
| `funcao_log` | Registra INSERT, UPDATE e DELETE automaticamente na tabela de log |
| `funcao_horario` | Impede sobreposição de agendamentos na mesma sala |
| `funcao_block_exclusao` | Impede exclusão de sala com agendamento futuro |

---

## Estrutura do projeto

```
SistemaCoworking/
├── CoworkingTeste/
│   ├── Forms/
│   │   ├── FormAgendamento/
│   │   │   └── FormAgendamento.cs
│   │   ├── FormMenu/
│   │   │   └── FormMenu.cs
│   │   └── FormSala/
│   │       └── FormSala.cs
│   │
│   ├── Models/
│   │   ├── Agendamento.cs
│   │   └── Sala.cs
│   │
│   ├── Repositories/
│   │   ├── AgendamentoRepository.cs
│   │   └── SalaRepository.cs
│   │
│   ├── Conexao.cs
│   └── Program.cs
│
├── docs/
│   ├── menu.png
│   ├── salas.png
│   └── agendamentos.png
│
├── banco.sql
└── README.md
```

---

## Funcionalidades

### Salas
- ✅ Cadastrar sala
- ✅ Listar salas
- ✅ Editar sala
- ✅ Excluir sala

### Agendamentos
- ✅ Criar agendamento vinculado a uma sala
- ✅ Listar agendamentos com nome da sala
- ✅ Excluir agendamento

---

## Regras de negócio

Todas as validações são executadas no banco de dados via triggers e constraints:

- ✅ Todos os campos são obrigatórios
- ✅ Nome da sala não pode se repetir
- ✅ Data/hora final deve ser maior que a inicial
- ✅ Não é permitida sobreposição de agendamentos para a mesma sala
- ✅ Não é permitida a exclusão de uma sala com agendamento futuro
- ✅ Todas as operações (INSERT, UPDATE, DELETE) são registradas automaticamente na tabela de log

---

Desenvolvido por [@hithami](https://github.com/hithami)
