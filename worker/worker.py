# Importa FastAPI para criar API HTTP
from fastapi import FastAPI

# Pydantic é usado para validar JSON automaticamente
from pydantic import BaseModel

# Celery é o sistema de tarefas assíncronas
from celery import Celery

from celery.result import AsyncResult

# ==============================
# Criação da API
# ==============================
app = FastAPI()


# ==============================
# Configuração do Celery
# broker  -> RabbitMQ (fila)
# backend -> Redis (resultado)
# ==============================
celery_app = Celery(
    'worker',
        broker='pyamqp://guest:guest@rabbitmq//',
        backend='redis://redis:6379/0'
)


# ==============================
# Modelo que define o formato do JSON recebido
# ==============================
class TarefaRequest(BaseModel):
    nome: str  # Campo obrigatório


# ==============================
# Tarefa que será executada pelo Worker
# ==============================
@celery_app.task
def tarefa_longa(nome: str):
    """
    Essa função NÃO roda na FastAPI.
    Ela roda no Worker do Celery.
    """
    import time

    # Simula processamento demorado
    time.sleep(10)

    return f"Tarefa finalizada para {nome}"


# ==============================
# Endpoint HTTP
# ==============================
@app.post("/processar")
def processar(dados: TarefaRequest):
    """
    Recebe JSON no formato:

    {
        "nome": "Wellington"
    }
    """

    # Envia tarefa para o RabbitMQ
    task = tarefa_longa.delay(dados.nome)

    # Retorna ID da tarefa imediatamente
    return {
        "message": "Tarefa enviada para processamento",
        "task_id": task.id
    }



# ==============================
# Endpoint VRIFICAR STATUS
# ==============================
@app.get("/status/{task_id}")
def status(task_id: str):
    result = AsyncResult(task_id, app=celery_app)

    return {
        "status": result.status,
        "result": result.result
    }