# ASP.NET Core Web API Project

A backend Web API project built with **ASP.NET Core 9**, **Entity Framework Core**, **SQL Server**, **ASP.NET Core Identity**, and **JWT Authentication**.

The project demonstrates building RESTful API endpoints, working with Entity Framework Core and relational data, implementing user registration and login with Identity, securing endpoints with JWT authentication, and consuming the API from both a C# Console application and an external HTML page.

---

## 🚀 Features

- RESTful Web API endpoints
- Department and Employee management
- Entity Framework Core with SQL Server
- Code First approach with EF Core Migrations
- Entity relationships between Departments and Employees
- DTOs for controlling API responses and requests
- Model Binding
- ASP.NET Core Identity
- User Registration
- User Login
- Password hashing and validation through ASP.NET Core Identity
- JWT-based authentication
- Role claims inside JWT tokens
- Protected API endpoints using `[Authorize]`
- CORS configuration
- Swagger / OpenAPI
- C# Console application consuming the API
- External HTML page consuming the API using jQuery AJAX

---

## 🛠️ Technologies

- **C#**
- **.NET 9**
- **ASP.NET Core Web API**
- **Entity Framework Core 9**
- **SQL Server / LocalDB**
- **ASP.NET Core Identity**
- **JWT (JSON Web Token)**
- **Swagger / OpenAPI**
- **jQuery**
- **HTML5**
- **Git & GitHub**

---

## 📁 Project Structure

```text
WebApiProj/
│
├── WebApiDotNet/
│   └── WebApiDotNet/
│       ├── Controllers/
│       │   ├── AccountController.cs
│       │   ├── BindingController.cs
│       │   └── DepartmentController.cs
│       │
│       ├── DTO/
│       │   ├── DeptWithEmpCountDTO.cs
│       │   ├── LoginDto.cs
│       │   └── RegisterDTO.cs
│       │
│       ├── Migrations/
│       │
│       ├── Models/
│       │   ├── ApplicationUser.cs
│       │   ├── Department.cs
│       │   ├── Employee.cs
│       │   └── ITIContext.cs
│       │
│       ├── Program.cs
│       ├── appsettings.json
│       └── WebApiDotNet.csproj
│
├── ServiceConsumer/
│   └── ServiceConsumer/
│       ├── Models/
│       │   └── Dept.cs
│       ├── Program.cs
│       └── ServiceConsumer.csproj
│
├── page1.html
└── WebApiSolution/
    └── WebApiSolution.sln
```

---

# 🔐 Authentication

The project uses **ASP.NET Core Identity** for user management and **JWT Bearer Authentication** for securing API endpoints.

### Application User

The application defines a custom user class:

```csharp
public class ApplicationUser : IdentityUser
{
}
```

This allows the application to use the built-in Identity functionality while keeping the user model extensible for future application-specific properties.

### Registration

Users can create an account through:

```http
POST /api/Account/register
```

Example request:

```json
{
  "userName": "john",
  "email": "john@example.com",
  "password": "Password123!"
}
```

The password is handled by ASP.NET Core Identity and is stored as a secure password hash rather than plain text.

---

## 🔑 Login & JWT

Users can authenticate through:

```http
POST /api/Account/login
```

Example request:

```json
{
  "userName": "john",
  "password": "Password123!"
}
```

If the credentials are valid, the API generates a JWT containing user claims such as:

- User ID
- Username
- JWT ID
- User roles

Example response:

```json
{
  "token": "YOUR_JWT_TOKEN",
  "expiration": "2026-09-03T20:00:00"
}
```

The generated token can then be sent with authenticated requests using:

```http
Authorization: Bearer <token>
```

---

# 🏢 Department API

The `DepartmentController` provides endpoints for working with departments.

## Get All Departments

```http
GET /api/Department
```

Returns all departments.

---

## Get Department by ID

```http
GET /api/Department/{id}
```

Example:

```http
GET /api/Department/1
```

---

## Get Department by Name

```http
GET /api/Department/{name}
```

Example:

```http
GET /api/Department/IT
```

---

## Add Department

```http
POST /api/Department
```

Example request:

```json
{
  "name": "IT",
  "managerName": "John Doe"
}
```

---

## Update Department

```http
PUT /api/Department/{id}
```

Example:

```http
PUT /api/Department/1
```

Example request:

```json
{
  "name": "Information Technology",
  "managerName": "John Doe"
}
```

---

## Get Departments with Employee Count

```http
GET /api/Department/Count
```

This endpoint returns department information together with the number of employees in each department.

This endpoint is protected with:

```csharp
[Authorize]
```

Therefore, a valid JWT access token is required.

Example response:

```json
[
  {
    "id": 1,
    "name": "IT",
    "empCount": 5
  }
]
```

---

# 📦 DTOs

The project uses Data Transfer Objects to control the data exchanged between the client and the API.

### RegisterDTO

Used for user registration.

```text
Username
Email
Password
```

### LoginDto

Used for user authentication.

```text
Username
Password
```

### DeptWithEmpCountDTO

Used to return department information together with its employee count.

```text
Id
Name
EmpCount
```

---

# 🗄️ Database

