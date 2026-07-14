# Sistema de Gestão de Produtos e Estoque

Este é um sistema robusto de gestão de produtos, categorias e controle de movimentação de estoque desenvolvido em **.NET 8** utilizando **Minimal APIs**, orientado pelos princípios de **Clean Architecture (Arquitetura Limpa)** e **Domain-Driven Design (DDD)**.

A comunicação assíncrona/mensageria é realizada através do **MassTransit** integrado ao **RabbitMQ**.

---

## 🏗️ Arquitetura e Organização do Projeto

O projeto é estruturado em camadas lógicas para garantir separação de responsabilidades, testabilidade e flexibilidade tecnológica:

```
├── Domain/                 # Camada de Domínio (Negócio Puro)
│   ├── Entities/           # Entidades ricas com encapsulamento de regras (invariantes)
│   └── Repositories/       # Interfaces dos repositórios
│
├── Application/            # Camada de Aplicação (Casos de Uso)
│   ├── DTOs/               # Objetos de transferência de dados (Request/Response)
│   ├── Validators/         # Validadores de DTOs utilizando FluentValidation
│   └── Services/           # Serviços que coordenam os fluxos e publicam eventos
│
├── Infrastructure/         # Camada de Infraestrutura (Acesso Externo)
│   ├── Data/               # DbContext (EF Core configurado para PostgreSQL)
│   ├── Repositories/       # Implementação física das interfaces de repositório
│   └── Messaging/          # Consumidores (Consumers) de mensageria do RabbitMQ
│
├── API/                    # Apresentação / Ponto de Entrada (ASP.NET)
│   ├── Endpoints/          # Mapeamento e desacoplamento das rotas HTTP
│   └── Middleware/         # Interceptador global de exceções (GlobalExceptionHandler)
│
├── productManagement.Tests/# Projeto de Testes Unitários (Estrutura espelhada)
│   ├── Domain/             # Testes de regras e invariantes de negócio de domínio
│   ├── Application/        # Testes de validadores e mock-tests de Use Cases/Services
│   └── Infrastructure/     # Testes de integração/banco de dados em memória SQLite
│
└── Program.cs              # Composition Root (Configuração de DI e Pipeline)
```

### Principais Padrões Aplicados:
1.  **Entidades Ricas (Rich Entities):** As entidades de domínio (`Product`, `Category`, `Inventory`, `StockMovement`) possuem construtores bem definidos, setters privados e métodos específicos para alteração de estado (ex: `AddStock`, `RemoveStock`), impedindo que regras de negócio sejam burladas ou que o estado fique inconsistente.
2.  **Validação de Entrada:** Uso do **FluentValidation** integrado com retorno padronizado no formato **ProblemDetails (RFC 7807)** via middleware global.
3.  **Repository Pattern:** Interfaces de dados no domínio garantindo desacoplamento do EF Core / Banco físico.
4.  **Eventos de Integração:** Publicação de eventos assíncronos no RabbitMQ (como `ProductCreatedEvent` e `StockMovementCreatedEvent`) consumidos de forma transparente por consumers desacoplados.

---

## 🛠️ Tecnologias Utilizadas

*   **.NET 8 (ASP.NET Core)**
*   **Entity Framework Core**
*   **PostgreSQL** (Banco de dados relacional)
*   **RabbitMQ** (Message Broker)
*   **MassTransit 8.3.6** (Abstração de mensageria de código aberto)
*   **FluentValidation** (Validações fluídas)
*   **xUnit & Moq** (Suíte de Testes)

---

## 🚀 Como Executar o Projeto

### Pré-requisitos
*   [Docker](https://www.docker.com/) instalado em sua máquina.

### Passos para Inicialização
Na pasta raiz do projeto (onde está o arquivo `docker-compose.yml`), execute:

```bash
# Constrói as imagens e inicia os containers em segundo plano
docker compose up -d --build
```

O Docker irá baixar e subir três serviços principais:
1.  `postgres` na porta `5432`
2.  `rabbitmq` nas portas `5672` (AMQP) e `15672` (Web UI de Gerenciamento)
3.  `webapi` na porta `5000` (mapeada para a porta interna default do container `8080`)

### Documentação da API (Swagger)
Assim que os containers iniciarem com sucesso, você poderá visualizar a documentação interativa das rotas pelo navegador em:
*   👉 **[http://localhost:5000/index.html](http://localhost:5000/index.html)**

---

## 🧪 Como Executar os Testes Unitários

Para compilar e rodar os testes unitários sem necessidade de possuir o .NET SDK instalado fisicamente em sua máquina host, execute o comando abaixo utilizando um container SDK oficial:

```bash
docker run --rm -v "$(pwd)":/src -w /src mcr.microsoft.com/dotnet/sdk:8.0 dotnet test productManagement.Tests/productManagement.Tests.csproj
```

---

## 📋 Endpoints REST Disponíveis

### 📦 Produtos (`/products`)
*   `GET /products` (Suporta `page`, `pageSize`, `searchTerm`, `categoryId`, `sortBy`, `sortOrder`)
*   `GET /products/{id}`
*   `POST /products`
*   `PUT /products/{id}`
*   `DELETE /products/{id}` (Exclusão em cascata: remove estoque e histórico de movimentações)

### 📁 Categorias (`/categories`)
*   `GET /categories` (Suporta `page`, `pageSize`, `searchTerm`)
*   `GET /categories/{id}`
*   `POST /categories`
*   `PUT /categories/{id}`
*   `DELETE /categories/{id}` (Define categoria como `null` nos produtos relacionados)

### 📈 Estoque/Inventário (`/inventory`)
*   `GET /inventory` (Suporta `page`, `pageSize`, `searchTerm`, `isLowStock`)
*   `GET /inventory/{productId}`
*   `PUT /inventory/{productId}` (Atualiza o estoque mínimo para alerta de baixo estoque)

### 🔄 Movimentações de Estoque (`/stock-movements`)
*   `GET /stock-movements` (Suporta `page`, `pageSize`, `productId`, `type`)
*   `POST /stock-movements` (Realiza entradas/saídas no estoque de forma atômica com transação em banco de dados e validações)

### 📊 Dashboard (`/dashboard`)
*   `GET /dashboard` (Contadores rápidos de totais de produtos, categorias, quantidade em estoque, avaliação financeira do estoque, alertas de estoque baixo e últimas 5 movimentações)
