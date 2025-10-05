# MCP SSE (Server-Sent Events) Transport Guide

## Overview

The MCP (Model Context Protocol) framework includes a complete **Server-Sent Events (SSE)** transport implementation that enables real-time, web-based communication with MCP servers. This is **true SSE protocol**, not generic streamable HTTP, providing standardized one-way streaming from server to client with browser-native support.

## SSE vs Streamable HTTP

This implementation uses **true SSE (Server-Sent Events)** protocol:

✅ **SSE Protocol Features:**
- One-way streaming: Server → Client only
- Uses `text/event-stream` content type
- Maintains persistent connection
- Events structured with `event:`, `data:`, `id:` fields
- Browser-native support via `EventSource` API
- Automatic reconnection capabilities

❌ **Not Generic Streamable HTTP:**
- Not chunked transfer encoding
- Not NDJSON streaming
- Not custom streaming format

## Implementation Status: ✅ COMPLETE

**Implementation:** `StreamableHttpSseTransport` in `Shared.MCP.Transport`  
**Pattern:** Follows the same `IMcpTransport` interface as `StdioTransport`  
**Features:** Full SSE support with MCP Inspector compatibility

## Architecture

### Transport Layer
```
┌─────────────────┐    HTTP POST     ┌──────────────────────┐
│   MCP Client    │ ────────────────► │ StreamableHttpSse    │
│                 │                   │ Transport            │
│                 │ ◄──── SSE ────── │                      │
└─────────────────┘                   └──────────────────────┘
                                                │
                                                ▼
                                      ┌──────────────────────┐
                                      │   BaseMcpServer      │
                                      └──────────────────────┘
```

### Key Components
- **`StreamableHttpSseTransport`** - Main SSE transport implementation
- **`SseConnection`** - Individual SSE connection management with proper event formatting
- **`McpHttpOptions`** - Configuration options
- **True SSE Protocol Implementation:**
  - Proper `text/event-stream` content type
  - Structured events with `event:` and `data:` fields
  - Browser-compatible `EventSource` API support
- **Dual Operation Modes:**
  - **Synchronous:** Request-response when no SSE connections
  - **Asynchronous:** SSE broadcast to connected clients

## Configuration

### Basic Configuration
```json
{
  "McpServer": {
    "Name": "MCP.Example",
    "Version": "1.0.0",
    "Transport": "HTTP_SSE",
    "Http": {
      "Port": 6200,
      "Host": "localhost",
      "BasePath": "/mcp",
      "SsePath": "/sse",
      "MessagePath": "/message"
    }
  }
}
```

### Configuration Options

| Property | Default | Description |
|----------|---------|-------------|
| `Transport` | `"STDIO"` | Set to `"HTTP_SSE"` to enable SSE transport |
| `Http.Port` | `8080` | Port for HTTP listener |
| `Http.Host` | `"localhost"` | Host to bind to |
| `Http.BasePath` | `"/mcp"` | Base path for all MCP endpoints |
| `Http.SsePath` | `"/sse"` | SSE endpoint path |
| `Http.MessagePath` | `"/message"` | Message POST endpoint path |

### Endpoint URLs
With default configuration:
- **SSE Endpoint:** `http://localhost:6200/mcp/sse`
- **Message Endpoint:** `http://localhost:6200/mcp/message`
- **Base Endpoint:** `http://localhost:6200/mcp` (also accepts POST)

## SSE Protocol Format

The implementation follows the **W3C Server-Sent Events specification**:

### SSE Response Headers
```http
Content-Type: text/event-stream
Cache-Control: no-cache
Connection: keep-alive
Access-Control-Allow-Origin: *
```

### SSE Event Format
```
event: endpoint
data: http://localhost:6200/mcp/message

event: message
data: {"jsonrpc":"2.0","id":1,"result":{"protocolVersion":"2024-11-05"}}

```

### Implementation Details
<augment_code_snippet path="Shared/Shared.MCP/Transport/StreamableHttpSseTransport.cs" mode="EXCERPT">
```csharp
// SSE headers are set correctly
response.ContentType = "text/event-stream";
response.Headers.Add("Cache-Control", "no-cache");
response.Headers.Add("Connection", "keep-alive");

// Events are properly formatted
var eventData = $"event: {eventType}\ndata: {data}\n\n";
```
</augment_code_snippet>

## Usage Examples

### 1. Enable SSE Transport in Existing MCP Server

Update `appsettings.json`:
```json
{
  "McpServer": {
    "Transport": "HTTP_SSE",
    "Http": {
      "Port": 6200
    }
  }
}
```

