# Dev Container Quick Reference

## Opening the Container

```bash
# Method 1: Command Palette
Ctrl+Shift+P → "Dev Containers: Reopen in Container"

# Method 2: Click notification when VS Code detects .devcontainer/
Click "Reopen in Container" in the popup
```

## Rebuilding After Config Changes

```bash
Ctrl+Shift+P → "Dev Containers: Rebuild Container"
```

## .NET CLI Cheat Sheet

### Project Creation
```bash
dotnet new console -n MyApp        # Console application
dotnet new webapi -n MyApi         # REST API
dotnet new mvc -n MyWeb            # MVC web app
dotnet new blazorserver -n MyUI    # Blazor server app
dotnet new classlib -n MyLib       # Class library
dotnet new xunit -n MyTests        # xUnit test project
dotnet new sln -n MySolution       # Solution file
```

### Building & Running
```bash
dotnet build                       # Compile project
dotnet run                         # Build and run
dotnet watch                       # Auto-rebuild on file changes
dotnet clean                       # Remove build outputs
```

### Package Management
```bash
dotnet add package PackageName     # Install NuGet package
dotnet remove package PackageName  # Uninstall package
dotnet restore                     # Restore all packages
dotnet list package                # Show installed packages
dotnet list package --outdated     # Show outdated packages
```

### Testing
```bash
dotnet test                        # Run all tests
dotnet test --logger "console"     # Verbose test output
dotnet test --filter TestCategory=Unit  # Run specific tests
```

### Publishing
```bash
dotnet publish -c Release          # Release build
dotnet publish -c Release -r linux-x64  # Linux-specific
dotnet publish -c Release --self-contained  # Include runtime
```

### Entity Framework Core
```bash
dotnet ef migrations add MyMigration    # Create migration
dotnet ef database update               # Apply migrations
dotnet ef database drop                 # Delete database
dotnet ef migrations remove             # Delete last migration
dotnet ef dbcontext scaffold            # Scaffold from existing DB
```

## Devcontainer.json Key Properties

```json
{
  "name": "Project name shown in VS Code",
  "image": "Docker image to use",
  "features": { /* Additional tools */ },
  "forwardPorts": [5000, 5001],        // Ports accessible on localhost
  "postCreateCommand": "dotnet restore", // Run after container created
  "remoteUser": "vscode",               // User inside container
  "customizations": {
    "vscode": {
      "extensions": ["ms-dotnettools.csharp"],  // Auto-install extensions
      "settings": { /* VS Code settings */ }
    }
  }
}
```

## Common Dev Container Commands

```bash
# In VS Code Command Palette (Ctrl+Shift+P):
Dev Containers: Reopen in Container
Dev Containers: Rebuild Container
Dev Containers: Open Folder in Container
Dev Containers: Attach to Running Container
Dev Containers: Show Container Log
```

## Git Workflow with Dev Containers

```bash
# Initialize (if new project)
git init
git add .
git commit -m "Initial commit with dev container"

# Create GitHub repo with GitHub CLI
gh auth login
gh repo create my-dotnet-project --public --source=. --push

# Or traditional method
git remote add origin https://github.com/user/repo.git
git push -u origin main
```

## Troubleshooting

| Issue | Solution |
|-------|----------|
| Container won't start | Check Docker is running: `docker ps` |
| Extensions not loading | Wait for installation, check Output → Dev Containers |
| Port already in use | Change port in `devcontainer.json` or stop conflicting app |
| Slow performance | Increase Docker Desktop memory in settings |
| Can't connect to internet | Check Docker network settings |
| Files not updating | Ensure `DOTNET_USE_POLLING_FILE_WATCHER=true` is set |

## Common .NET Project Templates

```bash
# View all templates
dotnet new --list

# Popular ones:
dotnet new console          # Hello World
dotnet new classlib         # Reusable library
dotnet new webapi           # REST API (minimal)
dotnet new mvc              # Full MVC web app
dotnet new razor            # Razor Pages
dotnet new blazorserver     # Blazor Server
dotnet new blazorwasm       # Blazor WebAssembly
dotnet new worker           # Background service
dotnet new grpc             # gRPC service
dotnet new xunit            # Unit tests (xUnit)
dotnet new nunit            # Unit tests (NUnit)
```

## File Structure Best Practices

```
YourProject/
├── .devcontainer/
│   ├── devcontainer.json
│   └── Dockerfile (optional)
├── src/
│   ├── YourApp/
│   │   ├── Program.cs
│   │   └── YourApp.csproj
│   └── YourApp.Tests/
├── .gitignore
├── README.md
└── YourSolution.sln
```

## Environment Variables

```json
// In devcontainer.json
"remoteEnv": {
  "ASPNETCORE_ENVIRONMENT": "Development",
  "DOTNET_USE_POLLING_FILE_WATCHER": "true",
  "ConnectionStrings__Default": "Server=db;Database=myapp"
}
```

## Installing Additional Tools

```bash
# During container creation (devcontainer.json):
"postCreateCommand": "dotnet tool install -g dotnet-ef && npm install -g @angular/cli"

# Or manually after container starts:
sudo apt-get update
sudo apt-get install -y postgresql-client redis-tools
```

## Docker-in-Docker (Building Containers)

Your dev container includes Docker-in-Docker support:

```bash
# Build a Dockerfile in your project
docker build -t myapp:latest .

# Run containers from within the dev container
docker run -p 8080:80 myapp:latest
```

## Useful VS Code Shortcuts

```
Ctrl+Shift+P        Command Palette
Ctrl+`              Toggle Terminal
Ctrl+B              Toggle Sidebar
Ctrl+Shift+E        Explorer
Ctrl+Shift+F        Search
Ctrl+Shift+D        Debug
F5                  Start Debugging
Shift+F5            Stop Debugging
```

## Port Forwarding

When you run an app on port 5000 in the container:
- Access it at **http://localhost:5000** from your host browser
- VS Code automatically forwards the port
- Check "PORTS" tab in VS Code to see all forwarded ports

## Next Steps

1. **Create your first project**: `dotnet new webapi -n MyFirstApi`
2. **Commit to Git**: `git add . && git commit -m "Add API project"`
3. **Push to GitHub**: `gh repo create --push`
4. **Clone elsewhere**: Anyone with Docker + VS Code can now use your setup!

---

**Pro Tip**: Keep this file open in a split editor while coding for quick reference! 📌
