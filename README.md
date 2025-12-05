# API Consulta - Sistema de Consulta de Clientes

API REST desarrollada en .NET 8.0 para consulta y gestión de información de clientes.

## ✨ Características

- Consulta de clientes por número de documento
- Exportación de datos en formato CSV
- Generación de reportes de fidelización en Excel
- Base de datos SQLite con migraciones automáticas
- Documentación interactiva con Swagger
- Soporte para Docker

## 🛠 Tecnologías

- .NET 8.0
- Entity Framework Core
- SQLite
- Swagger
- Docker

## 🚀 Instalación

### Opción 1: Ejecución Local

```bash
# Restaurar dependencias
dotnet restore

# Ejecutar la aplicación
cd ConsultaAPI
dotnet run
```

### Opción 2: Ejecución con Docker

```bash
docker-compose up --build
```

La API estará disponible en `http://localhost`

## 📖 Uso

Accede a la documentación interactiva en:
- **Local**: `https://localhost:5292/swagger`
- **Docker**: `http://localhost/swagger`

## 🔌 Endpoints

### Consultar Cliente
```
GET /api/Clientes/{numeroDocumento}
```

### Exportar Cliente
```
GET /api/Clientes/Reporte/{numeroDocumento}?formato=csv
```

### Reporte de Fidelización
```
GET /api/Clientes/reporte-fidelizacion
```

### Obtener Tipos de Documentos
```
GET /api/Clientes/Documentos
```

## 🐳 Docker

```bash
# Construir y ejecutar
docker-compose up --build

# Ejecutar en segundo plano
docker-compose up -d

# Ver logs
docker-compose logs -f

# Detener
docker-compose down
```

## 🚀 Despliegue en Producción

1. Configurar variables de entorno en `docker-compose.yml`:
   ```yaml
   environment:
     ASPNETCORE_ENVIRONMENT: Production
   ```

2. Construir y ejecutar:
   ```bash
   docker-compose up -d --build
   ```

3. Configurar backups de la base de datos SQLite ubicada en `./data/`

## 📁 Estructura del Proyecto

```
API-Consulta/
├── ConsultaAPI/      # Capa de presentación
├── Application/      # Lógica de aplicación
├── Domain/          # Entidades del dominio
├── Infrastructure/  # Repositorios y servicios
├── dockerfile
└── docker-compose.yml
```

## 📝 Notas

- Las migraciones se aplican automáticamente al iniciar
- La base de datos se crea automáticamente si no existe
- CORS configurado para permitir cualquier origen (ajustar en producción)

---

**Última actualización**: Diciembre 2024
