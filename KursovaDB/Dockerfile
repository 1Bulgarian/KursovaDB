# Use the SDK image to build the application
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj file and restore dependencies
COPY ["KursovaDB.csproj", "./"]
RUN dotnet restore "KursovaDB.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src"
RUN dotnet build "KursovaDB.csproj" -c Release -o /app/build

# Publish the application
FROM build AS publish
RUN dotnet publish "KursovaDB.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080

# Copy published app
COPY --from=publish /app/publish .

# Set entrypoint
ENTRYPOINT ["dotnet", "KursovaDB.dll"]

