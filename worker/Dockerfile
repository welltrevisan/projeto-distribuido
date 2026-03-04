FROM python:3.11

WORKDIR /app

# Copia arquivos
COPY . .

# Instala dependências
RUN pip install --no-cache-dir -r requirements.txt

# Expõe porta da FastAPI
EXPOSE 8000

# Comando padrão será sobrescrito pelo compose
CMD ["uvicorn", "worker:app", "--host", "0.0.0.0", "--port", "8000"]