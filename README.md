# 🛠️ Simple Order Management API

🚀 **ASP.NET Core API for managing orders with JWT authentication and SQL Server integration.**

---

## 📌 Features

✅ RESTful API (CRUD for Orders)  
✅ Authentication with JWT  
✅ SQL Server Database Integration  
✅ Entity Framework Core (EF Core)  
✅ `.env` for Environment Variables

---

## 📌 Setup & Installation

### 1️⃣ **Clone Repository**

```bash
git clone https://github.com/your-username/simple-order-management-backend.git
cd simple-order-management-backend
```

### 2️⃣ **Install Dependencies**

```bash
dotnet restore
```

### 3️⃣ **Configure .env (Environment Variables)**

```bash
ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=OrderDB;User Id=sa;Password=YourStrong!Passw0rd;"
JwtSettings__SecretKey="your-secure-secret-key"
JwtSettings__Issuer="your-api"
JwtSettings__Audience="your-client-app"
JwtSettings__ExpiryMinutes=60
```

### 4️⃣ **Apply Database Migrations**

```bash
dotnet ef database update
```

### 5️⃣ **Run the API**

```bash
dotnet run
```

## 🛠️ Author

```md
📍 GitHub: [princesuke](https://github.com/princesuke/)
```
