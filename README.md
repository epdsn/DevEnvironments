# .NET Dev Container Project

This repository contains a complete .NET 8.0 development environment configured to run in a Linux container. You can clone this repo and start developing immediately without installing .NET on your machine!

## 🚀 Quick Start

1. **Prerequisites**:
   - Docker Desktop installed and running
   - VS Code with the "Dev Containers" extension

2. **Open the Project**:
   ```bash
   git clone <your-repo-url>
   cd DotNetDev
   code .
   ```

3. **Reopen in Container**:
   - VS Code will prompt: "Reopen in Container"
   - Or press `Ctrl+Shift+P` → "Dev Containers: Reopen in Container"

4. **Run the Sample App**:
   ```bash
   cd SampleApp
   dotnet run
   ```

## 📚 What's Included

- ✅ .NET 8.0 SDK running on Debian Linux
- ✅ Git & GitHub CLI pre-installed
- ✅ C# DevKit and language extensions
- ✅ Docker-in-Docker support (build containers from within your dev container)
- ✅ Port forwarding (5000, 5001, 8080, 3000)
- ✅ Entity Framework Core CLI tools
- ✅ Sample console application

## 📖 Learn More

Read [DEVCONTAINER_GUIDE.md](DEVCONTAINER_GUIDE.md) for:
- Comprehensive dev container explanation
- Workflow examples
- Best practices
- Troubleshooting tips
- Advanced configurations

## 🛠️ Common Commands

```bash
# Create new projects
dotnet new webapi -n MyApiProject      # ASP.NET Core Web API
dotnet new mvc -n MyWebApp             # MVC web application
dotnet new console -n MyConsoleApp     # Console app
dotnet new classlib -n MyLibrary       # Class library

# Build and run
dotnet build                           # Compile
dotnet run                             # Run the app
dotnet test                            # Run tests
dotnet publish -c Release              # Create production build

# Package management
dotnet add package Newtonsoft.Json     # Add NuGet package
dotnet restore                         # Restore dependencies
dotnet list package                    # List installed packages

# EF Core (database)
dotnet ef migrations add Initial       # Create migration
dotnet ef database update              # Apply migrations
```

## 🌐 Access Running Apps

When you run a web app on ports 5000/5001, access them at:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001

VS Code automatically forwards these ports from the container to your machine.

## 📦 Saving to GitHub

```bash
# Initialize Git (if needed)
git init
git add .
git commit -m "Initial dev container setup"

# Connect to GitHub
gh repo create your-dotnet-project --public --source=. --push

# Or with traditional Git
git remote add origin https://github.com/yourusername/your-project.git
git push -u origin main
```

## 🔄 Reusing This Setup

Once pushed to GitHub, anyone can:
1. Clone your repository
2. Open in VS Code
3. Click "Reopen in Container"
4. Start coding with the exact same environment!

## 📁 Project Structure

```
DotNetDev/
├── .devcontainer/
│   └── devcontainer.json       # Dev container configuration
├── SampleApp/
│   ├── Program.cs              # Sample code
│   └── SampleApp.csproj        # Project file
├── .gitignore                  # Git ignore rules
├── DEVCONTAINER_GUIDE.md       # Comprehensive guide
└── README.md                   # This file
```

## 💡 Tips

- **Terminal**: All terminals in VS Code automatically run inside the container
- **Extensions**: Installed automatically when container starts
- **Persistence**: Your code changes are preserved on your host machine
- **Rebuild**: If you change `devcontainer.json`, rebuild the container (Ctrl+Shift+P → "Rebuild Container")

## 🤔 Why Dev Containers?

| Traditional Setup | Dev Container |
|------------------|---------------|
| Install .NET on each machine | Just Docker + VS Code |
| Version conflicts | Isolated environment |
| "Works on my machine" | Works everywhere identically |
| Complex onboarding | One-click setup |
| Manual dependency management | Automated and versioned |

## 🆘 Need Help?

- Check [DEVCONTAINER_GUIDE.md](DEVCONTAINER_GUIDE.md) for detailed documentation
- Verify Docker is running: `docker ps`
- Rebuild container if issues persist: Ctrl+Shift+P → "Dev Containers: Rebuild Container"

---

**Happy Coding! 🎉**
