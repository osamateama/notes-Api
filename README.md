# Notes API (.NET 8)

A secure RESTful API for managing personal notes with JWT Authentication and Refresh Tokens.

## Features

- User Registration
- User Login
- JWT Authentication
- Refresh Token System
- Create Notes
- Update Notes
- Delete Notes
- Secure Endpoints
- Swagger Documentation

## Tech Stack

- ASP.NET Core 8
- Entity Framework Core
- SQL Server
- JWT Authentication
- Swagger / OpenAPI

## Project Structure

NotesApi
│
├── Controllers
├── Data
├── Models
├── Repositories
├── DTOs
└── Program.cs

## Authentication Flow

1. User registers
2. User logs in
3. Server returns:
    - JWT Token
    - Refresh Token
4. JWT used to access protected endpoints
5. Refresh token used to generate new JWT

## API Endpoints

### Register

POST /api/auth/register

```json
{
  "username": "Osama",
  "password": "Password123!"
}