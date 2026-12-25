@echo off
if not exist "%DOTNET_ROOT%\dotnet.exe" (
    if exist "%LOCALAPPDATA%\Microsoft\dotnet\dotnet.exe" (
        set "DOTNET_ROOT=%LOCALAPPDATA%\Microsoft\dotnet"
        set "PATH=%LOCALAPPDATA%\Microsoft\dotnet;%PATH%"
    )
)
cd /d "%~dp0"
dotnet run
if errorlevel 1 pause
