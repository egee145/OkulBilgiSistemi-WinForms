@echo off
setlocal
cd /d "%~dp0"
set "MSBUILD="
if exist "%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe" for /f "usebackq tokens=*" %%i in (`"%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe" -latest -requires Microsoft.Component.MSBuild -find MSBuild\Current\Bin\MSBuild.exe`) do set "MSBUILD=%%i"
if "%MSBUILD%"=="" if exist "%ProgramFiles%\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" set "MSBUILD=%ProgramFiles%\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"
if "%MSBUILD%"=="" if exist "%ProgramFiles%\Microsoft Visual Studio\2022\Preview\MSBuild\Current\Bin\MSBuild.exe" set "MSBUILD=%ProgramFiles%\Microsoft Visual Studio\2022\Preview\MSBuild\Current\Bin\MSBuild.exe"
if "%MSBUILD%"=="" (
    echo MSBuild bulunamadi. Visual Studio ve .NET Framework gelistirme araclarini yukleyin.
    pause
    exit /b 1
)
"%MSBUILD%" "OkulBilgiSistemi.Console.sln" /t:Restore,Build /p:Configuration=Release
if errorlevel 1 goto fail
"%MSBUILD%" "OkulBilgiSistemi.Form.sln" /t:Restore,Build /p:Configuration=Release
if errorlevel 1 goto fail
"%MSBUILD%" "src\OkulBilgiSistemi.ConsoleApp\OkulBilgiSistemi.ConsoleApp.csproj" /t:Publish /p:Configuration=Release /p:PublishDir="%CD%\publish\Console"
if errorlevel 1 goto fail
"%MSBUILD%" "src\OkulBilgiSistemi.WinForms\OkulBilgiSistemi.WinForms.csproj" /t:Publish /p:Configuration=Release /p:PublishDir="%CD%\publish\WindowsForms"
if errorlevel 1 goto fail
echo Publish tamamlandi.
pause
exit /b 0
:fail
echo Islem basarisiz oldu.
pause
exit /b 1
