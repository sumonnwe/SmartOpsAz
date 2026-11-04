
# ==========================================
# Stage 1: ASP.NET Core runtime
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base

WORKDIR /app

EXPOSE 8080
EXPOSE 8443


# ==========================================
# Stage 2: Build
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

# Central package management
COPY ["Directory.Packages.props", "./"]
COPY ["Directory.Build.props", "./"]

# Copy project files for restore caching
COPY ["src/AccessMonitoringService/AccessMonitoringService.Domain/AccessMonitoringService.Domain.csproj", "src/AccessMonitoringService/AccessMonitoringService.Domain/"]
COPY ["src/AccessMonitoringService/AccessMonitoringService.Application/AccessMonitoringService.Application.csproj", "src/AccessMonitoringService/AccessMonitoringService.Application/"]
COPY ["src/AccessMonitoringService/AccessMonitoringService.Infrastructure/AccessMonitoringService.Infrastructure.csproj", "src/AccessMonitoringService/AccessMonitoringService.Infrastructure/"]
COPY ["src/AccessMonitoringService/AccessMonitoringService.Contracts/AccessMonitoringService.Contracts.csproj", "src/AccessMonitoringService/AccessMonitoringService.Contracts/"]
COPY ["src/AccessMonitoringService/AccessMonitoringService.Api/AccessMonitoringService.Api.csproj", "src/AccessMonitoringService/AccessMonitoringService.Api/"]

# Shared integration event contracts
COPY ["src/Shared/SmartOpsAz.IntegrationEvents/SmartOpsAz.IntegrationEvents.csproj", "src/Shared/SmartOpsAz.IntegrationEvents/"]

# Restore NuGet packages
RUN dotnet restore "src/AccessMonitoringService/AccessMonitoringService.Api/AccessMonitoringService.Api.csproj"

# Copy remaining source files
COPY . .

WORKDIR /src/src/AccessMonitoringService/AccessMonitoringService.Api

# Build API
RUN dotnet build "AccessMonitoringService.Api.csproj" -c Release -o /app/build  --no-restore 


# ==========================================
# Stage 3: EF Core migrations
# ==========================================
FROM build AS migration

# Prevent SourceLink/Git metadata errors during EF design-time builds
# ENV EnableSourceControlManagerQueries=false
# ENV EnableSourceLink=false

# Use a neutral directory for global tool installation
WORKDIR /tmp

# Install EF Core CLI compatible with EF Core 9
RUN dotnet tool install --global dotnet-ef --version 9.0.0

# Make dotnet-ef accessible 
ENV PATH="${PATH}:/root/.dotnet/tools"

# Set working directory to solution root
WORKDIR /src

# Verify installation
RUN dotnet ef --version


# ==========================================
# Stage 4: Publish
# ==========================================
FROM build AS publish

RUN dotnet publish "AccessMonitoringService.Api.csproj" -c Release -o /app/publish --no-restore /p:EnableSourceControlManagerQueries=false /p:EnableSourceLink=false


# ==========================================
# Stage 5: Final runtime image
# ==========================================
FROM base AS final

WORKDIR /app

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "AccessMonitoringService.Api.dll"]
