#!/bin/bash
# wait-for-sql.sh
# Script pour attendre que SQL Server soit prêt avant de lancer l'app

set -e

# Nom du serveur SQL et mot de passe
SQL_SERVER=${SQL_SERVER:-sqlserver}
SA_PASSWORD=${SA_PASSWORD:-"MyStrongP@ssw0rd123"}

echo "Waiting for SQL Server at $SQL_SERVER..."

# Boucle jusqu'à ce que sqlcmd réussisse
for i in {1..30}; do
    /opt/mssql-tools/bin/sqlcmd -S $SQL_SERVER -U sa -P "$SA_PASSWORD" -C -Q "SELECT 1" &> /dev/null
    if [ $? -eq 0 ]; then
        echo "SQL Server is ready!"
        break
    fi
    echo "SQL Server not ready yet... ($i/30)"
    sleep 5
done

# Si au bout de 30 essais, SQL Server n'est pas prêt
if [ $i -eq 30 ]; then
    echo "SQL Server did not become ready in time. Exiting."
    exit 1
fi

# Lancer l'application
exec dotnet EquityYouthApp.dll