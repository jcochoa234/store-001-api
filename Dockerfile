# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Store001Api.Api/Store001Api.Api.csproj", "Store001Api.Api/"]
COPY ["Store001Api.Application/Store001Api.Application.csproj", "Store001Api.Application/"]
COPY ["Store001Api.Domain/Store001Api.Domain.csproj", "Store001Api.Domain/"]
COPY ["Store001Api.Infrastructure/Store001Api.Infrastructure.csproj", "Store001Api.Infrastructure/"]
RUN dotnet restore "Store001Api.Api/Store001Api.Api.csproj"

COPY . .
WORKDIR "/src/Store001Api.Api"
RUN dotnet build "Store001Api.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Store001Api.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Store001Api.Api.dll"]
