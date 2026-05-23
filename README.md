# MyFirstApi - Job Postings Backend

A Minimal API built with C# and .NET for managing job postings. This project utilizing **Data Transfer Objects (DTOs)** for secure data isolation, asynchronous database operations, and **Entity Framework Core** mapped to a **PostgreSQL** database.

## Features

*   **RESTful CRUD Architecture:** Complete handling of Job resources (`GET`, `POST`, `PUT`, `DELETE`).
*   **Data Security & Isolation:** Uses custom DTO mapping to prevent the client from manipulating primary key generation (`Id`).
*   **Pragmatic Partial Updates:** `PUT` implementation that performs safe partial updates—modifying only provided JSON values while leaving existing database records intact.
*   **Clean Code Standards:** Organized inside structural namespaces to eliminate code redundancy and maintain clean compilation.

---

## Tech Stack

*   **Backend:** .NET 10 / C# 
*   **ORM:** Entity Framework Core
*   **Database:** PostgreSQL (via `Npgsql.EntityFrameworkCore.PostgreSQL`)

---

## Prerequisites

Before running this application, make sure you have the following installed:

1.  [.NET 10 SDK](https://dotnet.microsoft.com/download)
2.  [PostgreSQL](https://www.postgresql.org/download/) (running locally)

---

## Getting Started

### 1. Clone and Configure
Clone the repository and navigate to the project root. Open `appsettings.json` and ensure your local PostgreSQL credentials match the connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=JobDb;Username=your_username;Password=your_password"
}
```

### 2. Apply Database Migrations
dotnet ef database update

Run the following command in your terminal to initialize the PostgreSQL database schema:

```bash
dotnet ef database update
```

### 3. Run the Application
dotnet run

Start the development server:

```bash
dotnet run
```

## API Endpoints
### 1. Get All Jobs
Method: GET

URL: /jobs

Response: 200 OK (Array of job objects)

### 2. Create a New Job
Method: POST

URL: /jobs


Payload (JSON):

```json
{
  "title": "QA Tester",
  "company": "Cloud 3",
  "salary": "$16,000"
}
```
Response: 201 Created

### 3. Update a Job (Full or Partial)
Method: PUT

URL: /jobs/{id}


Payload (JSON): Note: You can omit fields you do not want to change.

```json
{
  "salary": "$18,500"
}
```


### 4. Delete a Job
*   **Method:** `DELETE`
*   **URL:** `/jobs/{id}`
*   **Response:** `204 No Content`