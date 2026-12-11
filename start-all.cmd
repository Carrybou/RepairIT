@echo off
rem Lance tous les projets RepairIT (une fenêtre par microservice) après avoir démarré PostgreSQL dans Docker.
cd /d "%~dp0"

echo Demarrage de PostgreSQL (Docker)...
docker compose up -d --wait postgres
if errorlevel 1 (
    echo.
    echo PostgreSQL n'a pas pu demarrer : verifiez que Docker Desktop est lance.
    exit /b 1
)

echo Compilation de la solution...
dotnet build RepairIT.sln || exit /b 1

for %%P in (CatalogService UserService CustomerService RepairService SalesService AuthentificationService Client) do (
    start "RepairIT.%%P" dotnet run --no-build --project src\RepairIT.%%P
)

echo.
echo  Front Blazor           : http://localhost:5000
echo  Catalogue (Swagger)    : http://localhost:5101/swagger
echo  Utilisateurs (Swagger) : http://localhost:5102/swagger
echo  Reparations (Swagger)  : http://localhost:5103/swagger
echo  Clients (Swagger)      : http://localhost:5106/swagger
echo  Ventes (Swagger)       : http://localhost:5104/swagger
echo  Authentification       : http://localhost:5105/health
echo.
echo Fermez les fenetres ouvertes pour arreter les services.
echo PostgreSQL continue de tourner : "docker compose down" pour l'arreter.
