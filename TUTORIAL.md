# Hands-On Tutorial: Building Your First .NET API in a Dev Container

## 🎯 Goal
Create a simple REST API for managing a todo list, demonstrating real-world dev container usage.

## Step-by-Step Guide

### 1. Create the API Project

```bash
# In your VS Code terminal (inside the container)
cd /workspaces/DevEnvironments/DotNetDev
dotnet new webapi -n TodoApi
cd TodoApi
```

### 2. Run the Default Project

```bash
dotnet run
```

You'll see output like:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

Open your browser to http://localhost:5000/swagger to see the API documentation.

Press `Ctrl+C` to stop the app.

### 3. Create a Todo Model

Create `Models/TodoItem.cs`:

```csharp
namespace TodoApi.Models;

public class TodoItem
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public bool IsComplete { get; set; }
}
```

### 4. Create an In-Memory Database Context

Create `Data/TodoContext.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using TodoApi.Models;

namespace TodoApi.Data;

public class TodoContext : DbContext
{
    public TodoContext(DbContextOptions<TodoContext> options)
        : base(options)
    {
    }

    public DbSet<TodoItem> TodoItems { get; set; } = null!;
}
```

### 5. Add Entity Framework Core

```bash
dotnet add package Microsoft.EntityFrameworkCore.InMemory
```

### 6. Register the Database Context

Edit `Program.cs` and add after `var builder = WebApplication.CreateBuilder(args);`:

```csharp
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext
builder.Services.AddDbContext<TodoContext>(opt =>
    opt.UseInMemoryDatabase("TodoList"));

// ... rest of the file
```

### 7. Create the Todo Controller

Create `Controllers/TodoItemsController.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoItemsController : ControllerBase
{
    private readonly TodoContext _context;

    public TodoItemsController(TodoContext context)
    {
        _context = context;
    }

    // GET: api/TodoItems
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoItem>>> GetTodoItems()
    {
        return await _context.TodoItems.ToListAsync();
    }

    // GET: api/TodoItems/5
    [HttpGet("{id}")]
    public async Task<ActionResult<TodoItem>> GetTodoItem(int id)
    {
        var todoItem = await _context.TodoItems.FindAsync(id);

        if (todoItem == null)
        {
            return NotFound();
        }

        return todoItem;
    }

    // POST: api/TodoItems
    [HttpPost]
    public async Task<ActionResult<TodoItem>> PostTodoItem(TodoItem todoItem)
    {
        _context.TodoItems.Add(todoItem);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTodoItem), new { id = todoItem.Id }, todoItem);
    }

    // PUT: api/TodoItems/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTodoItem(int id, TodoItem todoItem)
    {
        if (id != todoItem.Id)
        {
            return BadRequest();
        }

        _context.Entry(todoItem).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!TodoItemExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // DELETE: api/TodoItems/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTodoItem(int id)
    {
        var todoItem = await _context.TodoItems.FindAsync(id);
        if (todoItem == null)
        {
            return NotFound();
        }

        _context.TodoItems.Remove(todoItem);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool TodoItemExists(int id)
    {
        return _context.TodoItems.Any(e => e.Id == id);
    }
}
```

### 8. Enable CORS (Optional but Recommended)

In `Program.cs`, add before `var app = builder.Build();`:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder.AllowAnyOrigin()
                         .AllowAnyMethod()
                         .AllowAnyHeader());
});
```

And after `var app = builder.Build();`:

```csharp
app.UseCors("AllowAll");
```

### 9. Run Your API

```bash
dotnet run
```

### 10. Test Your API

Open http://localhost:5000/swagger in your browser, or use curl:

```bash
# Get all todos (empty initially)
curl http://localhost:5000/api/todoitems

# Create a todo
curl -X POST http://localhost:5000/api/todoitems \
  -H "Content-Type: application/json" \
  -d '{"title":"Learn Dev Containers","isComplete":false}'

# Get all todos (should show your todo)
curl http://localhost:5000/api/todoitems

# Update a todo (marks as complete)
curl -X PUT http://localhost:5000/api/todoitems/1 \
  -H "Content-Type: application/json" \
  -d '{"id":1,"title":"Learn Dev Containers","isComplete":true}'

# Delete a todo
curl -X DELETE http://localhost:5000/api/todoitems/1
```

## 🎓 What You've Learned

1. ✅ Created a REST API inside a dev container
2. ✅ Used Entity Framework Core for data access
3. ✅ Implemented CRUD operations (Create, Read, Update, Delete)
4. ✅ Used Swagger for API documentation
5. ✅ Tested endpoints with curl or the browser
6. ✅ Port forwarding: accessed container app from host machine

## 🚀 Next Steps

### Deploy as a Docker Container

Create `Dockerfile` in the `TodoApi` folder:

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["TodoApi.csproj", "./"]
RUN dotnet restore "TodoApi.csproj"
COPY . .
RUN dotnet build "TodoApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TodoApi.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TodoApi.dll"]
```

Build and run as a container:

```bash
docker build -t todoapi:latest .
docker run -p 8080:80 todoapi:latest
```

Access at http://localhost:8080/swagger

### Add a Real Database

Replace in-memory database with PostgreSQL:

```bash
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
```

Update `Program.cs`:

```csharp
builder.Services.AddDbContext<TodoContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
```

Add to `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=todoapi;Username=postgres;Password=postgres"
  }
}
```

### Add Unit Tests

```bash
cd /workspaces/DevEnvironments/DotNetDev
dotnet new xunit -n TodoApi.Tests
cd TodoApi.Tests
dotnet add reference ../TodoApi/TodoApi.csproj
dotnet add package Microsoft.EntityFrameworkCore.InMemory
```

Create a test:

```csharp
using TodoApi.Controllers;
using TodoApi.Data;
using TodoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace TodoApi.Tests;

public class TodoItemsControllerTests
{
    [Fact]
    public async Task GetTodoItems_ReturnsEmptyList_WhenNoItems()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<TodoContext>()
            .UseInMemoryDatabase(databaseName: "TestDb")
            .Options;
        
        using var context = new TodoContext(options);
        var controller = new TodoItemsController(context);

        // Act
        var result = await controller.GetTodoItems();

        // Assert
        Assert.Empty(result.Value!);
    }
}
```

Run tests:

```bash
dotnet test
```

## 💾 Save to GitHub

```bash
# Navigate to TodoApi folder
cd /workspaces/DevEnvironments/DotNetDev

# Add all files
git add .

# Commit
git commit -m "Add TodoApi with dev container"

# Push to GitHub
git push origin main
```

## 🎉 Conclusion

You've now:
- Built a working REST API in a Linux container
- Used .NET 8.0, Entity Framework Core, and Swagger
- All while working in a reproducible dev container environment
- Can share this exact setup with your team via Git

Anyone can clone your repo, open in VS Code, click "Reopen in Container", and have the exact same development environment!

## 🔗 Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [Docker Documentation](https://docs.docker.com)
- [Dev Containers Specification](https://containers.dev)
