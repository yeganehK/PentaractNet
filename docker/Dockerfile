# Stage 1: Build .NET backend
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS backend-build
WORKDIR /src
COPY Pentaract.sln .
COPY src/Pentaract.Domain/Pentaract.Domain.csproj src/Pentaract.Domain/
COPY src/Pentaract.Application/Pentaract.Application.csproj src/Pentaract.Application/
COPY src/Pentaract.Infrastructure/Pentaract.Infrastructure.csproj src/Pentaract.Infrastructure/
COPY src/Pentaract.Api/Pentaract.Api.csproj src/Pentaract.Api/
RUN dotnet restore
COPY src/ src/
RUN dotnet publish src/Pentaract.Api/Pentaract.Api.csproj -c Release -o /app/publish --no-restore

# Stage 2: Build React frontend
FROM node:22-alpine AS frontend-build
WORKDIR /client
RUN corepack enable && corepack prepare pnpm@9 --activate
COPY client/package.json client/pnpm-lock.yaml ./
RUN pnpm install --frozen-lockfile
COPY client/ ./
RUN pnpm run build

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine AS runtime
WORKDIR /app

COPY --from=backend-build /app/publish .
COPY --from=frontend-build /client/dist wwwroot/

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=3s --start-period=10s \
  CMD wget --no-verbose --tries=1 --spider http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "Pentaract.Api.dll"]
