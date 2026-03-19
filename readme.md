# Book Collection Manager API (.NET + MongoDB)

## Overview

This is a simple **ASP.NET Core Web API** that manages a collection of books.

The application allows users to perform **CRUD operations** (Create, Read, Update, Delete) on books and stores the data in **MongoDB**.

---

## Technologies Used

* ASP.NET Core Web API
* C#
* MongoDB
* Swagger (API Testing)

---

## Project Structure

```
BookCollectionManagerApi
│
├── Controllers
│   └── BookController.cs
│
├── Models
│   └── Book.cs
│
├── Services
│   ├── IBookService.cs
│   └── BookService.cs
│
├── Data
│   └── MongoDbContext.cs
│
├── appsettings.json
├── Program.cs
└── BookCollectionManagerApi.csproj
```

---

## How It Works

### Add Book (POST)

1. User sends book details (Title, Author, Year).
2. The controller receives the request.
3. Service layer processes and saves data.
4. MongoDB stores the book with an auto-generated ID.

---

### Get All Books (GET)

1. Controller requests all books.
2. Service fetches data from MongoDB.
3. Returns list of books.

---

### Get Book by ID (GET)

1. User provides book ID.
2. System fetches specific book.
3. Returns book details.

---

### Update Book (PUT)

1. User sends updated book data with ID.
2. Existing record is replaced.
3. Updated data stored in MongoDB.

---

### Delete Book (DELETE)

1. User provides book ID.
2. System deletes the record from MongoDB.

---

## API Endpoints

| Method | Endpoint | Description |
|--------|--------|-------------|
| GET | /api/book | Get all books |
| GET | /api/book/{id} | Get book by ID |
| POST | /api/book | Add new book |
| PUT | /api/book/{id} | Update book |
| DELETE | /api/book/{id} | Delete book |

---

## Requirements

Install the following before running the project:

* .NET SDK
* MongoDB Community Server

Check installation:

```
dotnet --version
```

---

## How to Run the Project

### Step 1 — Run the application

```
dotnet run
```

---

### Step 2 — Open Swagger

```
https://localhost:xxxx/swagger
```

---

## Notes

* Do not include `id` while creating a book (POST).
* MongoDB automatically generates a unique ObjectId.
* All database operations are handled through the service layer.

---

## Summary

This project demonstrates:

* RESTful API design
* Integration of ASP.NET Core with MongoDB
* Clean architecture using Controller → Service → Data layers