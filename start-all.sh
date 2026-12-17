#!/usr/bin/env bash
# Lance tous les projets RepairIT (macOS / Linux) après avoir démarré PostgreSQL dans Docker.
# Ctrl+C arrête l'ensemble des services .NET ; PostgreSQL continue de tourner (docker compose down pour l'arrêter).
set -euo pipefail
cd "$(dirname "$0")"

PROJETS=(CatalogService UserService CustomerService RepairService SalesService AuthentificationService Client)

echo "Démarrage de PostgreSQL (Docker)..."
if ! docker compose up -d --wait postgres; then
    echo "PostgreSQL n'a pas pu démarrer : vérifiez que Docker est lancé." >&2
    exit 1
fi

echo "Compilation de la solution..."
dotnet build RepairIT.sln

mkdir -p logs
pids=()
for projet in "${PROJETS[@]}"; do
    dotnet run --no-build --project "src/RepairIT.$projet" > "logs/$projet.log" 2>&1 &
    pids+=($!)
    echo "RepairIT.$projet démarré (journal : logs/$projet.log)"
done

trap 'echo; echo "Arrêt des services..."; kill "${pids[@]}" 2>/dev/null' INT TERM

cat <<INFO

  Front Blazor           : http://localhost:5000
  Catalogue (Swagger)    : http://localhost:5101/swagger
  Utilisateurs (Swagger) : http://localhost:5102/swagger
  Réparations (Swagger)  : http://localhost:5103/swagger
  Clients (Swagger)      : http://localhost:5106/swagger
  Ventes (Swagger)       : http://localhost:5104/swagger
  Authentification       : http://localhost:5105/health

Ctrl+C pour tout arrêter.
INFO

wait
