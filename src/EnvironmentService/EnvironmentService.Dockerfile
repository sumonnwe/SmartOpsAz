FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/Shared/SmartOpsAz.IntegrationEvents/SmartOpsAz.IntegrationEvents.csproj", "src/Shared/SmartOpsAz.IntegrationEvents/"]
COPY ["src/EnvironmentService/EnvironmentService.Domain/EnvironmentService.Domain.csproj", "src/EnvironmentService/EnvironmentService.Domain/"]
COPY ["src/EnvironmentService/EnvironmentService.Infrastructure/EnvironmentService.Infrastructure.csproj", "src/EnvironmentService/EnvironmentService.Infrastructure/"]
COPY ["src/EnvironmentService/EnvironmentService.Application/EnvironmentService.Application.csproj", "src/EnvironmentService/EnvironmentService.Application/"]
COPY ["src/EnvironmentService/EnvironmentService.Api/EnvironmentService.Api.csproj", "src/EnvironmentService/EnvironmentService.Api/"]
COPY ["Directory.Packages.props", "."]

RUN dotnet restore "src/EnvironmentService/EnvironmentService.Api/EnvironmentService.Api.csproj"
COPY . .
WORKDIR "/src/src/EnvironmentService/EnvironmentService.Api"
RUN dotnet build "EnvironmentService.Api.csproj" -c Release -o /app/build

FROM build AS migration
RUN dotnet tool install --global dotnet-ef
ENV PATH="${PATH}:/root/.dotnet/tools"
WORKDIR /src

FROM build AS publish
RUN dotnet publish "EnvironmentService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EnvironmentService.Api.dll"]