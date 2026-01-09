# Backend - .NET 10 Server-Sent Events API

This is the backend API for the Stock Market Dashboard, built with .NET 10 and demonstrating Server-Sent Events (SSE).

## Quick Start

```bash
dotnet restore
dotnet run
```

The API will be available at `http://localhost:5000`

## API Endpoints

### 1. Simple Stock Stream
**GET** `/stocks/simple`

Returns a simple text stream of stock prices for AAPL.

**Example Response:**
```
data: AAPL: $152.45

data: AAPL: $151.89

data: AAPL: $153.12
```

### 2. JSON Stock Stream
**GET** `/stocks/json?symbol={symbol}`

Returns a JSON stream of detailed stock data for the specified symbol.

**Parameters:**
- `symbol` (optional): Stock symbol (default: AAPL)

**Example Response:**
```
event: stockPrice
data: {"symbol":"AAPL","price":152.45,"change":1.23,"changePercent":0.81,"volume":5234567,"timestamp":"2026-01-09T10:30:00Z","trend":"Up"}
```

### 3. Market Stream
**GET** `/market/stream`

Returns a combined stream of multiple stocks and market summary data.

**Event Types:**
- `stockPrice`: Individual stock updates
- `marketSummary`: Aggregate market statistics

**Example Response:**
```
event: stockPrice
id: 1
data: {"symbol":"AAPL","price":152.45,...}

event: stockPrice
id: 2
data: {"symbol":"GOOGL","price":141.23,...}

event: marketSummary
id: 7
data: {"totalVolume":75000000,"activeTraders":25000,"marketStatus":"Open","timestamp":"2026-01-09T10:30:00Z"}
```

### 4. Notifications Stream
**GET** `/notifications`

Returns a stream of market notifications and alerts.

**Example Response:**
```
event: notification
id: 1
data: {"id":1,"message":"Stock alert: AAPL crossed resistance level","type":"info","timestamp":"2026-01-09T10:30:00Z"}
```

## Data Models

### StockQuote
```csharp
public record StockQuote(
    string Symbol,        // Stock ticker symbol
    decimal Price,        // Current price
    decimal Change,       // Price change
    decimal ChangePercent,// Percentage change
    long Volume,          // Trading volume
    DateTime Timestamp,   // Update time
    string Trend          // "Up", "Down", or "Neutral"
);
```

### Notification
```csharp
public record Notification(
    int Id,              // Unique identifier
    string Message,      // Notification text
    string Type,         // "info", "success", "warning", or "error"
    DateTime Timestamp   // Creation time
);
```

## Configuration

### Change Port

Edit `Properties/launchSettings.json`:
```json
{
  "profiles": {
    "http": {
      "applicationUrl": "http://localhost:YOUR_PORT"
    }
  }
}
```

### Configure CORS

Edit `Program.cs`:
```csharp
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:4200", "https://your-domain.com")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
```

## Testing

### Using curl
```bash
curl -N http://localhost:5000/market/stream
```

### Using PowerShell
```powershell
Invoke-WebRequest -Uri "http://localhost:5000/market/stream" -UseBasicParsing
```

### Using Browser
Navigate to any endpoint in your browser to see the raw SSE stream.

## Deployment

### Build for Production
```bash
dotnet publish -c Release -o ./publish
```

### Run Production Build
```bash
cd publish
dotnet StockPriceTicker.dll
```

## Performance Considerations

- Each SSE connection is kept open indefinitely
- The server uses `IAsyncEnumerable` for efficient streaming
- `CancellationToken` ensures proper cleanup when clients disconnect
- Consider connection limits for production deployments

## Error Handling

The API automatically handles:
- Client disconnections (via CancellationToken)
- Connection timeouts
- Invalid parameters (returns appropriate HTTP status codes)

## Security

For production deployments:
1. Configure proper CORS origins
2. Use HTTPS
3. Implement authentication if needed
4. Set up rate limiting
5. Monitor connection counts

## Dependencies

- .NET 10 SDK
- ASP.NET Core

No additional NuGet packages required!
