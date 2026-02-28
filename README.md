# 📋 CrudCliente — Sistema de Cadastro de Clientes

> Aplicação **Console** desenvolvida em **C# (.NET 9)** para gerenciamento de clientes com operações completas de CRUD, utilizando **Dapper** como micro-ORM e **SQL Server** como banco de dados.

---

## 🚀 Sobre o Projeto

O **CrudCliente** é um sistema de linha de comando (CLI) que permite ao usuário realizar as quatro operações fundamentais de persistência de dados — **Create, Read, Update e Delete** — sobre um cadastro de clientes armazenado em um banco de dados SQL Server local.

O projeto foi desenvolvido com fins de aprendizado de **Programação Orientada a Objetos (POO)** aplicada na prática com C#, seguindo uma arquitetura simples em camadas.

---

## ✨ Funcionalidades

| Opção | Funcionalidade |
|-------|---------------|
| `1`   | ➕ Cadastrar novo cliente |
| `2`   | 📄 Consultar todos os clientes |
| `3`   | 🗑️ Excluir um cliente pelo ID |
| `4`   | ✏️ Editar os dados de um cliente pelo ID |

---

## 🏗️ Arquitetura do Projeto

O projeto segue uma arquitetura em camadas, separando as responsabilidades em:

```
CrudCliente/
├── Controllers/
│   └── ClienteController.cs   # Lógica de interação com o usuário (input/output)
├── Entities/
│   └── Cliente.cs             # Modelo/Entidade de domínio
├── Repositories/
│   └── ClienteRepository.cs   # Acesso ao banco de dados (queries SQL)
├── Program.cs                 # Ponto de entrada da aplicação
└── SCRIPT.sql                 # Script de criação da tabela no banco de dados
```

### 🔹 Entities (Entidade)
A classe `Cliente` representa o modelo de dados com os seguintes campos:

| Campo          | Tipo       | Descrição                          |
|----------------|------------|-------------------------------------|
| `Id`           | `Guid`     | Identificador único (gerado automaticamente) |
| `Nome`         | `string`   | Nome do cliente                     |
| `Email`        | `string`   | E-mail do cliente                   |
| `Telefone`     | `string`   | Telefone do cliente                 |
| `DataCadastro` | `DateTime` | Data e hora do cadastro (fuso de Brasília) |

### 🔹 Repositories (Repositório)
A classe `ClienteRepository` contém todos os métodos de acesso ao banco de dados:

- `Inserir(Cliente cliente)` — Insere um novo cliente
- `Consultar()` — Retorna todos os clientes ordenados por nome
- `GetClienteById(Guid id)` — Busca um cliente pelo ID
- `Atualizar(Cliente cliente)` — Atualiza os dados de um cliente
- `Exlcuir(Guid id)` — Remove um cliente pelo ID

### 🔹 Controllers (Controlador)
A classe `ClienteController` faz a ponte entre a interface do usuário (console) e o repositório, coletando os dados via `Console.ReadLine()` e chamando o repositório correspondente.

---

## 🛠️ Tecnologias e Bibliotecas Utilizadas

| Tecnologia | Versão | Descrição |
|---|---|---|
| **C#** | — | Linguagem de programação principal |
| **.NET** | 9.0 | Plataforma de desenvolvimento da aplicação |
| **Dapper** | 2.1.66 | Micro-ORM para mapeamento de resultados SQL para objetos C# |
| **Microsoft.Data.SqlClient** | 6.1.4 | Driver oficial de conexão com SQL Server |
| **SQL Server (LocalDB)** | MSSQLLocalDB | Banco de dados relacional utilizado para persistência |

---

## 🗄️ Banco de Dados

O projeto utiliza o **SQL Server LocalDB** (`(localdb)\MSSQLLocalDB`).

A string de conexão padrão é:
```
Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DbCliente;Integrated Security=True;
```

### Estrutura da Tabela

Execute o script `SCRIPT.sql` para criar a tabela no banco de dados:

```sql
CREATE TABLE CLIENTE(
    ID            UNIQUEIDENTIFIER   PRIMARY KEY,
    NOME          VARCHAR(50)        NOT NULL,
    EMAIL         VARCHAR(60)        NOT NULL,
    TELEFONE      VARCHAR(15)        NOT NULL,
    DATACADASTRO  DATETIME2          NOT NULL
);
```

---

## ⚙️ Como Executar o Projeto

### Pré-requisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb) (geralmente instalado com o Visual Studio)
- [Visual Studio 2022+](https://visualstudio.microsoft.com/) ou qualquer editor compatível com C#

### Passo a Passo

1. **Clone o repositório:**
   ```bash
   git clone https://github.com/jacksonigordev/CrudClientes_SQLSERVER.git
   cd CrudClientes_SQLSERVER
   ```

2. **Crie o banco de dados e a tabela:**
   - Abra o **SQL Server Management Studio (SSMS)** ou o **SQL Server Object Explorer** no Visual Studio
   - Conecte-se em `(localdb)\MSSQLLocalDB`
   - Crie um banco de dados chamado `DbCliente`
   - Execute o script contido em `SCRIPT.sql`

3. **Execute a aplicação:**
   ```bash
   cd CrudCliente
   dotnet run
   ```

4. **Siga o menu no console:**
   ```
   SEJA BEM VINDO AO SISTEMA DE CRUD DE CLIENTE!
   Escolha uma opção para seguir:
   1 - Cadastrar Cliente
   2 - Consultar lista de clientes
   3 - Excluir 1 cliente
   4 - Editar 1 cliente
   ```

---

## 📦 Pacotes NuGet

```xml
<PackageReference Include="Dapper" Version="2.1.66" />
<PackageReference Include="Microsoft.Data.SqlClient" Version="6.1.4" />
```

---

## 📚 Conceitos Aplicados

- ✅ **Programação Orientada a Objetos (POO)** — Classes, encapsulamento, instanciamento
- ✅ **Arquitetura em Camadas** — Separação entre Controller, Entity e Repository
- ✅ **Padrão Repository** — Isolamento das operações de banco de dados
- ✅ **Dapper ORM** — Mapeamento de queries SQL diretamente para objetos C#
- ✅ **GUID como chave primária** — Identificadores únicos universais
- ✅ **Tratamento de exceções** — Uso de `try/catch` no cadastro
- ✅ **SQL parametrizado** — Prevenção de SQL Injection com parâmetros `@Nome`, `@Email`, etc.

---

## 🤝 Contato

Desenvolvido por **Jackson Igor**

[![LinkedIn](https://img.shields.io/badge/LinkedIn-0077B5?style=for-the-badge&logo=linkedin&logoColor=white)](https://www.linkedin.com/in/jacksonigordev)

📱 **WhatsApp/Telefone:** [(67) 99290-4453](https://wa.me/5567992904453)

---

> 💡 *Projeto desenvolvido para fins de aprendizado de C# com POO, Dapper e SQL Server.*
