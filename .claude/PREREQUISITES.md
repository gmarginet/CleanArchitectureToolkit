# Prerequisites for working on the toolkit with Claude Code

Install these on your machine after you clone the repository. The skills and MCP settings assume Windows.

| Tool | Needed for | How to get it |
|---|---|---|
| .NET 11 SDK | Build and test | Download it from the .NET site. |
| Local .NET tools | Cake, NSwag and MinVer | `dotnet tool restore` in the root of the repository |
| Node.js 24 or newer | The demo, its tests and the Playwright MCP server | Download it from the Node.js site. |
| Docker Desktop | The demo and the integration tests | Download it from the Docker site. |
| Aspire CLI | Running the demo from Claude | `dotnet tool install --global Aspire.Cli` |
| dotnet-ef | Migrations of the demo | `dotnet tool install --global dotnet-ef` |
| PowerShell 7 | The PowerShell tool of Claude | Install `pwsh`. Some skill scripts also use Windows PowerShell 5.1, which Windows ships. |
| Python 3 | The hooks in `.claude/hooks/` | Install it and put `python` on the path. |
| GitHub CLI | Reading issues in a module review | Install `gh` and sign in. |
| Roslyn Navigator | The MCP server for code search | `dotnet tool install --global CWM.RoslynNavigator` |

Restart your terminal or editor after an install, so Claude Code sees the new path.

## MCP servers
`.mcp.json` in the root lists the servers of the repository. Claude Code asks you to approve them the first time.

## Plugin
`.claude/settings.json` turns on the plugin `cat` with the skills for developers. See [claudeskills/README.md](../claudeskills/README.md).
