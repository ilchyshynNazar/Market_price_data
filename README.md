# Market Price API Service

This is a REST API service built with **.NET 8** and **Clean Architecture**. The service provides real-time and historical market asset price information by integrating with the **Fintacharts** platform.

## 🚀 Features

* **Asset Management**: Retrieve a list of all supported market assets.
* **Price Tracking**: Get price information for specific assets with update timestamps.
* **Real-time Data**: Integrated with **Fintacharts Web-Socket API** for live updates.
* **Historical Data**: Fetched via **Fintacharts REST API**.
* **Background Services**: Automated synchronization of instruments and prices.

## 🛠 Tech Stack

* **Framework**: .NET 8 (ASP.NET Core)
* **Database**: PostgreSQL
* **ORM**: Entity Framework Core
* **Real-time**: WebSockets
* **Containerization**: Docker & Docker Compose

---

## 🏗 How to Run

### 1️⃣ Prerequisites

* [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
* [Docker Desktop](https://www.docker.com/products/docker-desktop)

### 2️⃣ Clone the Repository

```bash
git clone https://github.com/ilchyshynNazar/Market_price_data.git
cd Market_price_data
```

### 3️⃣ Database Setup (via Docker)

To start the PostgreSQL database container, run:

```bash
docker run --name marketprice-db \
  -e POSTGRES_USER=postgres \
  -e POSTGRES_PASSWORD=1111 \
  -e POSTGRES_DB=marketpriceapidb \
  -p 5435:5432 -d postgres
```

### 4️⃣ Configuration

The application is pre-configured to connect to the Fintacharts test environment. Settings are located in `appsettings.json`:

```json
{
  "FintachartsSettings": {
    "BaseUrl": "https://platform.fintacharts.com",
    "WsUrl": "wss://platform.fintacharts.com",
    "Username": "r_test@fintatech.com",
    "Password": "kisfiz-vUnvy9-sopnyv"
  }
}
```

### 5️⃣ Running the Application

From the root directory, navigate to the API project and run:

```bash
cd MarketPriceApi
dotnet run
```

Once started, access the Swagger UI at:
[https://localhost:7111/swagger](https://localhost:7111/swagger)

---

## 📂 Project Structure

* **MarketPriceApi**: Entry point, Controllers, and Middleware.
* **Application**: Business logic, Interfaces, and Services.
* **Infrastructure**: Data Access (EF Core), External API Clients, and Background Services.
* **Domain**: Core Entities and Models.

---

## 📡 API Endpoints

| Method | Endpoint              | Description                                        |
| ------ | --------------------- | -------------------------------------------------- |
| GET    | /api/instruments      | Get list of supported market assets.               |
| GET    | /api/prices/{assetId} | Get price & last update time for a specific asset. |