### 2. JavaScript Client Example
```javascript
// Establish SSE connection
const eventSource = new EventSource('http://localhost:6200/mcp/sse');

// Listen for endpoint discovery
eventSource.addEventListener('endpoint', (event) => {
    console.log('Message endpoint:', event.data);
    messageEndpoint = event.data;
});

// Listen for MCP messages
eventSource.addEventListener('message', (event) => {
    console.log('Received MCP message:', event.data);
    handleMcpMessage(JSON.parse(event.data));
});

// Send MCP message
async function sendMcpMessage(message) {
    const response = await fetch(messageEndpoint, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify(message)
    });
    
    if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
    }
    
    return await response.json();
}
```

### 3. cURL Testing
```bash
# Test SSE connection (will show endpoint event)
curl -N -H "Accept: text/event-stream" http://localhost:6200/mcp/sse

# Send MCP initialize request
curl -X POST http://localhost:6200/mcp/message \
  -H "Content-Type: application/json" \
  -d '{
    "jsonrpc": "2.0",
    "id": 1,
    "method": "initialize",
    "params": {
      "protocolVersion": "2024-11-05",
      "capabilities": {},
      "clientInfo": {
        "name": "test-client",
        "version": "1.0.0"
      }
    }
  }'
```

## Features

### CORS Support
- **Preflight handling:** Automatic OPTIONS request handling
- **Headers:** Configurable CORS headers for web clients
- **Origins:** Currently allows all origins (`*`) for development

### MCP Inspector Compatibility
- **Endpoint discovery:** Automatic endpoint event on SSE connection
- **Protocol compliance:** Full MCP protocol support
- **Debugging:** Compatible with MCP debugging tools

### Connection Management
- **Auto-cleanup:** Automatic removal of disconnected clients
- **Connection tracking:** Unique ID for each SSE connection
- **Error handling:** Graceful handling of connection failures

### Dual Operation Modes

#### Synchronous Mode (No SSE Connections)
- Request-response pattern
- 30-second timeout for responses
- Compatible with simple HTTP clients

#### Asynchronous Mode (With SSE Connections)
- Broadcast messages to all connected clients
- Immediate HTTP response acknowledgment
- Real-time message delivery

## Logging

The transport provides detailed logging at different levels:

```csharp
// Information level
_logger.LogInformation("HTTP listener started on {BaseUrl}", baseUrl);
_logger.LogInformation("SSE connection established: {ConnectionId}", connectionId);

// Debug level
_logger.LogDebug("Received message via POST: {MessageLength} characters", message.Length);
_logger.LogDebug("Broadcasting message to {ConnectionCount} connections", connectionCount);
```

## Error Handling

### Common Scenarios
- **Connection failures:** Automatic cleanup and logging
- **Timeout handling:** 30-second timeout for synchronous responses
- **JSON parsing errors:** Graceful error responses
- **Port conflicts:** Clear error messages on startup

### HTTP Status Codes
- **200:** Successful request/response
- **404:** Unknown endpoint
- **500:** Server error
- **Options:** CORS preflight (200)

## Security Considerations

### Current Implementation
- ⚠️ **Development focused:** CORS allows all origins
- ⚠️ **No authentication:** Open access to endpoints
- ⚠️ **HTTP only:** No HTTPS enforcement

### Production Recommendations
- ✅ Implement authentication/authorization
- ✅ Restrict CORS origins
- ✅ Enable HTTPS/TLS
- ✅ Add rate limiting
- ✅ Implement request validation

## Troubleshooting

### Common Issues

1. **Port already in use**
   ```
   Failed to start HTTP listener: Address already in use
   ```
   **Solution:** Change the port in configuration or stop conflicting service

2. **SSE connection drops**
   ```
   SSE connection error: {ConnectionId}
   ```
   **Solution:** Check network connectivity and client implementation

3. **CORS errors in browser**
   ```
   Access to fetch blocked by CORS policy
   ```
   **Solution:** Verify CORS headers are properly set (should work by default)

### Debug Commands
```bash
# Check if server is listening
netstat -an | grep :6200

# Test basic connectivity
curl -I http://localhost:6200/mcp/sse

# Monitor SSE stream
curl -N -H "Accept: text/event-stream" http://localhost:6200/mcp/sse
```

## Next Steps

The SSE over HTTP transport is fully implemented and ready for use. To get started:

1. **Update configuration** to use `"Transport": "HTTP_SSE"`
2. **Test with cURL** to verify basic functionality
3. **Implement client** using JavaScript EventSource API
4. **Add authentication** for production use
5. **Configure HTTPS** for secure communication

For more advanced usage and integration examples, see the individual MCP server implementations in the `MCPs/` directory.
