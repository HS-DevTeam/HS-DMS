# API Key Authentication - Guia de Uso

## Visão Geral

O sistema HS-DMS utiliza autenticação por **API Key** para proteger os endpoints. Cada tenant recebe uma chave única e segura ao ser criado.

## 📝 Como Criar uma Tenant com API Key

### Via API REST

**Request:**
```bash
curl -X POST http://localhost:5232/api/tenants \
  -H "Content-Type: application/json" \
  -d '{
    "name": "My Company"
  }'
```

**Response:**
```json
{
  "id": "da4badaf-8118-4812-8246-192ba950f34e",
  "name": "My Company",
  "apiKey": "A3SX+NZiA3RI4LasudccYps+H2H6Q0kDMovSLfNThLY=",
  "active": true
}
```

⚠️ **Importante**: A API Key é gerada automaticamente uma única vez. Guarde-a com segurança!

## 🔐 Como Usar a API Key

### Header Padrão

Todas as requisições que requerem autenticação devem incluir o header:

```
X-API-Key: <sua-api-key>
```

### Exemplo: Validar Documento

```bash
curl -X POST http://localhost:5232/api/documents/validate \
  -H "X-API-Key: A3SX+NZiA3RI4LasudccYps+H2H6Q0kDMovSLfNThLY=" \
  -F "File=@documento.pdf" \
  -F "ExpectedDocumentTypeId=12345678-1234-5678-1234-567812345678"
```

### Com Python

```python
import requests

api_key = "A3SX+NZiA3RI4LasudccYps+H2H6Q0kDMovSLfNThLY="
headers = {"X-API-Key": api_key}

files = {"File": open("documento.pdf", "rb")}
data = {"ExpectedDocumentTypeId": "12345678-1234-5678-1234-567812345678"}

response = requests.post(
    "http://localhost:5232/api/documents/validate",
    headers=headers,
    files=files,
    data=data
)

print(response.json())
```

### Com JavaScript/Node.js

```javascript
const apiKey = "A3SX+NZiA3RI4LasudccYps+H2H6Q0kDMovSLfNThLY=";

const formData = new FormData();
formData.append("File", fileInput.files[0]);
formData.append("ExpectedDocumentTypeId", "12345678-1234-5678-1234-567812345678");

const response = await fetch("http://localhost:5232/api/documents/validate", {
  method: "POST",
  headers: {
    "X-API-Key": apiKey
  },
  body: formData
});

const result = await response.json();
console.log(result);
```

## ❌ Respostas de Erro

### 401 Unauthorized - API Key Inválida ou Ausente

```json
{
  "error": "Invalid or missing API Key"
}
```

**Causas:**
- API Key não fornecida no header `X-API-Key`
- API Key inválida ou expirada
- Tenant desativado (`active: false`)

### 400 Bad Request - Requisição Inválida

```json
{
  "error": "File is required."
}
```

**Causas:**
- Arquivo não fornecido
- Campo obrigatório ausente

## 🛠️ Endpoints Protegidos por API Key

Todos os endpoints da API (exceto a criação pública de tenants, endpoints do Swagger e Health checks) exigem um header `X-API-Key` válido. A API key fornece isolamento de dados: as requisições autenticadas só podem interagir com recursos pertencentes ao próprio tenant.

