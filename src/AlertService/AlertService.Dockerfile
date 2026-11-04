FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/Shared/SmartOpsAz.IntegrationEvents/SmartOpsAz.IntegrationEvents.csproj", "src/Shared/SmartOpsAz.IntegrationEvents/"]
COPY ["src/AlertService/AlertService.Domain/AlertService.Domain.csproj", "src/AlertService/AlertService.Domain/"]
COPY ["src/AlertService/AlertService.Infrastructure/AlertService.Infrastructure.csproj", "src/AlertService/AlertService.Infrastructure/"]
COPY ["src/AlertService/AlertService.Application/AlertService.Application.csproj", "src/AlertService/AlertService.Application/"]
COPY ["src/AlertService/AlertService.Api/AlertService.Api.csproj", "src/AlertService/AlertService.Api/"]
COPY ["Directory.Packages.props", "."]

RUN dotnet restore "src/AlertService/AlertService.Api/AlertService.Api.csproj"
COPY . .
WORKDIR "/src/src/AlertService/AlertService.Api"
RUN dotnet build "AlertService.Api.csproj" -c Release -o /app/build

FROM build AS migration
RUN dotnet tool install --global dotnet-ef
ENV PATH="${PATH}:/root/.dotnet/tools"
WORKDIR /src

FROM build AS publish
RUN dotnet publish "AlertService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AlertService.Api.dll"]