The project uses:

- Entity Framework Core
- SQL Server / LocalDB
- Code First migrations

The main database context is:

```csharp
ITIContext
```

It inherits from:

```csharp
IdentityDbContext<ApplicationUser>
```

and contains:

- Departments
- Employees
- ASP.NET Core Identity tables

The project also contains EF Core migrations for creating and updating the database schema.

---

# 🌐 CORS

CORS is configured to allow requests from external clients.

The current development configuration allows:

```text
Any Origin
Any Method
Any Header
```

This allows the HTML client and other external consumers to communicate with the API during development.

> For a production application, CORS should be restricted to trusted origins instead of allowing any origin.

---

# 🧪 Swagger / OpenAPI

Swagger is enabled in the development environment to make it easier to test and explore the API endpoints.

After running the API, Swagger can be accessed through the Swagger UI URL provided by ASP.NET Core.

---

# 💻 C# Service Consumer

The project includes a separate **C# Console Application** that consumes the Web API using `HttpClient`.

The consumer sends an HTTP request to retrieve a department:

```http
GET /api/Department/{id}
```

The response is deserialized into a `Dept` model and displayed in the console.

Example output:

```text
ID: 1
Name: IT
ManagerName: John Doe
```

This demonstrates how an external .NET application can consume an ASP.NET Core Web API.

---

# 🌍 HTML Client

The project also contains an external HTML page:

```text
page1.html
```

The page uses **jQuery AJAX** to call the Department API.

The user enters a department ID and the page sends a request to:

```http
GET /api/Department/{id}
```

The returned department name is then displayed on the page.

This demonstrates consuming the Web API from a client outside the ASP.NET Core application.

---

# 🧩 Model Binding

The project includes a `BindingController` demonstrating ASP.NET Core model binding.

The API can bind route parameters directly to an object:

```http
GET /api/Binding/{name}/{id}/{managerName}
```

using:

```csharp
[FromRoute] Department dept
```

This demonstrates how ASP.NET Core can map incoming route values to an object.

---

# ⚙️ Getting Started

## Prerequisites

Make sure the following are installed:

- .NET 9 SDK
- Visual Studio 2022 or later
- SQL Server LocalDB
- Git

---

## 1. Clone the Repository

```bash
git clone https://github.com/YOUR_USERNAME/WebApiProj.git
```

Navigate to the project directory:

```bash
cd WebApiProj
```

---

## 2. Configure the Database

Update the connection string in:

```text
WebApiDotNet/appsettings.json
```

Example development configuration:

```json
"ConnectionStrings": {
  "cs": "Server=(localdb)\\MSSQLLocalDB;Database=WebApiDotNet;Trusted_Connection=True;"
}
```

Make sure SQL Server LocalDB is available on your machine.

---

## 3. Configure JWT

Configure the JWT settings in `appsettings.json`:

```json
"JWT": {
  "SecretKey": "YOUR_SECRET_KEY",
  "AudienceIP": "YOUR_AUDIENCE",
  "IssuerIP": "YOUR_ISSUER"
}
```

**Do not commit real production secrets to GitHub.**

For a production application, JWT secrets and other credentials should be stored using a secure configuration mechanism such as environment variables or user secrets.

---

## 4. Apply EF Core Migrations

From the Web API project directory:

```bash
dotnet ef database update
```

This creates/updates the database using the existing EF Core migrations.

---

## 5. Run the Web API

From Visual Studio, set `WebApiDotNet` as the startup project and run the application.

Alternatively:

```bash
dotnet run
```

The API will start using the configured HTTP/HTTPS development URLs.

---

# 🧪 Testing the API

You can test the API using:

- Swagger
- Postman
- Browser for GET endpoints
- The included C# Console Consumer
- The included HTML client

A typical authentication flow is:

```text
Register
   ↓
Login
   ↓
Receive JWT
   ↓
Send JWT with Authorization header
   ↓
Access protected endpoints
```

---

# 📌 Main Concepts Demonstrated

This project was built to practice and demonstrate:

- ASP.NET Core Web API fundamentals
- REST API design
- Controllers and routing
- HTTP verbs
- Model Binding
- DTOs
- Entity Framework Core
- SQL Server
- Relationships
- EF Core Migrations
- Dependency Injection
- ASP.NET Core Identity
- Password hashing
- Authentication vs Authorization
- JWT Authentication
- Claims
- Role-based claims
- `[Authorize]`
- CORS
- Swagger
- Consuming APIs from .NET
- Consuming APIs from HTML/JavaScript

---

# 🔮 Possible Future Improvements

Some improvements that could be added in future versions include:

- Service and Repository layers
- Better separation of concerns
- Global exception handling
- FluentValidation
- More comprehensive API validation
- Refresh tokens
- Role management endpoints
- Pagination and filtering
- More advanced authorization policies
- Automated unit and integration tests
- Docker support
- Production-ready configuration and secret management

---

# 👨‍💻 Author

**Ahmed Raafat**

Backend .NET Developer in progress.

This project was developed as part of my practical learning journey in **C#, ASP.NET Core, Entity Framework Core, SQL Server, Authentication, and Web API development**.