| Método | Endpoint | Descrição | Requer API Key | Escopo / Isolamento |
|---|---|---|---|---|
| POST | `/api/tenants` | Criar tenant | ❌ Não (Público) | Criação pública, gera a API Key |
| GET | `/api/tenants` | Obter detalhes do tenant | ✅ Sim | Retorna apenas o próprio tenant autenticado |
| GET | `/api/tenants/{id}` | Obter tenant por ID | ✅ Sim | Só permite obter o ID do próprio tenant autenticado |
| PUT | `/api/tenants/{id}` | Atualizar tenant | ✅ Sim | Só permite atualizar o próprio tenant autenticado |
| DELETE | `/api/tenants/{id}` | Deletar tenant | ✅ Sim | Só permite apagar o próprio tenant autenticado |
| POST | `/api/documents/validate` | Validar documento | ✅ Sim | Valida contra as regras do tenant autenticado |
| GET | `/api/document-types` | Listar tipos documentais | ✅ Sim | Retorna tipos globais e os específicos do tenant |
| GET | `/api/document-types/{id}` | Obter tipo documental | ✅ Sim | Apenas se for global ou do tenant autenticado |
| POST | `/api/document-types` | Criar tipo documental | ✅ Sim | Associa automaticamente ao tenant autenticado |
| PUT | `/api/document-types/{id}` | Atualizar tipo documental | ✅ Sim | Apenas se for de propriedade do tenant autenticado |
| DELETE | `/api/document-types/{id}` | Deletar tipo documental | ✅ Sim | Apenas se for de propriedade do tenant autenticado |
| POST | `/api/document-types/{id}/keywords` | Adicionar palavra-chave | ✅ Sim | Apenas se o tipo for de propriedade do tenant |
| PUT | `/api/document-types/{documentTypeId}/keywords/{keywordId}` | Atualizar palavra-chave | ✅ Sim | Apenas se o tipo for de propriedade do tenant |
| DELETE | `/api/document-types/{documentTypeId}/keywords/{keywordId}` | Remover palavra-chave | ✅ Sim | Apenas se o tipo for de propriedade do tenant |
| GET | `/api/document-types/{id}/keywords` | Listar palavras-chave | ✅ Sim | Apenas se for global ou do tenant autenticado |

*Swagger e health endpoints não requerem autenticação*

## 💾 Armazenamento Seguro da API Key

### ❌ **NÃO FAÇA:**
```python
# Ruim: API Key no código
api_key = "A3SX+NZiA3RI4LasudccYps+H2H6Q0kDMovSLfNThLY="
```

### ✅ **FAÇA:**

**Variável de Ambiente:**
```bash
export HS_DMS_API_KEY="A3SX+NZiA3RI4LasudccYps+H2H6Q0kDMovSLfNThLY="
```

```python
import os
api_key = os.getenv("HS_DMS_API_KEY")
```

**Arquivo .env (não commitar):**
```
HS_DMS_API_KEY=A3SX+NZiA3RI4LasudccYps+H2H6Q0kDMovSLfNThLY=
```

**Gerenciador de Segredos (Produção):**
- Azure Key Vault
- AWS Secrets Manager
- HashiCorp Vault

## 🔄 Ciclo de Vida da API Key

```
┌─────────────────────────────────────────────────┐
│ 1. Criar Tenant                                 │
│    → API Key gerada automaticamente             │
└──────────────┬──────────────────────────────────┘
               │
┌──────────────▼──────────────────────────────────┐
│ 2. Usar API Key                                 │
│    → Inclua no header X-API-Key                 │
│    → Acesse recursos do tenant                  │
└──────────────┬──────────────────────────────────┘
               │
┌──────────────▼──────────────────────────────────┐
│ 3. Desativar Tenant (Opcional)                  │
│    → Requisições com essa API Key falham        │
│    → Retorna 401 Unauthorized                   │
└─────────────────────────────────────────────────┘
```

## ⚙️ Implementação Técnica

### Middleware Registrado

O middleware `ApiKeyAuthenticationMiddleware` é executado em todas as requisições:

1. Extrai o header `X-API-Key`
2. Busca o tenant correspondente no banco de dados
3. Valida se o tenant está ativo
4. Define o contexto do usuário com `TenantId`
5. Retorna 401 se inválido/ausente

### Claims Inclusos

Quando autenticado com sucesso, os seguintes claims estão disponíveis:

```csharp
// No controlador
var tenantId = User.FindFirst("TenantId")?.Value;
var tenantName = User.FindFirst(ClaimTypes.Name)?.Value;
var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
```

## 🧪 Testes

Os testes de integração validam:

✅ Requisição com API Key válida → Sucesso (200)
✅ Requisição sem API Key → Erro 401
✅ API Key inválida → Erro 401
✅ Tenant desativado → Erro 401

```bash
dotnet test
```

## Suporte

Para dúvidas ou problemas com autenticação, consulte:
- Endpoint `/swagger` - Documentação interativa
- Logs da aplicação em tempo real
- Unit tests em `tests/DMS.Tests.Unit/`
- Integration tests em `tests/DMS.Tests.Integration/`
