# GestionNOU - Motor Financiero 🚀

API RESTful desarrollada para la gestión interna de gastos, categorización y control financiero. Diseñada con una arquitectura ligera y escalable.

## 🛠 Tecnologías

* **Backend:** C# / .NET 8 (Minimal APIs)
* **Base de Datos:** MongoDB (NoSQL)
* **Driver de Datos:** MongoDB.Driver
* **Infraestructura:** Docker

## ⚙️ Requisitos Previos

Para correr este proyecto en local, necesitás tener instalado:
1. [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
2. [Docker Desktop](https://www.docker.com/products/docker-desktop/)

## 🚀 Cómo levantar el entorno local

### 1. Levantar la Base de Datos (MongoDB)
El motor de base de datos corre aislado en un contenedor de Docker. Se utiliza un volumen local (`mongo_data`) para asegurar que los gastos guardados persistan aunque se apague el contenedor.

Ejecutá el siguiente comando en la terminal:

```bash
docker run --name bunker-mongo \
  -d \
  -p 27017:27017 \
  -v mongo_data:/data/db \
  mongo:latest