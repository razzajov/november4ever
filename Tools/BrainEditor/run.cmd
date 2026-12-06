@echo off
rem Starts the Brain Editor and opens it in the browser. Close this window to stop it.
dotnet run --project "%~dp0BrainEditor.csproj" -c Release -- %*
