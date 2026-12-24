@echo off
setlocal
cd /d "%~dp0"

where dotnet >nul 2>&1
if errorlevel 1 (
    echo ERROR: .NET SDK 10 is required to build this mod.
    set "BUILD_EXIT_CODE=1"
    goto :finish
)

dotnet --list-sdks | findstr /R "^10\." >nul
if errorlevel 1 (
    echo ERROR: .NET SDK 10 was not found.
    set "BUILD_EXIT_CODE=1"
    goto :finish
)

rem Paths are relative to this Build.bat file.
set "GAME_ROOT=..\.."
set "HARMONY_PATH=%GAME_ROOT%\..\..\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll"

if not exist "%GAME_ROOT%\Assembly-CSharp.dll" (
    echo ERROR: Could not find "%GAME_ROOT%\Assembly-CSharp.dll".
    set "BUILD_EXIT_CODE=1"
    goto :finish
)

if not exist "%GAME_ROOT%\UnityStubs.dll" (
    echo ERROR: Could not find "%GAME_ROOT%\UnityStubs.dll".
    set "BUILD_EXIT_CODE=1"
    goto :finish
)

if not exist "%HARMONY_PATH%" (
    echo ERROR: Could not find "%HARMONY_PATH%".
    set "BUILD_EXIT_CODE=1"
    goto :finish
)

dotnet build "1.7\Source\Source.csproj" --configuration Release --nologo
set "BUILD_EXIT_CODE=%ERRORLEVEL%"

if "%BUILD_EXIT_CODE%"=="0" (
    if not exist "1.7\Assemblies\Defaults.dll" (
        echo ERROR: Build succeeded but 1.7\Assemblies\Defaults.dll was not created.
        set "BUILD_EXIT_CODE=1"
    ) else (
        echo.
        echo Build succeeded: "1.7\Assemblies\Defaults.dll"
    )
)

:finish
if not "%BUILD_EXIT_CODE%"=="0" echo Build failed with exit code %BUILD_EXIT_CODE%.
exit /b %BUILD_EXIT_CODE%
