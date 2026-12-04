# Gerenciador de Tarefas API

API REST desenvolvida em C# e .NET para o gerenciamento completo de tarefas (CRUD), utilizando Entity Framework Core com persistência em banco de dados local SQLite.

---

## Tecnologias Utilizadas

* **.NET 10** / **C#**
* **ASP.NET Core Web API**
* **Entity Framework Core**
* **SQLite**
* **Swagger**
* **xUnit**

---

## Como Executar o Projeto

### Pré-requisitos
- [.NET SDK 10.0 ou superior](https://microsoft.com) instalado.
- Visual Studio 2022/2026 ou VS Code.

ou

- Docker

## Inicial

1. Clone o repositório:
   ```bash
   git clone https://github.com/swshadows/GerenciadorTarefasApi.git
   cd GerenciadorTarefasApi
   ```

### Opção 1: Via terminal


2. Restaure as dependências do projeto:
   ```bash
   dotnet restore
   ```

3. Aplique as Migrations para criar/atualizar o banco de dados SQLite local:
   ```bash
   dotnet ef database update --project GerenciadorTarefasApi
   ```

4. Execute a aplicação:
   ```bash
   dotnet run --project GerenciadorTarefasApi
   ```

5. Acesse a documentação interativa do **Swagger** no navegador:
   - `http://localhost:5039/swagger` (ou `https://localhost:7285/swagger`)

### Opção 2: Via Docker

1. Rode o comando para construir a imagem:
   ```bash
   docker build -t gerenciador-tarefas-api .
   ```

2. Inicie o contêiner mapeando a porta local:
   ```bash
   docker run -d -p 8080:8080 --name tarefas-container gerenciador-tarefas-api
   ```

3. Acesse o **Swagger** no navegador:
   * `http://localhost:8080/swagger`

### Executando os Testes Unitários

Para rodar a suíte de testes automatizados com xUnit:
```bash
dotnet test
```

---

## Endpoints Disponíveis

| Método | Rota | Descrição |
| :--- | :--- | :--- |
| `GET` | `/api/tarefas` | Lista todas as tarefas cadastradas |
| `GET` | `/api/tarefas/{id}` | Consulta uma tarefa específica pelo ID |
| `POST` | `/api/tarefas` | Cria uma nova tarefa (status inicial: `Pendente`) |
| `PUT` | `/api/tarefas/{id}` | Atualiza título, descrição e status de uma tarefa |
| `PATCH` | `/api/tarefas/{id}/status` | Altera exclusivamente o status de uma tarefa |
| `DELETE` | `/api/tarefas/{id}` | Exclui uma tarefa pelo ID |

**Valores de `StatusTarefa`:**
- `0` = Pendente
- `1` = EmAndamento
- `2` = Concluida

---

## Estrutura do Projeto

```text
├── GerenciadorTarefasApi/
│   ├── Controllers/       # Controladores REST responsáveis pelas rotas e respostas HTTP
│   ├── Data/              # Contexto do Entity Framework Core (AppDbContext)
│   ├── DTOs/              # Objetos de transferência e validação de entrada de dados
│   ├── Migrations/        # Histórico de versionamento do esquema do banco de dados
│   ├── Models/            # Entidades de domínio (Tarefa) e enumerações (StatusTarefa)
│   ├── Services/          # Camada de regras de negócio e acesso aos dados (ITarefaService)
│   └── Program.cs         # Configuração de serviços, injeção de dependência e pipeline HTTP
├── GerenciadorTarefasApi.Tests/
│   └── TarefaServiceTests.cs  # Testes unitários isolados utilizando SQLite em memória
├── Dockerfile             # Configuração multi-stage para build e execução em contêiner
└── README.md              # Documentação do projeto
```

---

## Decisões Técnicas

- **Separação em Camadas (Controller → Service → DbContext):** Os controladores lidam apenas com o protocolo HTTP e códigos de status (`200`, `201`, `204`, `400`, `404`), enquanto toda a lógica de manipulação de dados fica isolada na camada `Services`.
- **Uso de DTOs e Data Annotations:** Foram criados DTOs específicos (`CriarTarefaDto`, `AtualizarTarefaDto`, `AtualizarStatusDto`) com validações nativas (`[Required]`, `[MaxLength]`, `[EnumDataType]`) para proteger a entidade de domínio e impedir a entrada de valores inválidos.
- **Endpoint dedicado (`PATCH`) para Status:** Além da edição completa via `PUT`, foi disponibilizado um endpoint `PATCH /api/tarefas/{id}/status` para atender especificamente à alteração rápida de status sem exigir o reenvio de todos os campos da tarefa.
- **SQLite com Migrations:** Escolha alinhada ao requisito de banco local leve, garantindo portabilidade e rastreabilidade da estrutura das tabelas via código.
- **Testes Unitários com SQLite In-Memory:** Os testes do `TarefaService` utilizam bancos efêmeros em memória RAM (`DataSource=:memory:`), assegurando isolamento total entre cada caso de teste sem depender do arquivo físico de desenvolvimento.

---

## Melhorias Futuras

- [ ] Adicionar paginação (`page`, `pageSize`) e filtro por `Status` no endpoint `GET /api/tarefas`.
- [ ] Implementar Middleware centralizado para padronizar respostas de erro inesperados.
- [ ] Integrar ferramentas para monitoramento em produção.
- [x] Adicionar `Dockerfile` e `docker-compose.yml` para facilitar a implantação em qualquer ambiente.
