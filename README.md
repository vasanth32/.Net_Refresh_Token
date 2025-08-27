# JWT and Refresh Token API Demo

This .NET Core Web API demonstrates the implementation of JWT (JSON Web Token) authentication with refresh tokens. It's designed to teach the core concepts and best practices around token-based authentication.

## 🎯 Learning Objectives

By studying this project, you'll understand:

1. **JWT Tokens**: Short-lived tokens containing user claims
2. **Refresh Tokens**: Long-lived tokens used to generate new JWT tokens
3. **Token Security**: Best practices for storing and handling tokens
4. **Authentication Flow**: Complete auth workflow from login to logout

## 🔑 Key Concepts

### JWT Tokens
- **Purpose**: Authorize API requests
- **Lifespan**: Short (15 minutes in this demo)
- **Storage**: Client-side (localStorage, memory, etc.)
- **Content**: Contains user claims (ID, username, email)
- **Security**: Stateless, cryptographically signed

### Refresh Tokens
- **Purpose**: Generate new JWT tokens when they expire
- **Lifespan**: Long (7 days in this demo)
- **Storage**: HTTP-only cookies (secure)
- **Content**: Random string, stored in database
- **Security**: Can be revoked, tracked per user

### Why Use Both?
1. **Security**: If JWT is compromised, it expires quickly
2. **User Experience**: Users don't need to login frequently
3. **Control**: Refresh tokens can be revoked immediately
4. **Scalability**: JWTs are stateless, refresh tokens provide state when needed

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- Visual Studio or VS Code

### Running the Application

1. **Clone/Download** this project
2. **Navigate** to the project directory
3. **Run** the application:
   ```bash
   dotnet run
   ```
4. **Open** your browser to `https://localhost:5001` (Swagger UI)

## 📋 API Endpoints

### Authentication Endpoints

#### POST `/api/auth/register`
Register a new user account.

**Request Body:**
```json
{
  "username": "johndoe",
  "email": "john@example.com",
  "password": "password123"
}
```

**Response:**
```json
{
  "message": "Registration successful",
  "user": {
    "id": 1,
    "username": "johndoe",
    "email": "john@example.com"
  },
  "jwtToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

#### POST `/api/auth/login`
Authenticate with email and password.

**Request Body:**
```json
{
  "email": "john@example.com",
  "password": "password123"
}
```



#### POST `/api/auth/refresh-token`
Get a new JWT token using refresh token.

**Request Body:**
```json
{
  "refreshToken": "your-refresh-token-here"
}
```

#### POST `/api/auth/logout`
Logout and revoke refresh token.

#### POST `/api/auth/revoke-token`
Manually revoke a refresh token.

### Protected Endpoints

#### GET `/api/user/profile`
Get current user profile (requires JWT token).

**Headers:**
```
Authorization: Bearer your-jwt-token-here
```

#### GET `/api/user/all`
Demo protected endpoint showing token validation.

## 🔄 Authentication Flow

### 1. Initial Login
```mermaid
sequenceDiagram
    participant Client
    participant API
    participant DB
    
    Client->>API: POST /auth/login (email, password)
    API->>DB: Validate credentials
    DB-->>API: User data
    API->>API: Generate JWT + Refresh Token
    API->>DB: Store refresh token
    API-->>Client: JWT + Refresh Token (in cookie)
```

### 2. API Request with JWT
```mermaid
sequenceDiagram
    participant Client
    participant API
    
    Client->>API: GET /user/profile (Authorization: Bearer JWT)
    API->>API: Validate JWT signature & expiration
    API-->>Client: User profile data
```

### 3. Token Refresh
```mermaid
sequenceDiagram
    participant Client
    participant API
    participant DB
    
    Client->>API: POST /auth/refresh-token (refresh token)
    API->>DB: Validate refresh token
    DB-->>API: Token valid
    API->>API: Generate new JWT + Refresh Token
    API->>DB: Revoke old, store new refresh token
    API-->>Client: New JWT + New Refresh Token
```

## 🛡️ Security Features

### Token Security
- **JWT Signing**: Uses HMAC SHA256 with secret key
- **Token Expiration**: Short-lived JWTs (15 minutes)
- **Refresh Token Storage**: HTTP-only cookies
- **Token Revocation**: Refresh tokens can be revoked
- **IP Tracking**: Tracks IP addresses for token operations

### Password Security
- **Hashing**: Uses BCrypt for password hashing
- **Salt**: Automatic salt generation with BCrypt

### Database Security
- **In-Memory**: Uses in-memory database for demo
- **Unique Constraints**: Email and username uniqueness
- **Cascade Delete**: Refresh tokens deleted with user

## 🧪 Testing the API

### Using Swagger UI
1. Navigate to `https://localhost:5001`
2. Use the `/auth/register` or `/auth/login` endpoints
3. Copy the JWT token from the response
4. Click "Authorize" button in Swagger
5. Enter: `Bearer your-jwt-token-here`
6. Test protected endpoints

