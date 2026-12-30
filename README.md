# TruckTrack – Authentication System

## Project Overview

TruckTrack is a fleet management platform designed to manage
drivers, trucks, trips, and delivery operations.

This version implements the authentication assignment, including
user registration, login, password recovery, and protected pages.

## Technologies Used

### Frontend
- Angular 22
- TypeScript
- HTML5
- SCSS
- Reactive Forms
- RxJS

### Backend
- ASP.NET Core Web API (.NET 10)
- C#
- Entity Framework Core
- FluentValidation
- JWT Authentication
- BCrypt.Net
- MailKit

### Database
- PostgreSQL

### Email Testing
- Mailtrap Email Sandbox

## Features

### Registration
- Full name, email, phone number, and password.
- Driver and Dispatcher role selection.
- Frontend and backend validation.
- Duplicate email prevention.
- Password confirmation.
- Secure password hashing using BCrypt.
- Dispatcher accounts require administrator approval.

### Login
- Database-based authentication.
- JWT access tokens.
- Authentication persistence after page refresh.
- Invalid credentials error handling.

### Forgot and Reset Password
- Password recovery through email.
- Secure, randomly generated reset tokens.
- Hashed reset tokens stored in the database.
- Reset links expire after 15 minutes.
- Single-use reset links.
- Password confirmation and validation.

### Protected Pages
- Role-based access control.
- Angular route guards.
- Protected backend endpoints.
- Authenticated user information.
- Logout functionality.

### Responsive Design
- Desktop layout (1440px).
- Mobile layout (375px).

## Prerequisites

- .NET 10 SDK
- Node.js 24.15.0 or a compatible version
- npm
- PostgreSQL
- Mailtrap Sandbox account
- Git

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/Shaimaadag/TruckTrack-Auth.git
cd TruckTrack-Auth
```

### 2. Configure the database and application secrets

Create a PostgreSQL database and configure the following
settings using .NET User Secrets or environment variables.

| User Secrets Key | Environment Variable | Description |
|---|---|---|
| ConnectionStrings:DefaultConnection | ConnectionStrings__DefaultConnection | PostgreSQL connection string |
| Jwt:Key | Jwt__Key | JWT signing key |
| EmailSettings:Username | EmailSettings__Username | Mailtrap SMTP username |
| EmailSettings:Password | EmailSettings__Password | Mailtrap SMTP password |

Use the following command format to configure each secret locally:

```bash
dotnet user-secrets set "KEY_NAME" "LOCAL_VALUE" --project TruckTrack.Api
```

Replace the placeholders with the appropriate configuration
key and its local value.

Never commit real credentials or secret values to GitHub.

### 3. Run the backend

```bash
dotnet restore TruckTrack.Api
dotnet dev-certs https --trust
dotnet run --project TruckTrack.Api --launch-profile https
```

Database migrations are applied automatically on startup.

Swagger documentation:

https://localhost:7118/swagger/index.html

### 4. Run the frontend

Open a second terminal from the repository root.

```bash
cd trucktrack-frontend
npm ci
npm start
```

Open the application:

http://localhost:4200

## Testing Authentication

1. Register a new Driver account.
2. Log in using the registered credentials.
3. Refresh the protected dashboard.
4. Log out.
5. Request a password reset.
6. Open the reset email in Mailtrap Sandbox.
7. Set a new password.
8. Log in using the new password.
9. Verify that the reset link cannot be reused.
10. Verify that protected endpoints return HTTP 401
    when accessed without authentication.

## Project Structure

- TruckTrack.Api — API controllers, middleware and background workers.
- TruckTrack.Core — Entities, DTOs, interfaces and validators.
- TruckTrack.Infra — Database, repositories and service implementations.
- trucktrack-frontend — Angular frontend application.

## Author

Shaimaa

Authentication assignment based on the TruckTrack team project.
| Optional demo data | TRUCKTRACK_DEMO_ADMIN_PASSWORD | Optional administrator password for initial demo data seeding |