#!/bin/bash

set -e

echo "=========================================="
echo "SmartOpsAz Build & Test Verification"
echo "=========================================="
echo ""

# Colors
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m'

# Initialize counters
TOTAL_TESTS=0
PASSED_TESTS=0
FAILED_TESTS=0

echo -e "${BLUE}Phase 1: Solution Restore${NC}"
echo "---"
if dotnet restore 2>&1 | tail -5; then
    echo -e "${GREEN}✓ Solution restored successfully${NC}\n"
else
    echo -e "${RED}✗ Solution restore failed${NC}\n"
    exit 1
fi

echo -e "${BLUE}Phase 2: Solution Build${NC}"
echo "---"
if dotnet build -c Release 2>&1 | tail -10; then
    echo -e "${GREEN}✓ Solution built successfully${NC}\n"
else
    echo -e "${RED}✗ Solution build failed${NC}\n"
    exit 1
fi

echo -e "${BLUE}Phase 3: Unit Tests${NC}"
echo "---"

# Array of test projects
test_projects=(
    "src/IdentityService/IdentityService.Tests"
    "src/InventoryService/InventoryService.Tests"
    "src/DeviceService/DeviceService.Tests"
    "src/EnvironmentService/EnvironmentService.Tests"
    "src/AlertService/AlertService.Tests"
    "src/NotificationService/NotificationService.Tests"
)

for project in "${test_projects[@]}"; do
    echo "Testing: $project"

    if [ -d "$project" ]; then
        if dotnet test "$project" -c Release --logger "console;verbosity=minimal" 2>&1 | tee /tmp/test_output.txt; then
            # Count tests from output
            test_count=$(grep -o "[0-9]* passed" /tmp/test_output.txt | grep -o "[0-9]*" | head -1)
            if [ -n "$test_count" ]; then
                PASSED_TESTS=$((PASSED_TESTS + test_count))
                TOTAL_TESTS=$((TOTAL_TESTS + test_count))
                echo -e "${GREEN}✓ $project: $test_count tests passed${NC}"
            fi
        else
            echo -e "${RED}✗ $project: tests failed${NC}"
            FAILED_TESTS=$((FAILED_TESTS + 1))
        fi
    else
        echo -e "${YELLOW}⊘ $project: not found (skipped)${NC}"
    fi
    echo ""
done

echo -e "${BLUE}Phase 4: Code Quality Checks${NC}"
echo "---"

# Check for obvious issues
echo "Checking for obvious issues..."
if grep -r "TODO:" src/ --include="*.cs" 2>/dev/null | head -5; then
    echo -e "${YELLOW}⚠ TODO comments found (not blocking)${NC}"
fi

echo ""

echo "=========================================="
echo "Build & Test Verification Summary"
echo "=========================================="
echo -e "Total Tests Run: ${BLUE}$TOTAL_TESTS${NC}"
echo -e "Tests Passed: ${GREEN}$PASSED_TESTS${NC}"
echo -e "Tests Failed: ${RED}$FAILED_TESTS${NC}"
echo ""

if [ $FAILED_TESTS -eq 0 ]; then
    echo -e "${GREEN}✓ All checks passed!${NC}"
    echo ""
    echo "Next steps:"
    echo "1. Start Docker: docker-compose up -d"
    echo "2. Run integration tests: bash scripts/run-integration-tests.sh"
    echo "3. Verify end-to-end flows"
    exit 0
else
    echo -e "${RED}✗ Some checks failed. Please review and fix.${NC}"
    exit 1
fi