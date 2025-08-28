# Inquiries Management System

A comprehensive full-stack application for managing customer inquiries with modern Angular frontend and .NET 8 Web API backend.

## 📋 Project Overview

This repository contains a complete inquiries management system with:

- **Angular Frontend** (`inquiries-app/`) - Modern, responsive UI with Material Design
- **.NET 8 Web API** (`Inquiries.Api/`) - Robust backend with advanced features
- **Comprehensive Testing** (`Inquiries.Tests/`) - Unit and integration tests

### Frontend Features (Angular)

- ✅ Modern UI with Material Design 3
- ✅ Responsive design with glassmorphism effects
- ✅ Light theme with clean, professional styling
- ✅ Form validation and user-friendly interfaces
- ✅ Real-time data interaction with API

### Backend Features (.NET 8 API)

- ✅ Customer inquiry management (Create, Read, Update, Delete)
- ✅ Multi-department support with JSON array storage
- ✅ Advanced pagination and filtering
- ✅ Monthly reports with historical comparisons
- ✅ Global exception handling with correlation tracking
- ✅ CORS support for cross-origin requests
- ✅ Comprehensive Swagger documentation
- ✅ Entity Framework Core with InMemory database
- ✅ Robust error handling and logging
- ✅ Full test coverage (64 tests)

## 🏗️ Architecture and Folder Structure

The project follows Clean Architecture principles with clear separation of concerns:

```
Inquiries/
├── Inquiries.Api/                      # Main API project
│   ├── Controllers/                    # API endpoints
│   │   ├── InquiriesController.cs     # CRUD operations with paging/filtering
│   │   ├── ReportsController.cs       # Analytics and reporting endpoints
│   │   └── TestController.cs          # Test endpoints for middleware validation
│   ├── Data/                          # Data access layer
│   │   ├── AppDbContext.cs            # Entity Framework context
│   │   └── DataSeeder.cs              # Sample data seeding
│   ├── DTOs/                          # Data Transfer Objects
│   │   ├── InquiryCreateDto.cs        # Creation input model
│   │   ├── InquiryUpdateDto.cs        # Update input model
│   │   ├── InquiryReadDto.cs          # Response model
│   │   ├── InquiryQueryParameters.cs  # Query filtering parameters
│   │   ├── PagedResult.cs             # Pagination wrapper
│   │   └── ReportDtos.cs              # Reporting models
│   ├── Extensions/                    # Utility extensions
│   │   └── InquiryMappingExtensions.cs # Entity-DTO mapping
│   ├── Middleware/                    # Custom middleware
│   │   └── GlobalExceptionMiddleware.cs # Global error handling
│   ├── Models/                        # Domain entities
│   │   └── Inquiry.cs                 # Core inquiry entity
│   ├── Repositories/                  # Data access abstraction
│   │   ├── IInquiryRepository.cs      # Repository interface
│   │   └── InquiryRepository.cs       # EF Core implementation
│   ├── Services/                      # Business logic layer
│   │   ├── IInquiryService.cs         # Service interface
│   │   ├── InquiryService.cs          # Business logic implementation
│   │   ├── IReportsService.cs         # Reporting interface
│   │   └── ReportsService.cs          # Reporting business logic
│   └── Program.cs                     # Application entry point & DI configuration
│
├── Inquiries.Tests/                    # Test project
│   ├── AppDbContextTests.cs           # Database context tests
│   ├── InquiriesControllerTests.cs    # Controller integration tests
│   ├── InquiryRepositoryTests.cs      # Repository unit tests
│   ├── InquiryServiceTests.cs         # Service unit tests (22 tests)
│   ├── ReportsServiceTests.cs         # Reporting tests (14 tests)
│   └── GlobalExceptionMiddlewareTests.cs # Middleware integration tests (7 tests)
│
└── README.md                          # This documentation
```

### Architecture Patterns

- **Repository Pattern**: Abstracts data access logic
- **Service Pattern**: Contains business logic and validation
- **Dependency Injection**: Loose coupling and testability
- **DTO Pattern**: Clean API contracts and data validation
- **Middleware Pattern**: Cross-cutting concerns (error handling, CORS)

## 🛠️ Tech Stack

### Core Technologies
- **.NET 8** - Latest LTS framework with improved performance
- **ASP.NET Core 8** - Modern web API framework
- **Entity Framework Core 9.0.8** - ORM with LINQ support
- **C# 12** - Latest language features

### Development Tools
- **Swagger/OpenAPI** - API documentation and testing
- **xUnit** - Unit testing framework
- **Moq** - Mocking framework for unit tests
- **Microsoft.AspNetCore.Mvc.Testing** - Integration testing

### Pros and Cons

#### ✅ Pros
- **High Performance**: .NET 8 offers excellent performance characteristics
- **Modern Language Features**: C# 12 provides latest language improvements
- **Rich Ecosystem**: Extensive NuGet package ecosystem
- **Cross-Platform**: Runs on Windows, Linux, macOS
- **Strong Typing**: Compile-time error detection
- **Excellent Tooling**: Visual Studio, VS Code, Rider support
- **Built-in DI**: Native dependency injection container
- **Robust Testing**: Comprehensive testing frameworks