### Using Postman/cURL

1. **Register/Login:**
```bash
curl -X POST "https://localhost:5001/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "password123"
  }'
```

2. **Access Protected Endpoint:**
```bash
curl -X GET "https://localhost:5001/api/user/profile" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN_HERE"
```

3. **Refresh Token:**
```bash
curl -X POST "https://localhost:5001/api/auth/refresh-token" \
  -H "Content-Type: application/json" \
  -d '{
    "refreshToken": "YOUR_REFRESH_TOKEN_HERE"
  }'
```

## 📁 Project Structure

```
JwtRefreshToken/
├── Controllers/
│   ├── AuthController.cs      # Authentication endpoints
│   └── UserController.cs      # Protected endpoints
├── Data/
│   └── AppDbContext.cs        # Entity Framework context
├── Models/
│   ├── User.cs                # User entity
│   ├── RefreshToken.cs        # Refresh token entity
│   └── DTOs/                  # Data transfer objects
├── Services/
│   ├── IJwtService.cs         # JWT service interface
│   ├── JwtService.cs          # JWT token operations
│   ├── IUserService.cs        # User service interface
│   └── UserService.cs         # User operations
├── Program.cs                 # Application startup
├── appsettings.json          # Configuration
└── README.md                 # This file
```

## ⚙️ Configuration

### JWT Settings (appsettings.json)
```json
{
  "JwtSettings": {
    "Secret": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "JwtRefreshTokenAPI",
    "Audience": "JwtRefreshTokenAPI",
    "AccessTokenExpirationMinutes": 15
  }
}
```

### Key Configuration Options
- **Secret**: Used to sign JWT tokens (keep this secure!)
- **Issuer**: Who issued the token
- **Audience**: Who the token is intended for
- **AccessTokenExpirationMinutes**: How long JWTs are valid

## 🔧 Customization

### Extending User Claims
Add more claims to the JWT in `JwtService.cs`:

```csharp
Subject = new ClaimsIdentity(new[]
{
    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
    new Claim(ClaimTypes.Name, user.Username),
    new Claim(ClaimTypes.Email, user.Email),
    new Claim(ClaimTypes.Role, user.Role), // Add role claim
    new Claim("custom_claim", "custom_value") // Add custom claims
})
```

### Adding Role-Based Authorization
1. Add role claims to JWT
2. Use `[Authorize(Roles = "Admin")]` on controllers/actions
3. See `UserController.GetAdminData()` for example

### Production Considerations
1. **Use HTTPS**: Set `RequireHttpsMetadata = true`
2. **Secure Cookies**: Set `Secure = true` in cookie options
3. **Environment Variables**: Store JWT secret in environment variables
4. **Database**: Replace in-memory database with SQL Server/PostgreSQL
5. **Logging**: Add proper logging for security events
6. **Rate Limiting**: Implement rate limiting for auth endpoints

## 📚 Learning Resources

### JWT Concepts
- [JWT.io](https://jwt.io/) - JWT debugger and introduction
- [RFC 7519](https://tools.ietf.org/html/rfc7519) - JWT specification

### Security Best Practices
- [OWASP JWT Security](https://cheatsheetseries.owasp.org/cheatsheets/JSON_Web_Token_for_Java_Cheat_Sheet.html)
- [Auth0 JWT Best Practices](https://auth0.com/blog/a-look-at-the-latest-draft-for-jwt-bcp/)

### .NET Authentication
- [Microsoft Docs - JWT](https://docs.microsoft.com/en-us/aspnet/core/security/authentication/jwt-authn)
- [Microsoft Docs - Authorization](https://docs.microsoft.com/en-us/aspnet/core/security/authorization/)

## 🤝 Contributing

This is an educational project. Feel free to:
- Add more examples
- Improve documentation
- Add unit tests
- Enhance security features

## 📝 Test Data

The application seeds with a test user:
- **Email**: `test@example.com`
- **Password**: `password123`

Use these credentials to test the login functionality.

## 🎓 Next Steps

After understanding this implementation, consider:
1. **OAuth 2.0**: Learn about OAuth 2.0 and OpenID Connect
2. **Identity Providers**: Integrate with external providers (Google, Microsoft)
3. **Microservices**: Implement JWT across multiple services
4. **Advanced Claims**: Role-based and policy-based authorization
5. **Token Introspection**: Advanced token validation scenarios

Happy learning! 🚀
