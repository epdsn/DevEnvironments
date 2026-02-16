# Dev Container Guide for .NET Development

## What is a Dev Container?

A **dev container** is a Docker-based development environment defined in your repository. It ensures that:
- Your code always runs in a consistent Linux environment
- Team members have identical tooling and versions
- You can quickly switch between projects without reinstalling tools
- The setup is version-controlled and reproducible

## How It Works

```
Your Code (Git Repo)
       ↓
[.devcontainer/devcontainer.json] ← Configuration
[.devcontainer/Dockerfile] (optional) ← Machine setup
       ↓
VS Code Reads Config
       ↓
Docker Creates Linux Container with .NET 8.0 + Tools
       ↓
VS Code Connects to Container
       ↓
You code normally, all commands run in the container
```

## Using This Dev Container

### Initial Setup

1. **Clone the repository** (this already has the dev container configured)
2. **Open in VS Code**
3. **Reopen in Container**:
   - Press `Ctrl+Shift+P` (or `Cmd+Shift+P` on Mac)
   - Type "Dev Containers: Reopen in Container"
   - VS Code restarts inside the Docker container

### What Gets Installed Automatically

When you open the container, it runs the `postCreateCommand`:
```bash
dotnet --version                    # Verify .NET is installed
dotnet tool install -g dotnet-ef   # Entity Framework CLI
dotnet new --list                   # Show available project templates
```

### Port Forwarding

These ports are automatically forwarded from container to your machine:
- **5000**: HTTP (typical ASP.NET development port)
- **5001**: HTTPS 
- **8080**: Alternative web service port
- **3000**: For frontend frameworks like React/Angular

When you run your app inside the container on port 5000, you can access it at `localhost:5000` on your host machine.

### Available Extensions (Auto-installed)

- **C# DevKit**: Core .NET development (IntelliSense, debugging)
- **.NET Runtime**: Execution environment
- **SQL Server**: Database client
- **GitHub Copilot**: AI code assistance (requires GitHub account)
- **Docker**: Docker management

## Workflow Examples

### 1. Create a New ASP.NET Core API

```bash
# Inside the container terminal (automatic when you open files)
dotnet new webapi -n MyApiProject
cd MyApiProject
dotnet run
```
Your API is now accessible at `https://localhost:5001`

### 2. Create a Console App

```bash
dotnet new console -n MyConsoleApp
cd MyConsoleApp
dotnet run
```

### 3. Work with Databases

```bash
# Install Entity Framework CLI (already done in postCreateCommand)
dotnet tool install -g dotnet-ef

# In your project directory
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4. Build and Publish

```bash
dotnet build               # Compile your project
dotnet test                # Run unit tests
dotnet publish -c Release  # Create production build
```

## File Structure

```
.
├── .devcontainer/
│   └── devcontainer.json          ← Dev container configuration
├── DEVCONTAINER_GUIDE.md          ← This file
├── .gitignore                     ← Ignore node_modules, bin/, obj/, etc.
└── YourAppFolder/
    ├── Program.cs
    ├── *.csproj
    └── ...
```

## Key Configuration Details

### Remote Environment Variables
```json
"remoteEnv": {
    "DOTNET_USE_POLLING_FILE_WATCHER": "true"
}
```
This ensures file change detection works properly in Linux containers.

### Extensions
VS Code extensions are automatically installed in the container thanks to:
```json
"customizations": {
    "vscode": {
        "extensions": [...]
    }
}
```

### Port Forwarding
```json
"forwardPorts": [5000, 5001, 8080, 3000],
"portsAttributes": {
    "5000": {
        "label": "HTTP",
        "onAutoForward": "notify"
    }
}
```

## Saving to GitHub

This dev container configuration is **already ready to push to GitHub**:

```bash
# Inside or outside the container
git add .devcontainer/
git commit -m "Add dev container configuration"
git push origin main
```

## Using the Same Setup on Another Machine

1. **Clone your repo**:
   ```bash
   git clone https://github.com/yourusername/your-dotnet-project.git
   cd your-dotnet-project
   ```

2. **Open in VS Code** → Reopen in Container → Done!

VS Code automatically detects `.devcontainer/devcontainer.json` and rebuilds the identical environment.

## Troubleshooting

### "Container failed to start"
- Ensure Docker is running on your machine
- Run `docker ps` to verify

### "Extensions not installing"
- Extensions install in the background
- Check the VS Code output: `Dev Containers` tab
- Wait a few moments and reload the window

### "Port already in use"
- Change the port in your app or `.devcontainer/devcontainer.json`
- Example: forward port 5002 instead of 5000

### "File watcher not working"
- The `DOTNET_USE_POLLING_FILE_WATCHER` environment variable is already set
- On Windows, restart the container if issues persist

## Advanced Configuration

### Custom Dockerfile

For more control, create `.devcontainer/Dockerfile`:

```dockerfile
FROM mcr.microsoft.com/devcontainers/dotnet:8.0-bookworm

# Install additional tools
RUN apt-get update && apt-get install -y \
    postgresql-client \
    redis-tools \
    && rm -rf /var/lib/apt/lists/*
```

Then in `devcontainer.json`, use:
```json
"build": {
    "dockerfile": "Dockerfile"
}
```

### Mount Local Files

To access files on your host machine from the container:
```json
"mounts": [
    "source=${localEnv:HOME}/.ssh,target=/root/.ssh,readonly",
    "source=/var/run/docker.sock,target=/var/run/docker.sock"
]
```

## Best Practices

✅ **Do:**
- Commit `.devcontainer/` to your repository
- Update the container when adding new tools to the team
- Use environment variables for secrets (never commit them)
- Document any manual setup steps in this guide

❌ **Don't:**
- Install global tools only on your local machine
- Rely on unpredictable host system state
- Commit sensitive credentials or `.env` files
- Skip rebuilding the container when dependencies change

## Why Use Dev Containers?

| Scenario | Without Dev Container | With Dev Container |
|----------|----------------------|-------------------|
| New team member | "Follow this 5-page setup guide" | "Click Reopen in Container" |
| Switch projects | Uninstall/reinstall tools | Just switch folders |
| Use old project | Breaks with new .NET version | Works with exact version saved |
| Share code | "Works on my machine 🤷" | Guaranteed to work for everyone |
| CI/CD Pipeline | Copy-paste setup commands | Use same `devcontainer.json` |

## References

- [Visual Studio Code Dev Containers](https://code.visualstudio.com/docs/devcontainers/containers)
- [Dev Containers Specification](https://containers.dev/)
- [.NET Documentation](https://docs.microsoft.com/dotnet/)
- [Docker Documentation](https://docs.docker.com/)
