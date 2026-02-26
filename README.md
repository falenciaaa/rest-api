# RestApi

A simple REST API built with ASP.NET Core 8 running on Linux.

## Requirements

- .NET 8 SDK

## Run

```bash
dotnet run
```

Server runs on `http://localhost:5080`

## Endpoints

| Method | URL | Description |
|--------|-----|-------------|
| GET | /api/todo | Get all todos |
| GET | /api/todo/{id} | Get todo by ID |
| POST | /api/todo | Create a todo |
| PUT | /api/todo/{id} | Update a todo |
| DELETE | /api/todo/{id} | Delete a todo |

## Example

```bash
# Create
curl -X POST http://localhost:5080/api/todo \
  -H "Content-Type: application/json" \
  -d '{"title":"Buy milk","isCompleted":false}'

# Get all
curl http://localhost:5080/api/todo

# Update
curl -X PUT http://localhost:5080/api/todo/1 \
  -H "Content-Type: application/json" \
  -d '{"title":"Buy milk","isCompleted":true}'

# Delete
curl -X DELETE http://localhost:5080/api/todo/1
```
