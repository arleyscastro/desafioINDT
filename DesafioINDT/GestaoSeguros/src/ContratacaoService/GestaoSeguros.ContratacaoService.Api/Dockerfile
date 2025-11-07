# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/ContratacaoService/GestaoSeguros.ContratacaoService.Api/GestaoSeguros.ContratacaoService.Api.csproj", "src/ContratacaoService/GestaoSeguros.ContratacaoService.Api/"]
COPY ["src/ContratacaoService/GestaoSeguros.ContratacaoService.Application/GestaoSeguros.ContratacaoService.Application.csproj", "src/ContratacaoService/GestaoSeguros.ContratacaoService.Application/"]
COPY ["src/ContratacaoService/GestaoSeguros.ContratacaoService.Domain/GestaoSeguros.ContratacaoService.Domain.csproj", "src/ContratacaoService/GestaoSeguros.ContratacaoService.Domain/"]
COPY ["src/ContratacaoService/GestaoSeguros.ContratacaoService.Infrastructure/GestaoSeguros.ContratacaoService.Infrastructure.csproj", "src/ContratacaoService/GestaoSeguros.ContratacaoService.Infrastructure/"]
RUN dotnet restore "./src/ContratacaoService/GestaoSeguros.ContratacaoService.Api/GestaoSeguros.ContratacaoService.Api.csproj"
COPY . .
WORKDIR "/src/src/ContratacaoService/GestaoSeguros.ContratacaoService.Api"
RUN dotnet build "./GestaoSeguros.ContratacaoService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./GestaoSeguros.ContratacaoService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "GestaoSeguros.ContratacaoService.Api.dll"]