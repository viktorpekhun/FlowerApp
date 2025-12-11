# Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

COPY ["FlowerGateway.API.csproj", "./"]

RUN dotnet restore "FlowerGateway.API.csproj"

COPY . .

RUN dotnet publish "FlowerGateway.API.csproj" -c Release -o /app/publish

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENV ASPNETCORE_HTTP_PORTS=8080

ENTRYPOINT [ "dotnet", "FlowerGateway.API.dll" ]