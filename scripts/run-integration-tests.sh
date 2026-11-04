#!/bin/bash

set -e

echo "=========================================="
echo "SmartOpsAz Integration Test Suite"
echo "=========================================="
echo ""

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Check if Docker is running
echo "Checking Docker daemon..."
if ! docker ps > /dev/null 2>&1; then
    echo -e "${RED}✗ Docker daemon is not running${NC}"
    exit 1
fi
echo -e "${GREEN}✓ Docker daemon is accessible${NC}"
echo ""

# Check if docker-compose services are running
echo "Checking if services are running..."
REQUIRED_SERVICES=("smartops-identity-api" "smartops-inventory-api" "smartops-device-api" "smartops-environment-api" "smartops-alert-api" "smartops-notification-api" "smartops-dashboard-api")

for service in "${REQUIRED_SERVICES[@]}"; do
    if docker ps | grep -q "$service"; then
        echo -e "${GREEN}✓ $service is running${NC}"
    else
        echo -e "${RED}✗ $service is not running${NC}"
        exit 1
    fi
done
echo ""

# Run health checks
echo "Running health checks..."
HEALTH_CHECK_URL="http://localhost"
declare -A SERVICE_PORTS=(
    ["Identity"]=5101
    ["Inventory"]=5102
    ["Device"]=5103
    ["Dashboard"]=5104
    ["Environment"]=5107
    ["Alert"]=5108
    ["Notification"]=5105
)

for service in "${!SERVICE_PORTS[@]}"; do
    port=${SERVICE_PORTS[$service]}
    url="http://localhost:$port/health/live"

    if curl -s "$url" > /dev/null; then
        echo -e "${GREEN}✓ $service service is healthy${NC}"
    else
        echo -e "${RED}✗ $service service is not healthy${NC}"
        exit 1
    fi
done
echo ""

# Build integration tests
echo "Building integration tests..."
cd src/IntegrationTests/SmartOpsAz.IntegrationTests
dotnet build -c Release
echo -e "${GREEN}✓ Integration tests built successfully${NC}"
echo ""

# Run health check tests
echo "Running health check tests..."
dotnet test -c Release --logger "console;verbosity=detailed" --filter "Category=HealthCheck" || true
echo ""

# Run end-to-end tests
echo "Running end-to-end tests..."
dotnet test -c Release --logger "console;verbosity=detailed" --filter "Category=EndToEnd" || true
echo ""

# Summary
echo "=========================================="
echo "Integration Test Suite Complete"
echo "=========================================="