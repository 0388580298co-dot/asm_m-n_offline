$ErrorActionPreference = "Stop"
$project = Join-Path $PSScriptRoot "..\src\AIStudyHub.Api\AIStudyHub.Api.csproj"
$project = [System.IO.Path]::GetFullPath($project)

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Host ".NET SDK chưa được cài hoặc chưa có trong PATH." -ForegroundColor Red
    Write-Host "Cài .NET 8 SDK: https://dotnet.microsoft.com/download/dotnet/8.0"
    exit 1
}

$secureKey = Read-Host "Dán Gemini API key (nội dung sẽ không hiển thị)" -AsSecureString
if ($secureKey.Length -eq 0) {
    Write-Host "Bạn chưa nhập API key. Dừng chạy." -ForegroundColor Yellow
    exit 1
}

$ptr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secureKey)
try {
    $env:Ai__ApiKey = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr)
    Write-Host "Đang khởi động AI Study Hub với Gemini..." -ForegroundColor Cyan
    dotnet run --project $project
}
finally {
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr)
    Remove-Item Env:Ai__ApiKey -ErrorAction SilentlyContinue
    $secureKey.Dispose()
}
