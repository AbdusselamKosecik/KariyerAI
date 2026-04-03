FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY KariyerAI.Domain/KariyerAI.Domain.csproj KariyerAI.Domain/
COPY KariyerAI.Application/KariyerAI.Application.csproj KariyerAI.Application/
COPY KariyerAI.Infrastructure/KariyerAI.Infrastructure.csproj KariyerAI.Infrastructure/
COPY KariyerAI.API/KariyerAI.API.csproj KariyerAI.API/
RUN dotnet restore KariyerAI.API/KariyerAI.API.csproj
COPY . .
RUN dotnet publish KariyerAI.API/KariyerAI.API.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "KariyerAI.API.dll"]
