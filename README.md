# 📚 Entity Framework com C# e MySQL

Projeto de estudos utilizando Entity Framework no .NET com MySQL, abordando desde operações básicas de CRUD até conceitos mais avançados como relacionamento entre entidades (1:N), uso de migrations e organização em camadas com Repository Pattern.

---

## 🚀 Tecnologias utilizadas

| Tecnologia | Versão |
|---|---|
| C# / .NET | 8.0 |
| Entity Framework Core | 8.0.0 |
| Pomelo.EntityFrameworkCore.MySql | 8.0.0 |
| MySQL Server | 8.0+ |

---

## 📂 Estrutura do projeto

```
ProjetoEF/
├── Data/
│   └── AppDbContext.cs
├── Models/
│   ├── Estudante.cs
│   ├── Produto.cs
│   ├── Cliente.cs
│   ├── Curso.cs
│   ├── ItemEstoque.cs
│   ├── Professor.cs
│   ├── Pedido.cs
│   └── ItemPedido.cs
├── Repositories/
│   ├── EstudanteRepository.cs
│   ├── ProdutoRepository.cs
│   ├── ClienteRepository.cs
│   ├── CursoRepository.cs
│   ├── ItemEstoqueRepository.cs
│   ├── ProfessorRepository.cs
│   └── PedidoRepository.cs
└── Program.cs
```

- **Models** → Representação das entidades (tabelas do banco)
- **Data** → Configuração do DbContext e conexão com MySQL
- **Repositories** → Regras de acesso a dados (CRUD e consultas)
- **Program.cs** → Execução e testes de todas as funcionalidades

---

## 🧠 Conceitos aplicados

- ORM (Object-Relational Mapper)
- CRUD (Create, Read, Update, Delete)
- Repository Pattern
- Migrations com `dotnet ef`
- Relacionamentos 1:N com navegação e `Include`
- Consultas com filtros, ordenação e agregação (`Sum`, `Where`, `OrderBy`)
- Validação de dados antes de persistir

---

## ⚙️ Como executar o projeto

### 1. Clonar o repositório

```bash
git clone https://github.com/g-faculdade/efcore-mysql-crud.git
```

### 2. Acessar a pasta do projeto

```bash
cd efcore-mysql-crud/ProjetoEF
```

### 3. Instalar a ferramenta dotnet-ef (caso não tenha)

```bash
dotnet tool install --global dotnet-ef --version 8.0.0
export PATH="$HOME/.dotnet/tools:$PATH"
```

### 4. Restaurar dependências

```bash
dotnet restore
```

### 5. Configurar banco de dados

Crie o banco no MySQL:

```sql
CREATE DATABASE escola;
```

Altere a string de conexão no arquivo `Data/AppDbContext.cs` com suas credenciais:

```csharp
var connectionString = "server=localhost;database=escola;user=root;password=SUA_SENHA";
```

### 6. Rodar as migrations

```bash
dotnet ef database update
```

### 7. Executar o projeto

```bash
dotnet run
```

---

## 📌 Funcionalidades implementadas

### Tutorial base
- Cadastro de **Estudantes** com CRUD completo

### Atividades 1 a 4 — Classes simples
| Entidade | Funcionalidades |
|---|---|
| Produto | CRUD + filtro por preço mínimo |
| Cliente | CRUD + validação de email + busca por email |
| Curso | Inserção + filtro por carga horária + ordenação por nome |
| ItemEstoque | Baixa de estoque + proteção contra estoque negativo |

### Atividades 5 e 6 — Relacionamentos 1:N
| Entidades | Funcionalidades |
|---|---|
| Professor → Cursos | Relacionamento 1:N + consulta com `Include` |
| Pedido → ItensPedido | Relacionamento 1:N + consulta com `Include` + cálculo de total |

---

## 🎯 Objetivo

Consolidar o uso do Entity Framework em aplicações C#, simulando cenários reais de persistência de dados e boas práticas de organização de código.

---

## 📝 Observação para o Professor

> Em `Data/AppDbContext.cs` a senha foi deixada em branco pois estava utilizando a senha do meu próprio MySQL local. Para executar o projeto, basta substituir `SUA_SENHA` pela senha configurada no seu ambiente.

---

## 📖 Observações gerais

Projeto desenvolvido para fins de estudo e prática na disciplina de Tópicos Especiais.