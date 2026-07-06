# HS-DMS - Health System Document Management System

[![Build Status](https://img.shields.io/badge/build-passing-brightgreen)](https://github.com/HS-DevTeam/HS-DMS)
[![Tests](https://img.shields.io/badge/tests-4%2F4%20passing-blue)](https://github.com/HS-DevTeam/HS-DMS)
[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)

Sistema inteligente de gestão de documentos com validação automática baseada em IA, múltiplo suporte de formatos e autenticação por API Key.

## 📋 Índice

- [Características](#características)
- [Arquitetura](#arquitetura)
- [Tecnologias](#tecnologias)
- [Instalação](#instalação)
- [Uso da API](#uso-da-api)
- [Autenticação](#autenticação)
- [Estrutura do Projeto](#estrutura-do-projeto)
- [Testes](#testes)
- [Desenvolvimento](#desenvolvimento)

## ✨ Características

### 🔐 Segurança

- **Autenticação por API Key** - Cada tenant recebe chave única e segura
- **Isolamento de Dados** - Dados segregados por tenant
- **Validação de Requisições** - Middleware de autenticação em todas as requisições protegidas
- **Armazenamento Seguro** - API Keys geradas com `RandomNumberGenerator` (32 bytes)

### 📄 Processamento de Documentos

- **Múltiplos Formatos**: PDF, XLSX, CSV, PNG, JPG, JPEG, TIFF
- **OCR Automático** - Extração de texto via Tesseract
- **Análise Inteligente** - Detecção automática de tipo documental
- **Validação Baseada em Regras** - Verificação de palavras-chave essenciais

### 📊 Gestão de Tenants

- **Auto-geração de API Key** - Chaves únicas geradas automaticamente
- **Ativação/Desativação** - Controle de acesso por tenant
- **Tipos Documentais** - Configuração flexível de tipos aceitos
- **Palavras-chave Obrigatórias** - Validação customizável por tenant

### 🎯 Funcionalidades Avançadas

- **Confiança de Detecção** - Score de confiança para cada validação
- **Análise de Palavras-chave** - Identificação automática de termos relevantes
- **Histórico de Validações** - Rastreamento completo
- **API RESTful** - Endpoints bem documentados com Swagger

## 🏗️ Arquitetura

```
┌─────────────────────────────────────────────────────────┐
│                    DMS.Api (Apresentação)              │
│  ├─ Controllers (Documentos, Tenants)                  │
│  ├─ DTOs (Request/Response)                            │
│  ├─ Middleware (Autenticação por API Key)              │
│  └─ Configs (Swagger, Versioning)                      │
└────────────────┬────────────────────────────────────────┘
                 │
┌─────────────────▼────────────────────────────────────────┐
│             DMS.Application (Lógica de Negócio)         │
│  ├─ Services (Validação, Processamento)                │
│  ├─ Contracts (Interfaces de Repositórios)             │
│  ├─ UseCases (CQRS - Commands e Handlers)              │
│  ├─ Rules (Regras de Negócio)                          │
│  └─ Exceptions (Tratamento de Erros)                   │
└────────────────┬────────────────────────────────────────┘
                 │
┌─────────────────▼────────────────────────────────────────┐
│              DMS.Infrastructure (Dados)                 │
│  ├─ Repositories (Acesso a Dados)                      │
│  ├─ Persistence (EF Core DbContext)                    │
│  ├─ Readers (Leitores de Documentos)                   │
│  ├─ Analysis (Análise de Documentos)                   │
│  ├─ Services (OCR, Utilitários)                        │
│  └─ Migrations (EF Core Migrations)                    │
└────────────────┬────────────────────────────────────────┘
                 │
┌─────────────────▼────────────────────────────────────────┐
│               DMS.Domain (Entidades)                    │
│  ├─ Entities (Tenant, DocumentType, DocumentKeyword)   │
│  └─ ValueObjects (UploadedDocument)                    │
└──────────────────────────────────────────────────────────┘
```

### Stack de Dados

- **SQLite** - Desenvolvimento local
- **SQL Server** - Configurado (comentado)
- **PostgreSQL** - Suportado

## 🛠️ Tecnologias

| Camada             | Tecnologia                                             | Versão  |
| ------------------ | ------------------------------------------------------ | ------- |
| **Framework**      | .NET                                                   | 10.0    |
| **API**            | ASP.NET Core                                           | 10.0    |
| **ORM**            | Entity Framework Core                                  | 10.0.9  |
| **Banco de Dados** | SQLite                                                 | 3       |
| **OCR**            | Tesseract                                              | 5.2.0   |
| **PDF**            | UglyToad.PdfPig                                        | 1.7.0   |
| **Excel**          | Closed- **Copilot** - Assistente de DesenvolvimentoXML | 0.105.0 |
| **Imagens**        | Magick.NET                                             | 14.14.0 |
| **Testes**         | xUnit                                                  | 2.9.3   |
| **Asserções**      | FluentAssertions                                       | 8.10.0  |
| **Mocking**        | Moq                                                    | 4.20.72 |
| **Documentação**   | Swagger                                                | 6.4.0   |

## 📦 Instalação

### Pré-requisitos

- .NET 10.0 SDK ou superior
- Git
- (Opcional) Visual Studio Code ou Visual Studio

### Passos de Instalação

1. **Clonar o repositório**

```bash
git clone https://github.com/HS-DevTeam/HS-DMS.git
cd HS-DMS
```

2. **Restaurar dependências**

```bash
dotnet restore
```

3. **Compilar o projeto**

```bash
dotnet build
```

4. **Aplicar migrations do banco de dados**

```bash
dotnet ef database update --project DMS.Infrastructure
```

5. **Executar a aplicação**

```bash
cd DMS.Api
dotnet run
```

6. **Acessar a API**

- Swagger UI: http://localhost:5232/swagger
- API Base: http://localhost:5232/api

## 🚀 Uso da API

### Criar um Tenant

```bash
curl -X POST http://localhost:5232/api/tenants \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Clínica São João"
  }'
```

**Resposta:**

```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "name": "Clínica São João",
  "apiKey": "A3SX+NZiA3RI4LasudccYps+H2H6Q0kDMovSLfNThLY=",
  "active": true
}
```

### Validar um Documento

```bash
curl -X POST http://localhost:5232/api/documents/validate \
  -H "X-API-Key: A3SX+NZiA3RI4LasudccYps+H2H6Q0kDMovSLfNThLY=" \
  -F "File=@certidao.pdf" \
  -F "ExpectedDocumentTypeId=550e8400-e29b-41d4-a716-446655440001"
```

**Resposta:**

```json
{
  "expectedDocumentTypeId": "550e8400-e29b-41d4-a716-446655440001",
  "detectedDocumentTypeId": "550e8400-e29b-41d4-a716-446655440001",
  "detectedDocumentTypeName": "Certidão Comercial",
  "confidence": 0.92,
  "accepted": true,
  "matchedKeywords": ["CNPJ", "Inscrição Estadual"],
  "reasons": []
}
```

### Listar Tipos Documentais

```bash
curl -X GET http://localhost:5232/api/document-types \
  -H "X-API-Key: A3SX+NZiA3RI4LasudccYps+H2H6Q0kDMovSLfNThLY="
```

## 🔐 Autenticação

Todos os endpoints que requerem autenticação utilizam **API Key**.

### Como Usar

Inclua o header em todas as requisições:

```
X-API-Key: <sua-api-key>
```

**Exemplo com Python:**

```python
import requests

api_key = "A3SX+NZiA3RI4LasudccYps+H2H6Q0kDMovSLfNThLY="
headers = {"X-API-Key": api_key}

response = requests.get(
    "http://localhost:5232/api/documents",
    headers=headers
)
```

### Endpoints Protegidos

Todos os endpoints da API (exceto a criação pública de tenants, endpoints do Swagger e Health checks) exigem um header `X-API-Key` válido para isolamento de dados.

| Método | Endpoint                   | Autenticação     | Escopo / Isolamento                           |
| ------ | -------------------------- | ---------------- | --------------------------------------------- |
| POST   | `/api/tenants`             | ❌ Não (Público) | Criação pública, gera a API Key               |
| GET    | `/api/tenants`             | ✅ Requerido     | Retorna apenas o próprio tenant autenticado   |
| GET    | `/api/tenants/{id}`        | ✅ Requerido     | Apenas para o próprio tenant autenticado      |
| PUT    | `/api/tenants/{id}`        | ✅ Requerido     | Apenas para o próprio tenant autenticado      |
| DELETE | `/api/tenants/{id}`        | ✅ Requerido     | Apenas para o próprio tenant autenticado      |
| POST   | `/api/documents/validate`  | ✅ Requerido     | Valida contra as regras do tenant autenticado |
| GET    | `/api/document-types`      | ✅ Requerido     | Tipos globais e específicos do tenant         |
| GET    | `/api/document-types/{id}` | ✅ Requerido     | Apenas se for global ou do tenant autenticado |
| POST   | `/api/document-types`      | ✅ Requerido     | Associa ao tenant autenticado                 |
| PUT    | `/api/document-types/{id}` | ✅ Requerido     | Apenas se for do tenant autenticado           |
| DELETE | `/api/document-types/{id}` | ✅ Requerido     | Apenas se for do tenant autenticado           |

## 📁 Estrutura do Projeto

```
HS-DMS/
├── DMS.Api/                          # API ASP.NET Core
│   ├── Controllers/                  # Endpoints HTTP
│   ├── Middleware/                   # Autenticação, filtros
│   ├── DTOs/                         # Request/Response models
│   ├── Configs/                      # Swagger, Versioning
│   ├── Properties/                   # Launch settings
│   └── Program.cs                    # Startup configuration
│
├── DMS.Application/                  # Lógica de Negócio
│   ├── Services/                     # Serviços (Validação, OCR)
│   ├── UseCases/                     # Commands/Handlers (CQRS)
│   ├── Contracts/                    # Interfaces
│   ├── Rules/                        # Regras de Negócio
│   ├── Exceptions/                   # Custom Exceptions
│   └── Request/                      # Request Models
│
├── DMS.Infrastructure/               # Dados & Técnico
│   ├── Repositories/                 # Data Access
│   ├── Persistence/                  # EF Core DbContext
│   ├── Readers/                      # Document Readers
│   ├── Analysis/                     # Document Analysis
│   ├── Services/                     # Utilitários
│   └── Migrations/                   # EF Core Migrations
│
├── DMS.Domain/                       # Entidades
│   ├── Entities/                     # Domain Models
│   ├── Documents/                    # Document Domain
│   └── Validation/                   # Validation Models
│
├── tests/
│   ├── DMS.Tests.Unit/               # Testes Unitários
│   └── DMS.Tests.Integration/        # Testes de Integração
│
└── README.md                         # Esta documentação
```

## 🧪 Testes

### Executar Todos os Testes

```bash
dotnet test
```

### Testes Unitários

```bash
dotnet test tests/DMS.Tests.Unit
```

### Testes de Integração

```bash
dotnet test tests/DMS.Tests.Integration
```

### Cobertura de Testes

- ✅ **Validação de Documentos** - Sucesso e falha
- ✅ **Autenticação por API Key** - Válida, inválida, ausente
- ✅ **Geração de API Key** - Auto-geração segura
- ✅ **Isolamento de Tenants** - Dados segregados

## 💻 Desenvolvimento

### Iniciar a Aplicação em Modo Desenvolvimento

```bash
cd DMS.Api
dotnet run
```

A aplicação iniciará em `http://localhost:5232`

### Swagger UI

Acesse http://localhost:5232/swagger para explorar os endpoints interativamente.

### Configuração de Banco de Dados

#### Desenvolvimento (SQLite - Padrão)

```csharp
services.AddDbContext<DmsDbContext>(options =>
    options.UseSqlite("Data Source=dms.db")
);
```

#### Produção (SQL Server)

```csharp
services.AddDbContext<DmsDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("SqlServer"))
);
```

### Executar Migrations

```bash
# Criar nova migration
dotnet ef migrations add NomeMigration --project DMS.Infrastructure

# Aplicar migrations
dotnet ef database update --project DMS.Infrastructure

# Reverter última migration
dotnet ef migrations remove --project DMS.Infrastructure
```

## 📝 Endpoints da API

### Documentos

#### Validar Documento

```http
POST /api/documents/validate
X-API-Key: <api-key>

Form:
  - File: <arquivo>
  - ExpectedDocumentTypeId: <uuid>
```

**Respostas:**

- `200 OK` - Validação concluída
- `400 Bad Request` - Arquivo ausente
- `401 Unauthorized` - API Key inválida

### Tenants

#### Listar Tenants

```http
GET /api/tenants
```

#### Criar Tenant

```http
POST /api/tenants

{
  "name": "Nome do Tenant"
}
```

#### Obter Tenant

```http
GET /api/tenants/{id}
```

#### Atualizar Tenant

```http
PUT /api/tenants/{id}

{
  "name": "Novo Nome",
  "active": true
}
```

#### Deletar Tenant

```http
DELETE /api/tenants/{id}
```

## 🐛 Troubleshooting

### Porta 5232 já em uso

```bash
# Encontrar processo usando a porta
lsof -i :5232

# Matar processo
kill -9 <PID>
```

### Erro de Conexão com Banco de Dados

```bash
# Verificar arquivo de banco de dados
ls -la dms.db

# Deletar e recriar (desenvolvimento)
rm dms.db*
dotnet ef database update --project DMS.Infrastructure
```

### Erro ao compilar

```bash
# Limpar cache
dotnet clean

# Restaurar dependências
dotnet restore

# Compilar novamente
dotnet build
```

## 📚 Documentação Adicional

- [Guia de Autenticação](API_KEY_AUTHENTICATION.md)
- [Swagger UI](http://localhost:5232/swagger) - Documentação interativa
- Commits no Git - Histórico detalhado de mudanças

## 🤝 Contribuindo

1. Crie uma branch para sua feature (`git checkout -b feature/MinhaFeature`)
2. Commit suas mudanças (`git commit -m 'Adiciona MinhaFeature'`)
3. Push para a branch (`git push origin feature/MinhaFeature`)
4. Abra um Pull Request

## 📄 Licença

Este projeto está licenciado sob a MIT License - veja o arquivo LICENSE para detalhes.

## 👥 Autor

- **Jaime Coxi** - Desenvolvedor Principal
- **Equipe de desenvolvimento da HS**

## 📞 Suporte

## Para suporte, abra uma issue no repositório GitHub ou entre em contato com o time de desenvolvimento.

**Versão:** 1.0.0  
**Status:** Production Ready  
**Última Atualização:** 2026-07-06
