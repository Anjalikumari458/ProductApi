# ProductApi

RESTful web API built with ASP.NET Core controllers, with CRUD operations on products stored in an EF Core in-memory database.

## Run
```bash
dotnet restore
dotnet run
```
API runs at http://localhost:5000

## Endpoints
| Method | Route | Description |
|--------|-------|-------------|
| GET | /api/products | List all products |
| GET | /api/products/{id} | Get one product |
| POST | /api/products | Create a product |
| PUT | /api/products/{id} | Update a product |
| DELETE | /api/products/{id} | Delete a product |

## Test
Open `ProductApi.http` in VS Code (REST Client extension) and click **Send Request** above each request.

## Push to GitHub
```bash
git init
git add .
git commit -m "Initial commit: ASP.NET Core Web API with CRUD"
git branch -M main
git remote add origin https://github.com/<your-username>/ProductApi.git
git push -u origin main
```
