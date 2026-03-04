Projeto Distribuído: API .NET + FastAPI + Celery + Angular
💡 Visão Geral

Este projeto é um exemplo de arquitetura distribuída usando múltiplas tecnologias:

Frontend: Angular (SPA com polling do status das tarefas)

API .NET: Recebe requisições do frontend e envia tarefas para processamento

Worker FastAPI + Celery: Processa as tarefas assincronamente

RabbitMQ: Fila de mensageria para Celery

Redis: Backend de resultados das tarefas Celery

Fluxo resumido:

O usuário envia uma tarefa via frontend Angular.

O frontend chama a API .NET (POST /api/tarefas).

A API .NET envia a tarefa para o FastAPI usando HTTP.

O FastAPI coloca a tarefa no Celery (RabbitMQ).

O Worker Celery processa a tarefa e salva o resultado no Redis.

O frontend faz polling do status da tarefa (GET /api/tarefas/:task_id) até completar.

🧱 Tecnologias

Angular 17 (Standalone Components, Material UI)

.NET 8 Web API

Python 3.11 (FastAPI + Celery)

RabbitMQ 3 Management

Redis

Docker & Docker Compose

🏗️ Estrutura de Pastas
projeto-distribuido/
├─ api/ # API .NET
├─ worker/ # FastAPI + Celery
├─ frontend/ # Angular
├─ docker-compose.yml
└─ README.md
⚙️ Como rodar o projeto
1️⃣ Pré-requisitos

Docker & Docker Compose

Node.js + npm (para desenvolvimento frontend)

2️⃣ Rodar tudo via Docker

# Subir containers

docker-compose up --build

Containers:

Serviço Porta Externa Observação
api-dotnet 5000 API .NET
fastapi 8000 Worker API
celery 8000 (interno) Celery Worker
rabbitmq 5672 / 15672 Gerenciamento RabbitMQ
redis 6379 Backend Celery
3️⃣ Frontend Angular
Configuração do environment

frontend/src/environments/environment.prod.ts:

export const environment = {
production: true,
apiUrl: 'http://localhost:5000'
};

Rodar frontend localmente (para desenvolvimento):

cd frontend
npm install
ng serve

# ou

npm start

Acesse: http://localhost:4200

4️⃣ Testando a aplicação

Abrir o frontend.

Preencher o formulário com um nome.

Clicar Processar.

O campo Task ID, Status e Resultado serão atualizados dinamicamente.

🔧 Arquitetura Interna

O frontend nunca chama api-dotnet pelo nome do container — sempre usa localhost:5000.

Entre containers (API → FastAPI → Celery → Redis), usam-se nomes de serviço Docker.

Celery faz o processamento assíncrono, e o frontend usa polling para verificar status.

📂 Arquivos principais
Angular

app.ts – Lógica do formulário, envio de tarefa e polling do status

app.html – Formulário + exibição de Task ID, Status, Resultado

.NET

TarefasController.cs – Recebe requisições do frontend, envia para FastAPI

FastAPI + Celery

worker.py – Recebe tarefas da API, coloca na fila Celery e retorna status

🚀 Docker

Build frontend:

docker build -t projeto-distribuido-frontend ./frontend

Docker Compose:

docker-compose up --build
📌 Observações

Status e resultados das tarefas são armazenados no Redis.

RabbitMQ gerencia a fila de tarefas Celery.

Frontend Angular atualizado dinamicamente via polling do backend.

Todos os serviços podem ser monitorados via Docker:

docker ps
docker logs <nome_container>
