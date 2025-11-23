# 🗳️ VotosBBB – Projeto de Estudo (API + Worker + AWS SQS)

## 🎯 Objetivo do Projeto

Este repositório existe para estudo e demonstração dos seguintes tópicos:

- Uso de SQS e DLQ's
- Consumo de filas com BackgroundService
- Leitura de segredos via AWS Secret Manager
- Infraestrutura usando CloudFormation
- Gerenciamento de credenciais com DotNetEnv

## 📁 Estrutura da Solução

/VotosBBB.sln
│
├── VotosBBB/ -> API responsável por receber votos e enviá-los ao SQS
├── Worker/ -> Serviço que consome a fila, processa e salva no banco
└── Infra/ -> Template CloudFormation para criação das filas (SQS + DLQ)

Além disso, há um arquivo:

docker-compose.yml -> Sobe um banco PostgreSQL local para testes

## 🔧 Funcionamento Geral

### 1. API (VotosBBB)

Expõe um endpoint para votação.

Cada voto recebido é enviado para a fila SQS fila-bbb.

Configurações da AWS (Region e URL da fila) vêm do appsettings.json.

As credenciais da AWS são carregadas via .env usando DotNetEnv.

### 2. Worker

Faz polling contínuo na fila fila-bbb.

Processa as mensagens e salva cada voto no banco PostgreSQL usando Dapper.

A connection string é lida do AWS Secret Manager, configurado também via appsettings.json.

Caso o processamento falhe, o SQS envia a mensagem automaticamente para a fila-bbb-dlq.

### 3. Infra (CloudFormation)

Criação das filas:

- fila-bbb
- fila-bbb-dlq
- Configuração da política de redirecionamento (DLQ).

## 🗃️ Banco de Dados (PostgreSQL)

Para executar o banco localmente via Docker utilizar o docker compose:

```
docker compose up -d
```

## ⚙️ Configurações

### .env (somente credenciais AWS)

```
AWS_ACCESS_KEY_ID=xxxx
AWS_SECRET_ACCESS_KEY=yyyy
```

### appsettings.json

Ambos — API e Worker — possuem configurações como:

```json
"AWS": {
  "Region": "us-east-2",
  "VotosBBBSqsUrl": "...",
  "SecretConnectionString": "secret-name"
}
```

## 🏃 Como executar

### API

```
cd VotosBBB
dotnet run
```

### Worker

```
cd Worker
dotnet run
```

## 🧪 Teste rápido

Enviar voto:

```json
POST /api/Votos
{
  "participanteId": "1"
}
```
