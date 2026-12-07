# ---------- Stage 1: build with the .NET SDK ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY AppDevTest.Api.csproj ./
RUN dotnet restore

COPY . .
RUN dotnet publish -c Release -o /app --no-restore

# ---------- Stage 2: run with the small ASP.NET runtime (no SDK) ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .

# the API listens on port 8080 inside the container (default for .NET 8+ images)
EXPOSE 8080
# run as the built-in non-root user, safer than root
USER $APP_UID
ENTRYPOINT ["dotnet", "AppDevTest.Api.dll"]
