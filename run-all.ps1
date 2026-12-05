# Starts all four projects, each in its own PowerShell window.
$root = $PSScriptRoot

$projects = @(
    @{ Name = "CustomerService"; Path = "src\CustomerService" },
    @{ Name = "ProductService";  Path = "src\ProductService"  },
    @{ Name = "ApiGateway";      Path = "src\ApiGateway"      },
    @{ Name = "BlazorUI";        Path = "src\BlazorUI"        }
)

foreach ($p in $projects) {
    Write-Host "Starting $($p.Name)..."
    Start-Process powershell -ArgumentList @(
        "-NoExit", "-Command",
        "Set-Location '$root\$($p.Path)'; $host.UI.RawUI.WindowTitle='$($p.Name)'; dotnet run"
    )
    Start-Sleep -Milliseconds 800
}

Write-Host ""
Write-Host "UI      -> http://localhost:5200"
Write-Host "Gateway -> http://localhost:5000"
Write-Host ""
Write-Host "Give it ~10 seconds, then open http://localhost:5200"
