# =========================================================
# ETAPA 1: BUILD (Compilación)
# Utiliza la imagen del SDK para compilar la aplicación
# =========================================================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia el archivo de solución primero
COPY ["API-Consulta.sln", "./"]

# Copia los archivos de solución y proyecto para restaurar dependencias
# Copia archivos de la solución (csproj) para optimizar el cache de NuGet
# Orden: primero los proyectos base, luego los que dependen de ellos
COPY ["Domain/Domain.csproj", "Domain/"]
COPY ["Application/Application.csproj", "Application/"]
COPY ["Infrastructure/Infrastructure.csproj", "Infrastructure/"]
COPY ["ConsultaAPI/ConsultaAPI.csproj", "ConsultaAPI/"]

# Restaura los paquetes NuGet usando el archivo de solución
RUN dotnet restore "API-Consulta.sln"

# Copia el código fuente completo
COPY . .

# Publica la aplicación, la salida se coloca en /app/publish
RUN dotnet publish "ConsultaAPI/ConsultaAPI.csproj" -c Release -o /app/publish

# =========================================================
# ETAPA 2: FINAL (Ejecución)
# Utiliza la imagen de Runtime (más pequeña y segura)
# =========================================================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Copia los archivos publicados de la etapa de build
COPY --from=build /app/publish .

# Define el puerto que expone el contenedor
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Comando para iniciar la aplicación (Asegúrate de que el nombre del DLL sea correcto)
ENTRYPOINT ["dotnet", "ConsultaAPI.dll"]