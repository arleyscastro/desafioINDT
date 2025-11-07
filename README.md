# GestaoSeguros - Plataforma de Propostas e Contratações

Este projeto implementa um sistema de gerenciamento de seguros utilizando uma arquitetura de microserviços (.NET 8) com comunicação REST. O design interno de cada serviço segue os padrões de **Arquitetura Hexagonal (Ports & Adapters)**, **DDD** e **SOLID**.

O sistema é dividido em dois serviços principais:
* **PropostaService:** Responsável por criar, listar e gerenciar o status das propostas de seguro.
* **ContratacaoService:** Responsável por efetivar a contratação de uma proposta, comunicando-se com o `PropostaService` para validação.

---

## 🏛️ Arquitetura

### Visão de Microserviços

O diagrama abaixo ilustra a comunicação de alto nível entre os serviços e seus bancos de dados PostgreSQL independentes.

![Arquitetura de Microserviços](docs/images/arquitetura-microservicos.png)

### Visão Interna (Arquitetura Hexagonal)

Cada microserviço (`PropostaService` e `ContratacaoService`) adota o padrão de Arquitetura Hexagonal. Isso isola o núcleo de negócios (Domain e Application) de detalhes externos (Frameworks, Banco de Dados, APIs).

![Arquitetura Hexagonal](docs/images/arquitetura-hexagonal.png)

---

## 💻 Tecnologias Utilizadas

* **.NET 8** (SDK)
* **C#**
* **ASP.NET Core Web API** (REST)
* **PostgreSQL** (Bancos de dados relacionais)
* **Docker** & **Docker Compose** (Ambiente de execução)
* **Entity Framework Core 8** (ORM para acesso a dados)
* **xUnit** & **Moq** (Testes de Unidade)
* **Swagger (Swashbuckle)** (Documentação da API)

### Padrões e Conceitos
* Arquitetura Hexagonal (Ports & Adapters)
* Domain-Driven Design (DDD)
* SOLID
* Clean Code
* Testes Unitários

---

## ⚙️ Pré-requisitos

Para executar este projeto, você precisará ter instalado:

* [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
* [Docker Desktop](https://www.docker.com/products/docker-desktop/)
* [Visual Studio 2022](https://visualstudio.microsoft.com/vs/) (ou VS Code)
* (Opcional) [Postman](https://www.postman.com/) ou Insomnia para testar as APIs.

---

## 🚀 Como Executar (Docker Compose - Recomendado)

Este é o método mais simples e recomendado. Ele irá construir as imagens, criar os bancos de dados, aplicar os scripts SQL e iniciar as duas APIs.

### 1. Preparar os Scripts de Banco de Dados

Para que o Docker crie as tabelas automaticamente, precisamos criar os seguintes arquivos:

1.  Crie a pasta: `[Raiz_do_Projeto]/docker/postgres/proposta-init/`
2.  Dentro dela, crie o arquivo `init-proposta-db.sql` com o script do `PropostaService`.
3.  Crie a pasta: `[Raiz_do_Projeto]/docker/postgres/contratacao-init/`
4.  Dentro dela, crie o arquivo `init-contratacao-db.sql` com o script do `ContratacaoService`.

*(Use os scripts SQL que forneci anteriormente para preencher esses arquivos .sql)*

### 2. Atualizar o `docker-compose.yml`

Substitua o conteúdo do seu arquivo `docker-compose.yml` (na raiz do projeto) por este. Ele foi atualizado para **montar os volumes** com os scripts SQL, inicializando os bancos automaticamente.

```yaml
version: '3.8'

services:
  # Banco de Dados do PropostaService
  proposta-db:
    image: postgres:15
    container_name: proposta-db
    environment:
      - POSTGRES_USER=postgres
      - POSTGRES_PASSWORD=mysecretpassword
      - POSTGRES_DB=GestaoSeguros_Propostas
    ports:
      - "5432:5432" # Expõe o banco na porta padrão do host
    volumes:
      # Monta o script de inicialização
      - ./docker/postgres/proposta-init:/docker-entrypoint-initdb.d
    restart: unless-stopped

  # Banco de Dados do ContratacaoService
  contratacao-db:
    image: postgres:15
    container_name: contratacao-db
    environment:
      - POSTGRES_USER=postgres
      - POSTGRES_PASSWORD=mysecretpassword
      - POSTGRES_DB=GestaoSeguros_Contratacao
    ports:
      - "5433:5432" # Expõe em outra porta (5433) para não colidir
    volumes:
      # Monta o script de inicialização
      - ./docker/postgres/contratacao-init:/docker-entrypoint-initdb.d
    restart: unless-stopped

  # API do PropostaService
  proposta-api:
    container_name: proposta-api
    build:
      context: . # Raiz do projeto
      dockerfile: src/PropostaService/GestaoSeguros.PropostaService.Api/Dockerfile
    ports:
      - "8080:8080" # Mapeia a porta 8080 do host para 8080 do container
    environment:
      - ASPNETCORE_URLS=http://+:8080
      # Conexão aponta para o nome do serviço 'proposta-db'
      - ConnectionStrings__PropostaDbConnection=Host=proposta-db;Port=5432;Database=GestaoSeguros_Propostas;Username=postgres;Password=mysecretpassword
    depends_on:
      - proposta-db 
    restart: on-failure

  # API do ContratacaoService
  contratacao-api:
    container_name: contratacao-api
    build:
      context: .
      dockerfile: src/ContratacaoService/GestaoSeguros.ContratacaoService.Api/Dockerfile
    ports:
      - "8081:8080"
    environment:
      - ASPNETCORE_URLS=http://+:8080
      - ConnectionStrings__ContratacaoDbConnection=Host=contratacao-db;Port=5432;Database=GestaoSeguros_Contratacao;Username=postgres;Password=mysecretpassword
      # URL para comunicação interna (Service Discovery)
      - ServiceUrls__PropostaService=http://proposta-api:8080
    depends_on:
      - contratacao-db
      - proposta-api
    restart: on-failure
