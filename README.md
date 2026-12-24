# Freelancer Management System

> **Note:** This is a personal project. It is not affiliated with any company or client.

A full-stack web application for managing freelancer profiles. The backend is built with ASP.NET Core and the frontend with Next.js and Tailwind CSS. You can create, edit, archive, unarchive, search, and delete freelancers, including their skillsets and hobbies.

## Features

- Full CRUD for freelancer profiles
- Archive and unarchive freelancers via PATCH
- Edit freelancers via PUT, with skillsets and hobbies synced correctly
- Paginated, searchable list view
- Responsive UI built with Tailwind CSS
- Environment-based API configuration

## Tech Stack

- **Backend:** ASP.NET Core
- **Frontend:** Next.js, Tailwind CSS
- **Database:** PostgreSQL

## Project Structure

```
Freelancer-Management/
├── .vscode/                 # Dev environment settings
├── BE/                      # ASP.NET Core backend
├── fe/                      # Next.js frontend
├── FreelancerApi.Tests/     # Backend unit tests
└── Freelancer-Management.sln
```

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) and npm
- PostgreSQL (via [DBngin](https://dbngin.com/) or any local PostgreSQL install)

## Getting Started

### 1. Set Up the Database

Create a PostgreSQL instance with the following settings:

| Setting       | Value           |
|---------------|-----------------|
| Port          | `5432`          |
| Database name | `freelancer_db` |
| Username      | `postgres`      |
| Password      | `yourpassword`  |

Then update the connection string in `BE/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=freelancer_db;Username=postgres;Password=yourpassword"
}
```

Make sure the database instance is running before you start the backend.

### 2. Apply Migrations

From the repository root:

```bash
dotnet ef database update --project BE/Infrastructure --startup-project BE/API
```

If `dotnet ef` is not installed, add it first:

```bash
dotnet tool install --global dotnet-ef
```

### 3. Run the Backend

```bash
dotnet run --project BE/API
```

The API runs at `http://localhost:5228`.

### 4. Run the Frontend

```bash
cd fe
npm install
npm run dev
```

Create a `.env.local` file in `fe/` with the backend URL:

```env
NEXT_PUBLIC_API_URL=http://localhost:5228
```

## Running Tests

```bash
cd FreelancerApi.Tests
dotnet test
```

## API Documentation

With the backend running, Swagger UI is available at:

http://localhost:5228/swagger

## Notes

- Skillsets and hobbies are synced manually in the backend so they match the exact frontend edits.
- Archive status is preserved during updates.
- The project is designed for clarity, maintainability, and real-world modeling.
