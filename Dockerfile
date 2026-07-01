# --- Etapa 1: build ---
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiamos solo el csproj primero para aprovechar la cache de Docker en el restore
COPY LaTiendaApi/LaTiendaApi.csproj LaTiendaApi/
RUN dotnet restore LaTiendaApi/LaTiendaApi.csproj

# Ahora copiamos el resto del código y publicamos
COPY LaTiendaApi/ LaTiendaApi/
WORKDIR /src/LaTiendaApi
RUN dotnet publish -c Release -o /app/publish --no-restore

# --- Etapa 2: runtime (imagen liviana, sin el SDK) ---
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Render inyecta la variable PORT en tiempo de ejecucion.
# Si no existe (ej. pruebas locales), usamos 10000 por defecto.
ENV PORT=10000
EXPOSE 10000

ENTRYPOINT ["sh", "-c", "dotnet LaTiendaApi.dll --urls http://0.0.0.0:${PORT}"]
