# MCP SSE (Server-Sent Events) Transport Example

This example demonstrates how to enable and test the **true SSE (Server-Sent Events)** transport with an existing MCP server. This implementation follows the W3C SSE specification with proper `text/event-stream` content type and structured events.

## Example: Enable SSE Transport for MCP.Schema

### 1. Update Configuration

Edit `MCPs/MCP.Schema/appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.Extensions.Http": "Warning",
      "System.Net.Http.HttpClient": "Warning"
    }
  },
  "McpServer": {
    "Name": "MCP.Schema",
    "Version": "1.0.0",
    "Transport": "HTTP_SSE",  // Changed from "STDIO"
    "EnableExperimental": false,
    "Http": {
      "Port": 6160,
      "Host": "localhost",
      "BasePath": "/mcp",
      "SsePath": "/sse",
      "MessagePath": "/message"
    }
  },
  "OpenTelemetry": {
    "UseConsoleExporter": false,
    "ServiceName": "MCP.Schema",
    "ServiceVersion": "1.0.0"
  }
}
```

### 2. Start the Server

```bash
cd MCPs/MCP.Schema
dotnet run
```

Expected output:
```
info: Shared.MCP.Transport.StreamableHttpSseTransport[0]
      Starting Streamable HTTP SSE transport on localhost:6160
info: Shared.MCP.Transport.StreamableHttpSseTransport[0]
      HTTP listener started on http://127.0.0.1:6160/mcp/
info: Shared.MCP.Transport.StreamableHttpSseTransport[0]
      SSE endpoint: http://127.0.0.1:6160/mcp/sse
info: Shared.MCP.Transport.StreamableHttpSseTransport[0]
      Message endpoint: http://127.0.0.1:6160/mcp/message
```

### 3. Test SSE Connection

Open a new terminal and test the SSE endpoint:

```bash
curl -N -H "Accept: text/event-stream" http://localhost:6160/mcp/sse
```

Expected output (proper SSE format):
```
event: endpoint
data: http://localhost:6160/mcp/message

```

This shows the **true SSE protocol** with:
- `event: endpoint` - SSE event type
- `data: http://localhost:6160/mcp/message` - SSE event data
- Empty line - SSE event separator

### 4. Test MCP Communication

#### Initialize the MCP Server
```bash
curl -X POST http://localhost:6160/mcp/message \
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

Expected response:
```json
{
  "jsonrpc": "2.0",
  "id": 1,
  "result": {
    "protocolVersion": "2024-11-05",
    "capabilities": {
      "resources": {},
      "prompts": {},
      "tools": {}
    },
    "serverInfo": {
      "name": "MCP.Schema",
      "version": "1.0.0"
    }
  }
}
```

#### List Available Tools
```bash
curl -X POST http://localhost:6160/mcp/message \
  -H "Content-Type: application/json" \
  -d '{
    "jsonrpc": "2.0",
    "id": 2,
    "method": "tools/list",
    "params": {}
  }'
```

### 5. JavaScript Client Example

Create `test-client.html`:

```html
<!DOCTYPE html>
<html>
<head>
    <title>MCP SSE Test Client</title>
</head>
<body>
    <h1>MCP SSE Test Client</h1>
    <div id="status">Connecting...</div>
    <div id="messages"></div>
    
    <button onclick="sendInitialize()">Initialize</button>
    <button onclick="listTools()">List Tools</button>
    
    <script>
        let messageEndpoint = '';
        let requestId = 1;
        
        // Connect to SSE
        const eventSource = new EventSource('http://localhost:6160/mcp/sse');
        
        eventSource.addEventListener('endpoint', (event) => {
            messageEndpoint = event.data;
            document.getElementById('status').textContent = 
                `Connected! Message endpoint: ${messageEndpoint}`;
        });
        
        eventSource.addEventListener('message', (event) => {
            const message = JSON.parse(event.data);
            addMessage('Received', message);
        });
        
        eventSource.onerror = (error) => {
            document.getElementById('status').textContent = 'Connection error';
            console.error('SSE error:', error);
        };
        
        async function sendMcpMessage(message) {
            addMessage('Sent', message);
            
            try {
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
                
                const result = await response.json();
                addMessage('Response', result);
                return result;
            } catch (error) {
                addMessage('Error', { error: error.message });
                throw error;
            }
        }
        
        function sendInitialize() {
            sendMcpMessage({
                jsonrpc: "2.0",
                id: requestId++,
                method: "initialize",
                params: {
                    protocolVersion: "2024-11-05",
                    capabilities: {},
                    clientInfo: {
                        name: "web-test-client",
                        version: "1.0.0"
                    }
                }
            });
        }
        
        function listTools() {
            sendMcpMessage({
                jsonrpc: "2.0",
                id: requestId++,
                method: "tools/list",
                params: {}
            });
        }
        
        function addMessage(type, message) {
            const div = document.createElement('div');
            div.innerHTML = `<strong>${type}:</strong> <pre>${JSON.stringify(message, null, 2)}</pre>`;
            document.getElementById('messages').appendChild(div);
        }
    </script>
</body>
</html>
```

Open `test-client.html` in a web browser to test the SSE connection interactively.

### 6. Multiple Clients Test

You can test multiple clients by:

1. **Keep the SSE connection open** in one terminal:
   ```bash
   curl -N -H "Accept: text/event-stream" http://localhost:6160/mcp/sse
   ```

2. **Send messages from another terminal**:
   ```bash
   curl -X POST http://localhost:6160/mcp/message \
     -H "Content-Type: application/json" \
     -d '{"jsonrpc":"2.0","id":3,"method":"tools/list","params":{}}'
   ```

3. **Observe broadcast** - The message should appear in the SSE stream.

### 7. Performance Testing

Test with multiple concurrent connections:

```bash
# Terminal 1 - SSE connection
curl -N -H "Accept: text/event-stream" http://localhost:6160/mcp/sse &

# Terminal 2 - Another SSE connection  
curl -N -H "Accept: text/event-stream" http://localhost:6160/mcp/sse &

# Terminal 3 - Send message (should broadcast to both)
curl -X POST http://localhost:6160/mcp/message \
  -H "Content-Type: application/json" \
  -d '{"jsonrpc":"2.0","id":4,"method":"tools/list","params":{}}'
```

## Expected Behavior

### Synchronous Mode (No SSE Connections)
- HTTP POST returns the actual MCP response
- 30-second timeout for responses
- Direct request-response pattern

### Asynchronous Mode (With SSE Connections)
- HTTP POST returns `{}` immediately
- Actual response is broadcast via SSE to all connected clients
- Real-time message delivery

## Switching Back to STDIO

To switch back to STDIO transport, simply change the configuration:

```json
{
  "McpServer": {
    "Transport": "STDIO"
  }
}
```

The server will automatically use `StdioTransport` instead of `StreamableHttpSseTransport`.

## Next Steps

1. **Try with other MCP servers** - Any MCP server can use SSE transport
2. **Build a web interface** - Create a full web-based MCP client
3. **Add authentication** - Implement security for production use
4. **Monitor performance** - Test with multiple concurrent clients
5. **Integrate with tools** - Use with MCP Inspector or other debugging tools

This example demonstrates that the SSE over HTTP transport is fully functional and ready for use with any MCP server in the system.
