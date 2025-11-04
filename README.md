# TaskManager API

Sistema de gerenciamento de tarefas desenvolvido em .NET 8 com arquitetura em camadas, seguindo boas práticas de desenvolvimento e padrões REST.

## Arquitetura

O projeto está organizado em 4 camadas principais:

- **TaskManager.Api**: Controllers e configuração da API REST
- **TaskManager.Application**: Services e DTOs (lógica de negócio)
- **TaskManager.Infrastructure**: Repositórios e acesso a dados (Entity Framework Core)
- **TaskManager.Domain**: Entidades e enums do domínio
- **TaskManager.Tests**: Testes unitários com xUnit e Moq

## Funcionalidades

### Entidades Principais
- **Projetos**: Agrupam tarefas por usuário
- **Tarefas**: Unidades de trabalho com status, prioridade e vencimento
- **Comentários**: Comentários em tarefas
- **Histórico**: Rastreamento de alterações nas tarefas

### Regras de Negócio Implementadas
1. **Limite de Tarefas**: Máximo 20 tarefas por projeto
2. **Prioridade Imutável**: Não é possível alterar a prioridade após criação
3. **Remoção de Projetos**: Bloqueada se houver tarefas pendentes/em andamento
4. **Histórico Automático**: Todas as alterações são registradas
5. **Relatórios Restritos**: Apenas gerentes podem acessar relatórios

## Instruções de Execução

### Pré-requisitos
- .NET 8 SDK
- SQL Server ou LocalDB
- Docker (opcional)

### Execução Local

1. **Clone o repositório**
```bash
git clone <repository-url>
cd TaskManager
```

2. **Restaurar dependências**
```bash
dotnet restore
```

3. **Configurar banco de dados**
   - Ajuste a connection string em `TaskManager.Api/appsettings.json`
   - Execute as migrations:
```bash
cd TaskManager.Api
dotnet ef database update
```
   - **Alternativa**: Execute o script SQL em `database/schema.sql` diretamente no SQL Server

4. **Executar a aplicação**
```bash
dotnet run --project TaskManager.Api
```

A API estará disponível em: `https://localhost:7000` ou `http://localhost:5000`

### Execução com Docker

1. **Usando Docker Compose (recomendado)**
```bash
docker-compose up -d
```

2. **Executar migrations no container**
```bash
docker-compose exec taskmanager-api dotnet ef database update
```

A API estará disponível em: `http://localhost:8080`

## Endpoints da API

### Projetos
| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/projects?ownerUserId={id}` | Lista projetos do usuário |
| GET | `/api/projects/{id}` | Obtém projeto específico |
| POST | `/api/projects` | Cria novo projeto |
| DELETE | `/api/projects/{id}` | Remove projeto |

### Tarefas
| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/projects/{projectId}/tasks` | Lista tarefas do projeto |
| GET | `/api/tasks/{id}` | Obtém tarefa específica |
| POST | `/api/projects/{projectId}/tasks` | Cria nova tarefa |
| PUT | `/api/tasks/{id}` | Atualiza tarefa |
| DELETE | `/api/tasks/{id}` | Remove tarefa |

### Comentários e Histórico
| Método | Endpoint | Descrição |
|--------|----------|-----------|
| POST | `/api/tasks/{taskId}/comments` | Adiciona comentário |
| GET | `/api/tasks/{taskId}/history` | Obtém histórico da tarefa |

