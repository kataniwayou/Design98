# MCP SSE Transport Test Script
# This script tests the SSE over HTTP transport implementation

param(
    [string]$McpProject = "MCP.Schema",
    [int]$Port = 6160,
    [int]$TimeoutSeconds = 30
)

Write-Host "Testing MCP SSE Transport for $McpProject on port $Port" -ForegroundColor Green

# Function to test HTTP endpoint
function Test-HttpEndpoint {
    param([string]$Url, [string]$Description)
    
    try {
        $response = Invoke-WebRequest -Uri $Url -Method HEAD -TimeoutSec 5 -ErrorAction Stop
        Write-Host "✅ $Description - Status: $($response.StatusCode)" -ForegroundColor Green
        return $true
    }
    catch {
        Write-Host "❌ $Description - Error: $($_.Exception.Message)" -ForegroundColor Red
        return $false
    }
}

# Function to send MCP message
function Send-McpMessage {
    param([hashtable]$Message, [string]$Endpoint)
    
    try {
        $json = $Message | ConvertTo-Json -Depth 10
        $response = Invoke-RestMethod -Uri $Endpoint -Method POST -Body $json -ContentType "application/json" -TimeoutSec 10
        Write-Host "✅ MCP Message sent successfully" -ForegroundColor Green
        return $response
    }
    catch {
        Write-Host "❌ Failed to send MCP message: $($_.Exception.Message)" -ForegroundColor Red
        return $null
    }
}

# Function to test SSE endpoint
function Test-SseEndpoint {
    param([string]$Url)
    
    try {
        # Use curl for SSE testing since PowerShell doesn't handle SSE well
        $curlPath = Get-Command curl -ErrorAction SilentlyContinue
        if (-not $curlPath) {
            Write-Host "⚠️  curl not found - skipping SSE test" -ForegroundColor Yellow
            return $false
        }
        
        Write-Host "Testing SSE endpoint with curl..." -ForegroundColor Cyan
        $process = Start-Process -FilePath "curl" -ArgumentList @("-N", "-H", "Accept: text/event-stream", $Url) -PassThru -NoNewWindow
        
        # Wait a bit for connection
        Start-Sleep -Seconds 2
        
        if (-not $process.HasExited) {
            Write-Host "✅ SSE connection established" -ForegroundColor Green
            $process.Kill()
            return $true
        } else {
            Write-Host "❌ SSE connection failed" -ForegroundColor Red
            return $false
        }
    }
    catch {
        Write-Host "❌ SSE test error: $($_.Exception.Message)" -ForegroundColor Red
        return $false
    }
}

# Main test execution
Write-Host "`n=== MCP SSE Transport Test ===" -ForegroundColor Cyan

# Step 1: Check if the MCP server is running
$baseUrl = "http://localhost:$Port"
$sseUrl = "$baseUrl/mcp/sse"
$messageUrl = "$baseUrl/mcp/message"

Write-Host "`nStep 1: Testing HTTP endpoints..." -ForegroundColor Cyan

$sseTest = Test-HttpEndpoint -Url $sseUrl -Description "SSE Endpoint"
$messageTest = Test-HttpEndpoint -Url $messageUrl -Description "Message Endpoint"

if (-not ($sseTest -and $messageTest)) {
    Write-Host "`n❌ HTTP endpoints not accessible. Is the MCP server running with HTTP_SSE transport?" -ForegroundColor Red
    Write-Host "To start the server:" -ForegroundColor Yellow
    Write-Host "  cd MCPs/$McpProject" -ForegroundColor Yellow
    Write-Host "  # Update appsettings.json to set Transport: 'HTTP_SSE'" -ForegroundColor Yellow
    Write-Host "  dotnet run" -ForegroundColor Yellow
    exit 1
}

# Step 2: Test SSE connection
Write-Host "`nStep 2: Testing SSE connection..." -ForegroundColor Cyan
$sseConnectionTest = Test-SseEndpoint -Url $sseUrl

# Step 3: Test MCP communication
Write-Host "`nStep 3: Testing MCP communication..." -ForegroundColor Cyan

# Test initialize request
$initializeMessage = @{
    jsonrpc = "2.0"
    id = 1
    method = "initialize"
    params = @{
        protocolVersion = "2024-11-05"
        capabilities = @{}
        clientInfo = @{
            name = "test-client"
            version = "1.0.0"
        }
    }
}

$initResponse = Send-McpMessage -Message $initializeMessage -Endpoint $messageUrl

if ($initResponse) {
    Write-Host "Initialize Response:" -ForegroundColor Cyan
    Write-Host ($initResponse | ConvertTo-Json -Depth 10) -ForegroundColor White
}

# Test tools/list request
$toolsMessage = @{
    jsonrpc = "2.0"
    id = 2
    method = "tools/list"
    params = @{}
}

$toolsResponse = Send-McpMessage -Message $toolsMessage -Endpoint $messageUrl

if ($toolsResponse) {
    Write-Host "`nTools List Response:" -ForegroundColor Cyan
    Write-Host ($toolsResponse | ConvertTo-Json -Depth 10) -ForegroundColor White
}

# Step 4: Summary
Write-Host "`n=== Test Summary ===" -ForegroundColor Cyan

$results = @{
    "SSE Endpoint" = $sseTest
    "Message Endpoint" = $messageTest
    "SSE Connection" = $sseConnectionTest
    "Initialize Request" = ($null -ne $initResponse)
    "Tools List Request" = ($null -ne $toolsResponse)
}

foreach ($test in $results.GetEnumerator()) {
    $status = if ($test.Value) { "✅ PASS" } else { "❌ FAIL" }
    $color = if ($test.Value) { "Green" } else { "Red" }
    Write-Host "$($test.Key): $status" -ForegroundColor $color
}

$passCount = ($results.Values | Where-Object { $_ }).Count
$totalCount = $results.Count

Write-Host "`nOverall Result: $passCount/$totalCount tests passed" -ForegroundColor $(if ($passCount -eq $totalCount) { "Green" } else { "Yellow" })

if ($passCount -eq $totalCount) {
    Write-Host "`n🎉 All tests passed! SSE transport is working correctly." -ForegroundColor Green
} else {
    Write-Host "`n⚠️  Some tests failed. Check the server configuration and logs." -ForegroundColor Yellow
}

Write-Host "`nUseful URLs:" -ForegroundColor Cyan
Write-Host "  SSE Endpoint: $sseUrl" -ForegroundColor White
Write-Host "  Message Endpoint: $messageUrl" -ForegroundColor White
Write-Host "  Test with curl: curl -N -H 'Accept: text/event-stream' $sseUrl" -ForegroundColor White

Write-Host "`nTest completed." -ForegroundColor Green
