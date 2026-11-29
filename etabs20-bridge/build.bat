@echo off
setlocal
where msbuild >nul 2>nul
if errorlevel 1 (
  echo MSBuild not found. Install Visual Studio Build Tools with .NET desktop build tools.
  exit /b 1
)
msbuild "%~dp0JavdanEtabs20Bridge.csproj" /m /p:Configuration=Release /p:Platform=AnyCPU
if errorlevel 1 exit /b %errorlevel%
echo.
echo Build completed. EXE: %~dp0bin\Release\JavdanEtabs20Bridge.exe
pause