### Relatórios
| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/reports/performance/average-completed-tasks-30-days` | Relatório de desempenho |

## Headers Necessários

### Para operações de tarefas:
```
X-User-Id: 1
```

### Para relatórios (apenas gerentes):
```
X-Role: Manager
```

## Exemplos de Uso

### Criar Projeto
```json
POST /api/projects
{
  "name": "Projeto Exemplo",
  "description": "Descrição do projeto",
  "ownerUserId": 1
}
```

### Criar Tarefa
```json
POST /api/projects/1/tasks
{
  "title": "Implementar funcionalidade X",
  "description": "Descrição detalhada",
  "dueDate": "2024-12-31T23:59:59",
  "priority": 2
}
```

### Atualizar Tarefa
```json
PUT /api/tasks/1
Headers: X-User-Id: 1
{
  "title": "Título atualizado",
  "description": "Nova descrição",
  "status": 2,
  "dueDate": "2024-12-31T23:59:59"
}
```

## Testes

Execute os testes unitários:
```bash
dotnet test
```

Os testes cobrem as principais regras de negócio:
- Limite de 20 tarefas por projeto
- Validação de remoção de projetos
- Registro automático de histórico
- Criação de comentários

## Fase 2 - Perguntas para o Product Owner

1. **Notificações**: Devemos implementar notificações automáticas para tarefas próximas do vencimento?
2. **SLA**: Há necessidade de definir SLAs específicos por tipo de tarefa ou prioridade?
3. **Integração**: A API precisa se integrar com sistemas externos (email, Slack, etc.)?
4. **Paginação**: Qual o volume esperado de dados? Precisamos implementar paginação nos endpoints?
5. **Filtros**: Quais filtros avançados são necessários (por status, data, usuário, etc.)?
6. **Anexos**: Tarefas devem suportar anexos de arquivos?
7. **Subtarefas**: Há necessidade de hierarquia de tarefas (tarefas pai/filho)?
8. **Permissões**: Além de gerente/usuário, há outros níveis de permissão?
9. **Auditoria**: Precisamos de logs detalhados de todas as operações?
10. **Backup**: Qual a estratégia de backup e recuperação de dados?

## Fase 3 - Melhorias Futuras

### Arquitetura e Padrões
- **CQRS + MediatR**: Separar comandos de consultas para melhor escalabilidade
- **Domain-Driven Design**: Implementar agregados e value objects mais robustos
- **Event Sourcing**: Para histórico mais detalhado e auditoria completa

### Observabilidade
- **Logging Estruturado**: Implementar Serilog com correlationId
- **Métricas**: Integrar com Prometheus/Grafana
- **Health Checks**: Monitoramento da saúde da aplicação
- **Distributed Tracing**: OpenTelemetry para rastreamento de requests

### Performance e Escalabilidade
- **Cache**: Redis para cache de consultas frequentes
- **Filas**: Azure Service Bus/RabbitMQ para processamento assíncrono
- **Database**: Implementar read replicas e particionamento
- **CDN**: Para servir assets estáticos

### Segurança
- **Autenticação**: JWT com refresh tokens
- **Autorização**: Policies baseadas em claims
- **Rate Limiting**: Proteção contra abuso da API
- **HTTPS**: Certificados SSL/TLS obrigatórios

### Deploy e DevOps
- **CI/CD**: Azure DevOps ou GitHub Actions
- **Infrastructure as Code**: Terraform ou ARM templates
- **Kubernetes**: Para orquestração de containers
- **Monitoring**: Application Insights ou similar

### Funcionalidades
- **API Versioning**: Suporte a múltiplas versões da API
- **GraphQL**: Endpoint alternativo para consultas flexíveis
- **Webhooks**: Notificações em tempo real para sistemas externos
- **Bulk Operations**: Operações em lote para melhor performance

## Estrutura do Banco de Dados

### Tabelas Principais
- **Projects**: Projetos com nome, descrição e proprietário
- **Tasks**: Tarefas com título, status, prioridade e datas
- **TaskComments**: Comentários nas tarefas
- **TaskHistories**: Histórico de alterações das tarefas

### Enums (armazenados como int)
- **Status**: 1=Pendente, 2=EmAndamento, 3=Concluída
- **Prioridade**: 1=Baixa, 2=Média, 3=Alta

### Scripts Disponíveis
- **EF Core Migrations**: `dotnet ef database update`
- **Script SQL**: `database/schema.sql` (para execução manual)

## Tecnologias Utilizadas

- **.NET 8**: Framework principal
- **ASP.NET Core**: Web API
- **Entity Framework Core**: ORM
- **SQL Server**: Banco de dados
- **xUnit**: Framework de testes
- **Moq**: Biblioteca de mocking
- **Docker**: Containerização
- **Swagger**: Documentação da API