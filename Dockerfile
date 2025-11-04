# Etapa 1: Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar archivos del proyecto
COPY ProductCatalogAPI/ProductCatalogAPI.csproj ProductCatalogAPI/
RUN dotnet restore ProductCatalogAPI/ProductCatalogAPI.csproj

# Copiar el resto del código fuente
COPY ProductCatalogAPI/ ProductCatalogAPI/

# Build de la aplicación
WORKDIR /src/ProductCatalogAPI
RUN dotnet build ProductCatalogAPI.csproj -c Release -o /app/build

# Etapa 2: Publish
FROM build AS publish
RUN dotnet publish ProductCatalogAPI.csproj -c Release -o /app/publish /p:UseAppHost=false

# Etapa 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 5000
EXPOSE 5001

# Copiar los archivos publicados
COPY --from=publish /app/publish .

# Configurar variables de entorno
ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Development

# Ejecutar la aplicación
ENTRYPOINT ["dotnet", "ProductCatalogAPI.dll"]
