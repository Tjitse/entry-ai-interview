# TodoApi - Technical Assessment

## Overview
This is a simple Todo API built with ASP.NET Core Minimal APIs. Your task is to identify and fix bugs, complete missing functionality, and ensure all tests pass.

## Project Structure
- **Program.cs**: Application setup and configuration
- **Models/TodoItem.cs**: Todo item data model
- **Services/**: Business logic layer
  - `ITodoService.cs`: Service interface
  - `InMemoryTodoService.cs`: In-memory implementation
- **Endpoints/TodoEndpoints.cs**: HTTP endpoint definitions
- **Tests/TodoApi.Tests/**: Unit tests

## Running the Application
```bash
dotnet run
```

The API will be available at `https://localhost:5001` (or the port shown in console).
Swagger UI: `https://localhost:5001/swagger`

## Running Tests
```bash
cd Tests/TodoApi.Tests
dotnet test
```

## Your Tasks

### 1. Fix Failing Tests
Currently, 2 tests are failing. Investigate and fix the bugs causing these failures.

### 2. Complete Missing Functionality
- Implement the DELETE endpoint in `TodoEndpoints.cs`
- Add proper validation for POST requests (e.g., Title should not be null or empty)

### 3. Code Review
Review the codebase and identify any other issues or improvements you would make.

## API Endpoints

- `GET /todos` - Get all todos
- `GET /todos/{id}` - Get a specific todo
- `POST /todos` - Create a new todo
- `PUT /todos/{id}` - Update an existing todo
- `DELETE /todos/{id}` - Delete a todo (TO BE IMPLEMENTED)

## Expected Deliverable
- All tests passing
- Complete implementation of missing features
- Brief explanation of the bugs you found and how you fixed them

Good luck!