#### ⚠️ Cons
- **Learning Curve**: Requires .NET ecosystem knowledge
- **Memory Usage**: Higher memory footprint than some alternatives
- **Windows Heritage**: Some legacy Windows-centric patterns
- **Deployment Size**: Larger deployment packages compared to minimal frameworks

## 🚀 Setup Instructions

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- IDE: Visual Studio 2022, VS Code, or JetBrains Rider

### Quick Start

1. **Clone the repository**
   ```bash
   git clone [REPOSITORY_URL]
   cd inquiries
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the solution**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   cd Inquiries.Api
   dotnet run
   ```

5. **Access the API**
   - Swagger UI: https://localhost:5096/swagger
   - API Base URL: https://localhost:5096/api

### Development Workflow

```bash
# Watch mode for development
dotnet watch run --project Inquiries.Api

# Run all tests
dotnet test

# Run specific test category
dotnet test --filter "InquiryServiceTests"

# Build for production
dotnet publish -c Release -o ./publish
```

## 🗄️ Database Configuration

### Current Setup (InMemory)
The project currently uses Entity Framework InMemory database for development and testing:

```csharp
// Program.cs
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("InquiriesInMemoryDb"));
```

### Switching to Real Database

#### SQL Server Configuration

1. **Install SQL Server package**
   ```bash
   dotnet add package Microsoft.EntityFrameworkCore.SqlServer
   ```

2. **Update Program.cs**
   ```csharp
   // Replace InMemory configuration with:
   builder.Services.AddDbContext<AppDbContext>(options =>
       options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
   ```

3. **Add connection string to appsettings.json**
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=InquiriesDb;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

4. **Create and run migrations**
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

#### PostgreSQL Configuration

1. **Install PostgreSQL package**
   ```bash
   dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
   ```

2. **Update Program.cs**
   ```csharp
   builder.Services.AddDbContext<AppDbContext>(options =>
       options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
   ```

3. **Add connection string**
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=inquiries;Username=postgres;Password=yourpassword"
     }
   }
   ```

## 🔒 Security Considerations

### Current Security Features
- **HTTPS Redirection**: All traffic redirected to secure connections
- **CORS Configuration**: Environment-aware cross-origin policies
- **Input Validation**: DTO validation with data annotations
- **Global Error Handling**: Prevents sensitive information leakage

### Recommended Production Enhancements

#### JWT Authentication Implementation

```csharp
// Program.cs - Add JWT authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]))
        };
    });

// Add to middleware pipeline
app.UseAuthentication();
app.UseAuthorization();
```

#### Production CORS Configuration

```csharp
// Program.cs - Production CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("ProductionCorsPolicy", policy =>
    {
        policy.WithOrigins("https://yourdomain.com", "https://app.yourdomain.com")
              .WithMethods("GET", "POST", "PUT", "DELETE")
              .WithHeaders("Content-Type", "Authorization")
              .AllowCredentials();
    });
});
```

#### Additional Security Measures

- **Rate Limiting**: Implement request throttling
- **Input Sanitization**: Validate and sanitize all inputs
- **SQL Injection Protection**: Use parameterized queries (already implemented with EF Core)
- **API Versioning**: Version your API endpoints
- **Health Checks**: Monitor application health
- **Logging**: Comprehensive security event logging

### Environment Variables

```bash
# Production environment variables
ASPNETCORE_ENVIRONMENT=Production
JWT_SECRET_KEY=your-256-bit-secret-key
CONNECTION_STRING=your-production-connection-string
CORS_ORIGINS=https://yourdomain.com,https://app.yourdomain.com
```

## 🛡️ Error Handling Approach

### Global Exception Middleware

The application implements a comprehensive error handling strategy:

#### RFC 7807 Compliant Responses
All errors return standardized ProblemDetails responses:

```json
{
  "status": 500,
  "title": "Internal Server Error",
  "detail": "An unexpected error occurred while processing your request.",
  "instance": "/api/inquiries/123",
  "type": "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1",
  "traceId": "00-8eb7b739152d0af7b80304e612ee0b56-6de55ceb6da102c5-00",
  "timestamp": "2025-08-23T10:30:45.123Z"
}
```

#### Exception Type Mapping

| Exception Type | HTTP Status | Description |
|---|---|---|
| `ArgumentException` | 400 Bad Request | Invalid input parameters |
| `ArgumentNullException` | 400 Bad Request | Missing required parameters |
| `UnauthorizedAccessException` | 401 Unauthorized | Access denied |
| `NotImplementedException` | 501 Not Implemented | Feature not available |
| `TimeoutException` | 408 Request Timeout | Operation timed out |
| Others (including `InvalidOperationException`) | 500 Internal Server Error | Unexpected errors |

#### Correlation Tracking
- **TraceId**: Unique identifier for request correlation
- **Structured Logging**: Contextual logging with request details
- **Environment-Aware Details**: Debug information in development, minimal details in production

#### Validation Errors
Service layer validation returns detailed error collections:

```json
{
  "isSuccess": false,
  "data": null,
  "errors": [
    "The Name field is required.",
    "Email address is not valid.",
    "At least one department must be selected."
  ]
}
```

## 🧪 Testing Instructions

### Test Categories

The project includes comprehensive testing with **64 total tests**:

#### Unit Tests (50 tests)
- **InquiryServiceTests** (22 tests): Business logic validation
- **ReportsServiceTests** (14 tests): Reporting calculations and edge cases
- **InquiryRepositoryTests** (7 tests): Data access layer
- **AppDbContextTests** (7 tests): Database context validation

#### Integration Tests (14 tests)
- **InquiriesControllerTests** (7 tests): End-to-end API testing
- **GlobalExceptionMiddlewareTests** (7 tests): Middleware behavior validation

### Running Tests

```bash
# Run all tests
dotnet test

