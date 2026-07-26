# HS-DMS - Health System Document Management System

[![Build Status](https://img.shields.io/badge/build-passing-brightgreen)](https://github.com/HS-DevTeam/HS-DMS)
[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)

Sistema inteligente de gestão de documentos com validação automática baseada em IA, múltiplo suporte de formatos, autenticação por API Key e storage configurável por tenant.

## Índice

- [Características](#características)
- [Arquitetura](#arquitetura)
- [Tecnologias](#tecnologias)
- [Instalação](#instalação)
- [Uso da API](#uso-da-api)
- [Autenticação](#autenticação)
- [Storage por Tenant](#storage-por-tenant)
- [Estrutura do Projeto](#estrutura-do-projeto)
- [Testes](#testes)
- [Desenvolvimento](#desenvolvimento)

## Características

### Segurança

- **Autenticação por API Key** - Cada tenant recebe chave única e segura
- **Isolamento de Dados** - Dados segregados por tenant
- **Validação de Requisições** - Middleware de autenticação em todas as requisições protegidas
- **Armazenamento Seguro** - API Keys geradas com `RandomNumberGenerator` (32 bytes)

### Processamento de Documentos

- **Múltiplos Formatos**: PDF, XLSX, CSV, PNG, JPG, JPEG, TIFF
- **OCR Automático** - Extração de texto via Tesseract (fallback quando leitura direta falha)
- **Análise Inteligente** - Detecção automática de tipo documental por keywords
- **Validação Baseada em Regras** - Threshold de confiança configurável por tipo documental (`MinimumConfidence`)
- **Pipeline de Processamento** - Leitura → OCR (fallback) → Análise → Validação

### Gestão de Documentos

- **Armazenamento Permanente** - Documentos validados são gravados no storage do tenant
- **Registo Completo** - Cada documento armazena: tipo detectado, confiança, keywords, estado, provider
- **Listagem Paginada** - `GET /api/documents` com skip/take
- **Histórico de Validações** - Rastreamento completo

### Storage Configurável por Tenant

- **Multi-Provider** - Local, Network (UNC), Cloudinary, ou providers futuros
- **Configuração por Tenant** - Cada tenant pode ter provider e credenciais próprias
- **Fallback Global** - Se tenant não tem config, usa `Storage:DefaultProvider` do appsettings
- **Extensível** - Adicionar novo provider basta implementar `IDocumentStorage`

### Gestão de Tenants

- **Auto-geração de API Key** - Chaves únicas geradas automaticamente
- **Ativação/Desativação** - Controle de acesso por tenant
- **Tipos Documentais** - Configuração flexível de tipos aceitos com `MinimumConfidence`
- **Palavras-chave Obrigatórias** - Validação customizável por tenant

### CQRS

- **Commands e Handlers** - Padrão CQRS para todas as operações de escrita
- **Validação de Regras** - Business rules isoladas em classes `Rules`
- **Handlers Testáveis** - Cada handler é uma classe independente

## Arquitetura

```
┌──────────────────────────────────────────────────────────────┐
│                    DMS.Api (Apresentação)                    │
│  ├─ Controllers (Documents, DocumentTypes, Tenants)         │
│  ├─ DTOs (Request/Response)                                 │
│  ├─ Middleware (Autenticação por API Key)                   │
│  └─ Configs (Swagger, Versioning)                           │
└────────────────────────┬─────────────────────────────────────┘
                         │
┌────────────────────────▼─────────────────────────────────────┐
│             DMS.Application (Lógica de Negócio)             │
│  ├─ Services (DocumentValidationService, Pipeline)          │
│  ├─ Contracts (IDocumentStorage, ITenantStorageFactory,     │
│  │             IDocumentRepository, etc.)                   │
│  ├─ UseCases/Commands  (CQRS - Commands)                    │
│  ├─ UseCases/Handlers  (CQRS - Handlers)                    │
│  ├─ Rules (DocumentType, Keyword, Tenant)                   │
│  └─ Exceptions (BusinessRuleException)                      │
└────────────────────────┬─────────────────────────────────────┘
                         │
┌────────────────────────▼─────────────────────────────────────┐
│              DMS.Infrastructure (Dados & Técnico)            │
│  ├─ Repositories (Tenant, DocumentType, Document,           │
│  │                TenantStorageConfig)                       │
│  ├─ Persistence (DmsDbContext, EF Configurations)           │
│  ├─ Readers (Text, Excel, PDF, Composite)                   │
│  ├─ Analysis (RuleBasedDocumentAnalyzer)                    │
│  ├─ Storage (LocalFileStorage, NetworkFileStorage,          │
│  │           CloudinaryStorage)                              │
│  ├─ Factories (TenantStorageFactory)                        │
│  ├─ Services (TesseractCliOcrService)                       │
│  └─ Migrations (EF Core)                                    │
└────────────────────────┬─────────────────────────────────────┘
                         │
┌────────────────────────▼─────────────────────────────────────┐
│               DMS.Domain (Entidades)                         │
│  ├─ Entities (Tenant, DocumentType, DocumentKeyword,        │
│  │            StoredDocument, TenantStorageConfig)           │
│  ├─ Documents (UploadedDocument, DocAnalysis, StorageResult)│
│  └─ Validation (ValidationResult)                           │
└──────────────────────────────────────────────────────────────┘
```

### Fluxo de Validação

```
HTTP POST /api/documents/validate
  → ApiKeyAuthenticationMiddleware (extrai TenantId)
  → DocumentsController
    → ITenantStorageFactory.GetStorageAsync(tenantId)
      → Busca TenantStorageConfig no BD
      → Cria IDocumentStorage correto (local/network/cloudinary)
    → DocumentValidationService.ValidateAsync()
      → DocumentProcessingPipeline.ProcessAsync()
        → CompositeDocumentReader.ReadAsync() (PDF/XLSX/CSV)
        → TesseractCliOcrService (fallback se texto vazio)
        → RuleBasedDocumentAnalyzer.AnalyzeAsync() (keywords + confiança)
      → DocumentTypeRepository.GetByIdAsync() (busca MinimumConfidence)
      → accepted = (tipo_detectado == tipo_esperado) && (confiança >= MinimumConfidence)
    → storage.StoreAsync() (grava no provider do tenant)
    → DocumentRepository.AddAsync() (persiste registo)
  → Retorna ValidateDocumentResponse
```

### Stack de Dados

- **SQLite** - Desenvolvimento local
- **SQL Server** - Configurado (comentado)
- **PostgreSQL** - Suportado

## Tecnologias

| Camada             | Tecnologia                          | Versão   |
| ------------------ | ----------------------------------- | -------- |
| **Framework**      | .NET                                | 10.0     |
| **API**            | ASP.NET Core                        | 10.0     |
| **ORM**            | Entity Framework Core               | 10.0.9   |
| **Banco de Dados** | SQLite                              | 3        |
| **OCR**            | Tesseract                           | 5.2.0    |
| **PDF**            | UglyToad.PdfPig                     | 1.7.0    |
| **Excel**          | ClosedXML                           | 0.105.0  |
| **Imagens**        | Magick.NET                          | 14.14.0  |
| **Cloud Storage**  | CloudinaryDotNet                    | 1.29.2   |
| **Testes**         | xUnit                               | 2.9.3    |
| **Asserções**      | FluentAssertions                    | 8.10.0   |
| **Mocking**        | Moq                                 | 4.20.72  |
| **Documentação**   | Swagger                             | 6.4.0    |

## Instalação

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

## Uso da API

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

### Listar Documentos Armazenados

```bash
curl -X GET "http://localhost:5232/api/documents?skip=0&take=20" \
  -H "X-API-Key: A3SX+NZiA3RI4LasudccYps+H2H6Q0kDMovSLfNThLY="
```

### Listar Tipos Documentais

```bash
curl -X GET http://localhost:5232/api/document-types \
  -H "X-API-Key: A3SX+NZiA3RI4LasudccYps+H2H6Q0kDMovSLfNThLY="
```

### Criar Tipo Documental (com MinimumConfidence)

```bash
curl -X POST http://localhost:5232/api/document-types \
  -H "X-API-Key: A3SX+NZiA3RI4LasudccYps+H2H6Q0kDMovSLfNThLY=" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Certidão Comercial",
    "minimumConfidence": 0.8
  }'
```

## Autenticação

Todos os endpoints que requerem autenticação utilizam **API Key**.

### Como Usar

Inclua o header em todas as requisições:

```
X-API-Key: <sua-api-key>
```

### Endpoints

| Método | Endpoint                              | Autenticação     | Escopo                                    |
| ------ | ------------------------------------- | ---------------- | ----------------------------------------- |
| POST   | `/api/tenants`                        | Nao (Publico)    | Criacao publica, gera a API Key           |
| GET    | `/api/tenants`                        | Requerido        | Retorna o proprio tenant autenticado      |
| GET    | `/api/tenants/{id}`                   | Requerido        | Apenas para o proprio tenant              |
| PUT    | `/api/tenants/{id}`                   | Requerido        | Apenas para o proprio tenant              |
| DELETE | `/api/tenants/{id}`                   | Requerido        | Apenas para o proprio tenant              |
| POST   | `/api/documents/validate`             | Requerido        | Valida e armazena no storage do tenant    |
| GET    | `/api/documents`                      | Requerido        | Lista documentos paginados do tenant      |
| GET    | `/api/documents/{id}`                 | Requerido        | Detalhe de um documento do tenant         |
| GET    | `/api/document-types`                 | Requerido        | Tipos globais e especificos do tenant     |
| GET    | `/api/document-types/{id}`            | Requerido        | Apenas se for global ou do tenant         |
| POST   | `/api/document-types`                 | Requerido        | Associa ao tenant autenticado             |
| PUT    | `/api/document-types/{id}`            | Requerido        | Apenas se for do tenant autenticado       |
| DELETE | `/api/document-types/{id}`            | Requerido        | Apenas se for do tenant autenticado       |
| POST   | `/api/document-types/{id}/keywords`   | Requerido        | Adiciona keyword ao tipo                  |
| DELETE | `/api/document-types/{id}/keywords/{kid}` | Requerido   | Remove keyword do tipo                    |
| PUT    | `/api/document-types/{id}/keywords/{kid}` | Requerido    | Atualiza keyword do tipo                  |

## Storage por Tenant

Cada tenant pode ter o seu proprio provider de storage com credenciais independentes.

### Configuracao no appsettings.json

```json
{
  "Storage": {
    "DefaultProvider": "local",
    "Local": { "BasePath": "uploads" },
    "Network": { "UncPath": "", "Username": null, "Password": null },
    "Cloudinary": { "CloudName": "", "ApiKey": "", "ApiSecret": "", "Folder": "dms" }
  }
}
```

### Configuracao por Tenant (TenantStorageConfigs)

| Provider    | ConfigurationJson                                              |
| ----------- | -------------------------------------------------------------- |
| `local`     | `{ "basePath": "/data/tenantA" }`                              |
| `network`   | `{ "uncPath": "\\\\share\\docs", "username": "u", "password": "p" }` |
| `cloudinary`| `{ "cloudName": "...", "apiKey": "...", "apiSecret": "...", "folder": "dms" }` |

**Fluxo de resolucao:**

1. `ITenantStorageFactory.GetStorageAsync(tenantId)` e chamado
2. Busca `TenantStorageConfig` no BD (ativo = true)
3. Se existe → deserializa `ConfigurationJson` → cria `IDocumentStorage` correto
4. Se nao existe → usa `Storage:DefaultProvider` do appsettings.json

**Adicionar storage proprio a um tenant:**

```sql
INSERT INTO TenantStorageConfigs (Id, TenantId, Provider, ConfigurationJson, IsActive, CreatedAt)
VALUES (gen_random_uuid(), '<tenant-id>', 'cloudinary',
        '{"cloudName":"mycloud","apiKey":"xxx","apiSecret":"yyy","folder":"dms"}',
        1, datetime('now'));
```

## Estrutura do Projeto

```
HS-DMS/
├── DMS.Api/                              # API ASP.NET Core
│   ├── Controller/                       # Endpoints HTTP
│   │   ├── DocumentController.cs         # Validacao + listagem de documentos
│   │   ├── DocumentTypesController.cs    # CRUD tipos documentais + keywords (CQRS)
│   │   └── TenantController.cs           # CRUD tenants (CQRS)
│   ├── DTOs/                             # Request/Response models
│   ├── Middleware/                        # ApiKeyAuthenticationMiddleware
│   ├── Configs/                          # Swagger, Versioning
│   └── Program.cs                        # DI, Storage factory, CORS
│
├── DMS.Application/                      # Logica de Negocio
│   ├── Services/
│   │   ├── DocumentValidationService     # Validacao com pipeline + MinimumConfidence
│   │   └── DocumentProcessingPipeline    # Leitura + OCR fallback + Analise
│   ├── Contracts/                        # Interfaces
│   │   ├── IDocumentStorage              # Storage abstrato
│   │   ├── ITenantStorageFactory         # Factory por tenant
│   │   ├── IDocumentRepository           # Repositorio de documentos
│   │   ├── ITenantStorageConfigRepository# Config de storage por tenant
│   │   └── ...
│   ├── UseCases/
│   │   ├── Commands/                     # Command records (CQRS)
│   │   └── Handlers/                     # Handler classes (CQRS)
│   ├── Rules/                            # Business rules
│   └── Exceptions/                       # BusinessRuleException
│
├── DMS.Infrastructure/                   # Dados & Tecnico
│   ├── Repositories/                     # EF Core repositories
│   ├── Persistence/
│   │   ├── DmsDbContext.cs              # 5 DbSets
│   │   └── Configurations/              # EF Fluent API configs
│   ├── Readers/                          # CompositeDocumentReader + readers
│   ├── Analysis/                         # RuleBasedDocumentAnalyzer
│   ├── Storage/                          # LocalFileStorage, NetworkFileStorage,
│   │                                     # CloudinaryStorage
│   ├── Factories/                        # TenantStorageFactory
│   ├── Services/                         # TesseractCliOcrService
│   └── Migrations/                       # EF Core migrations
│
├── DMS.Domain/                           # Entidades
│   ├── Entities/                         # Tenant, DocumentType, DocumentKeyword,
│   │                                     # StoredDocument, TenantStorageConfig
│   ├── Documents/                        # UploadedDocument, DocAnalysis, StorageResult
│   └── Validation/                       # ValidationResult
│
├── tests/
│   ├── DMS.Tests.Unit/                   # Testes Unitarios
│   └── DMS.Tests.Integration/            # Testes de Integracao
│
└── README.md
```

### Tabelas na Base de Dados

```
Tenants                → id, name, api_key, active
DocumentTypes          → id, tenant_id, name, minimum_confidence
DocumentKeywords       → id, document_type_id, value, required
Documents              → id, tenant_id, file_name, original_file_name, content_type,
                         size_bytes, storage_path, storage_provider,
                         detected_document_type_id, confidence, accepted, status,
                         matched_keywords (JSON), created_at, validated_at
TenantStorageConfigs   → id, tenant_id, provider, configuration_json,
                         is_active, created_at, updated_at
```

## Testes

### Executar Todos os Testes

```bash
dotnet test
```

### Testes Unitarios

```bash
dotnet test tests/DMS.Tests.Unit
```

### Testes de Integracao

```bash
dotnet test tests/DMS.Tests.Integration
```

### Cobertura de Testes

- Validacao de Documentos - Sucesso e falha
- Autenticacao por API Key - Valida, invalida, ausente
- Geracao de API Key - Auto-geracao segura
- Isolamento de Tenants - Dados segregados

## Desenvolvimento

### Iniciar a Aplicacao em Modo Desenvolvimento

```bash
cd DMS.Api
dotnet run
```

A aplicacao iniciara em `http://localhost:5232`

### Swagger UI

Acesse http://localhost:5232/swagger para explorar os endpoints interativamente.

### Executar Migrations

```bash
# Criar nova migration
dotnet ef migrations add NomeMigration --project DMS.Infrastructure --startup-project DMS.Api

# Aplicar migrations
dotnet ef database update --project DMS.Infrastructure --startup-project DMS.Api

# Reverter ultima migration
dotnet ef migrations remove --project DMS.Infrastructure --startup-project DMS.Api
```

## Troubleshooting

### Porta 5232 ja em uso

```bash
lsof -i :5232
kill -9 <PID>
```

### Erro de Conexao com Banco de Dados

```bash
ls -la dms.db
rm dms.db*
dotnet ef database update --project DMS.Infrastructure
```

### Erro ao compilar

```bash
dotnet clean
dotnet restore
dotnet build
```

## Documentacao Adicional

- [Guia de Autenticacao](API_KEY_AUTHENTICATION.md)
- [Swagger UI](http://localhost:5232/swagger)

## Contribuindo

1. Crie uma branch para sua feature (`git checkout -b feature/MinhaFeature`)
2. Commit suas mudancas (`git commit -m 'Adiciona MinhaFeature'`)
3. Push para a branch (`git push origin feature/MinhaFeature`)
4. Abra um Pull Request

## Licenca

Este projeto esta licenciado sob a MIT License - veja o arquivo LICENSE para detalhes.

## Autor

- **Jaime Coxi** - Desenvolvedor Principal
- **Equipe de desenvolvimento da HS**

## Suporte

Para suporte, abra uma issue no repositorio GitHub ou entre em contato com o time de desenvolvimento.

**Versao:** 2.0.0
**Status:** Production Ready
**Ultima Atualizacao:** 2026-07-26
