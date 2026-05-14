# Étape 1 : build
FROM mcr.microsoft.com/dotnet/sdk:9.0.311 AS build
WORKDIR /src

# Copier les fichiers de projet et restaurer les dépendances
COPY *.csproj ./
RUN dotnet restore

# Copier le reste du code et publier l'application
COPY . ./
RUN dotnet publish -c Release -o /app/publish

# Étape 2 : runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0.13
WORKDIR /app

# Installer sqlcmd pour le wait-for-sql.sh
RUN apt-get update && \
    apt-get install -y curl apt-transport-https gnupg2 && \
    curl https://packages.microsoft.com/keys/microsoft.asc | apt-key add - && \
    curl https://packages.microsoft.com/config/ubuntu/22.04/prod.list > /etc/apt/sources.list.d/mssql-release.list && \
    apt-get update && \
    ACCEPT_EULA=Y apt-get install -y msodbcsql18 mssql-tools && \
    ln -s /opt/mssql-tools/bin/sqlcmd /usr/bin/sqlcmd && \
    apt-get clean && rm -rf /var/lib/apt/lists/*

# Copier l'application publiée
COPY --from=build /app/publish .

# Copier le script wait-for-sql.sh
COPY wait-for-sql.sh .

# Exposer le port de l'application
EXPOSE 80

# Lancer l'application via wait-for-sql.sh
ENTRYPOINT ["./wait-for-sql.sh"]