# Run with detailed output
dotnet test --verbosity normal

# Run specific test class
dotnet test --filter "InquiryServiceTests"

# Run tests with coverage (requires coverlet)
dotnet test --collect:"XPlat Code Coverage"

# Watch mode for TDD
dotnet watch test
```

### Test Coverage Areas

- ✅ **CRUD Operations**: Create, Read, Update, Delete functionality
- ✅ **Validation**: Input validation and business rules
- ✅ **Paging and Filtering**: Query parameter handling
- ✅ **Error Handling**: Exception scenarios and edge cases
- ✅ **Reporting**: Monthly/yearly aggregations and calculations
- ✅ **Middleware**: Global error handling and CORS
- ✅ **Data Access**: Repository pattern implementation
- ✅ **Integration**: End-to-end API behavior

### Sample Test Output

```
Test run for Inquiries.Tests.dll (.NET 8.0)
Microsoft (R) Test Execution Command Line Tool Version 17.8.0

Starting test execution, please wait...
A total of 64 test files matched the specified pattern.

Passed! - Failed: 0, Passed: 64, Skipped: 0, Total: 64, Duration: 2.8s
```

### Testing Best Practices

- **AAA Pattern**: Arrange, Act, Assert structure
- **Mocking**: Isolated unit tests using Moq
- **Integration Testing**: Real HTTP requests with TestServer
- **Edge Cases**: Boundary conditions and error scenarios
- **Data-Driven Tests**: Parameterized tests with `[Theory]` and `[InlineData]`

## 📊 API Endpoints

### Inquiries Management

```http
GET    /api/inquiries              # Get all inquiries (with paging/filtering)
GET    /api/inquiries/{id}         # Get specific inquiry
POST   /api/inquiries              # Create new inquiry
PUT    /api/inquiries/{id}         # Update existing inquiry
DELETE /api/inquiries/{id}         # Delete inquiry
```

### Reporting

```http
GET    /api/reports/monthly        # Monthly department statistics
GET    /api/reports/yearly         # Yearly summary
```

### Development/Testing

```http
GET    /api/test/success           # Test successful response
GET    /api/test/exception         # Test error handling (500)
GET    /api/test/argument-exception # Test validation error (400)
GET    /api/test/unauthorized      # Test unauthorized error (401)
GET    /api/test/cors              # Test CORS configuration
```

## 🔗 Project Links

<!-- Add your actual project links here -->

### Repository
- **GitHub**: [Add your GitHub repository URL here]
- **Azure DevOps**: [Add your Azure DevOps URL here]
- **GitLab**: [Add your GitLab URL here]

### Documentation
- **API Documentation**: Available at `/swagger` when running locally
- **Postman Collection**: [Add Postman collection link]
- **Design Documents**: [Add Google Drive/OneDrive link to design docs]

### Deployment
- **Development**: [Add development environment URL]
- **Staging**: [Add staging environment URL]
- **Production**: [Add production environment URL]

---

## 📝 Additional Notes

### Performance Considerations
- **InMemory Database**: Current setup is for development only
- **Production Database**: Switch to SQL Server/PostgreSQL for production
- **Caching**: Consider adding Redis for frequently accessed data
- **Rate Limiting**: Implement for production environments

### Monitoring and Observability
- **Application Insights**: For Azure deployments
- **Serilog**: Structured logging implementation
- **Health Checks**: `/health` endpoint for monitoring
- **Metrics**: Custom metrics for business KPIs

### Future Enhancements
- [ ] JWT Authentication and Authorization
- [ ] API Versioning
- [ ] Caching layer (Redis)
- [ ] File upload capabilities
- [ ] Email notifications
- [ ] Audit logging
- [ ] Advanced search with Elasticsearch
- [ ] Real-time updates with SignalR

---

**Built with ❤️ using .NET 8 and ASP.NET Core**
