@echo off
REM Quick Start Script for EProducts Application
REM This script starts both API and Web projects with correct profiles

echo ========================================
echo   EProducts Application Quick Start
echo ========================================
echo.

REM Check if we're in the right directory
if not exist "EProducts.Api" (
    echo ERROR: Please run this script from the solution root directory
    echo Current directory: %CD%
    pause
    exit /b 1
)

echo [1/4] Creating image upload directory...
if not exist "EProducts.Web\wwwroot\images\products" (
    mkdir "EProducts.Web\wwwroot\images\products"
    echo       Created: EProducts.Web\wwwroot\images\products
) else (
    echo       Already exists: EProducts.Web\wwwroot\images\products
)
echo.

echo [2/4] Starting EProducts.Api on https://localhost:7152...
echo       Opening new terminal window for API...
start "EProducts.Api" cmd /k "cd EProducts.Api && dotnet run --launch-profile https"
timeout /t 3 /nobreak >nul
echo       API starting... (allow 10-15 seconds for startup)
echo.

echo [3/4] Waiting for API to initialize...
timeout /t 8 /nobreak >nul
echo       API should be ready now
echo.

echo [4/4] Starting EProducts.Web on https://localhost:7127...
echo       Opening new terminal window for Web...
start "EProducts.Web" cmd /k "cd EProducts.Web && dotnet run"
timeout /t 3 /nobreak >nul
echo       Web starting... (allow 5-10 seconds for startup)
echo.

echo ========================================
echo   Application Started Successfully!
echo ========================================
echo.
echo   API:  https://localhost:7152
echo   Web:  https://localhost:7127
echo.
echo   Wait for both terminals to show "Application started"
echo   Then open your browser to: https://localhost:7127
echo.
echo   To stop: Close both terminal windows or press Ctrl+C in each
echo ========================================
echo.
pause
