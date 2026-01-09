# Frontend - Angular Stock Market Dashboard

Beautiful real-time stock market dashboard built with Angular 19, consuming Server-Sent Events from the .NET backend.

## Quick Start

```bash
npm install
npm start
```

The application will be available at `http://localhost:4200`

## Features

### 📊 Real-Time Stock Cards
- Live price updates every second
- Visual indicators for price trends (Up/Down/Neutral)
- Formatted volume display (K/M notation)
- Flash animation on updates
- Responsive card design

### 📈 Market Summary
- Total market volume
- Active traders count
- Market status indicator
- Real-time timestamp updates
- Gradient background with glassmorphism

### 🔔 Live Notifications
- Push notifications for market events
- Color-coded by type (info, success, warning, error)
- Sliding animations
- Relative time display ("2m ago")
- Auto-scroll with latest at top

### 🎨 Beautiful UI
- Modern gradient background
- Smooth animations and transitions
- Responsive grid layout
- Custom scrollbars
- Connection status indicator

## Project Structure

```
frontend/src/app/
├── core/
│   ├── interfaces/            # TypeScript interfaces
│   │   ├── stock-quote.interface.ts
│   │   ├── market-summary.interface.ts
│   │   ├── notification.interface.ts
│   │   └── index.ts
│   └── services/              # Core services
│       ├── sse.service.ts     # SSE connection handling
│       └── index.ts
├── features/
│   └── dashboard/
│       ├── stock-card/        # Individual stock display
│       │   ├── stock-card.component.ts
│       │   ├── stock-card.component.html
│       │   └── stock-card.component.css
│       ├── market-summary/    # Market statistics
│       │   ├── market-summary.component.ts
│       │   ├── market-summary.component.html
│       │   └── market-summary.component.css
│       └── notifications/      # Notification feed
│           ├── notifications.component.ts
│           ├── notifications.component.html
│           └── notifications.component.css
├── environments/
│   ├── environment.ts
│   └── environment.prod.ts
├── app.component.ts           # Root component logic
├── app.component.html         # Root component template
└── app.component.css          # Root component styles
```

## Components

### StockCardComponent
Displays individual stock information with real-time updates.

**Inputs:**
- `stock: StockQuote` - Stock data to display

**Features:**
- Automatic flash animation on update
- Trend badge with icon
- Formatted price and volume
- Change percentage display

### MarketSummaryComponent
Shows aggregate market statistics.

**Inputs:**
- `summary: MarketSummary | null` - Market summary data

**Features:**
- Grid layout with icons
- Hover effects
- Formatted large numbers

### NotificationsComponent
Displays a feed of real-time notifications.

**Inputs:**
- `notifications: Notification[]` - Array of notifications

**Features:**
- Color-coded by type
- Sliding animations
- Relative timestamps
- Scrollable list (max 10 items)

## Services

### SseService
Handles all Server-Sent Events connections.

**Methods:**

```typescript
// Connect to market stream
connectToMarketStream(): Observable<{type: string, data: StockQuote | MarketSummary}>

// Connect to notifications
connectToNotifications(): Observable<Notification>
```

**Features:**
- Automatic event parsing
- Type-safe observables
- Error handling
- Proper cleanup on unsubscribe

## Models

### StockQuote
```typescript
interface StockQuote {
  symbol: string;
  price: number;
  change: number;
  changePercent: number;
  volume: number;
  timestamp: string;
  trend: 'Up' | 'Down' | 'Neutral';
}
```

### MarketSummary
```typescript
interface MarketSummary {
  totalVolume: number;
  activeTraders: number;
  marketStatus: string;
  timestamp: string;
}
```

### Notification
```typescript
interface Notification {
  id: number;
  message: string;
  type: 'info' | 'success' | 'warning' | 'error';
  timestamp: string;
}
```

## Configuration

### API URL
Edit `src/app/core/services/sse.service.ts`:
```typescript
private readonly API_URL = 'http://localhost:5000';
```

### Port
Edit `angular.json` or use CLI flag:
```bash
ng serve --port 4200
```

## Styling

The application uses:
- **CSS Custom Properties** for theming
- **CSS Grid** for layout
- **Flexbox** for component alignment
- **CSS Animations** for smooth transitions
- **Google Fonts** (Inter)

### Color Scheme
```css
--primary-color: #667eea
--secondary-color: #764ba2
--success-color: #10b981
--danger-color: #ef4444
```

## Development

### Run Development Server
```bash
npm start
```

### Build for Production
```bash
npm run build
```

Output will be in `dist/` folder.

### Run Tests
```bash
npm test
```

### Code Linting
```bash
ng lint
```

## Browser Support

- ✅ Chrome 60+
- ✅ Firefox 55+
- ✅ Safari 12+
- ✅ Edge 79+
- ❌ Internet Explorer (SSE not supported)

## Performance Tips

1. **TrackBy Functions**: Used in all `*ngFor` loops for efficient rendering
2. **OnPush Change Detection**: Can be added for better performance
3. **Lazy Loading**: Components are standalone for potential lazy loading
4. **Subscription Management**: All subscriptions properly cleaned up

## Troubleshooting

### Can't Connect to Backend
- Ensure backend is running on `http://localhost:5000`
- Check CORS configuration in backend
- Verify API_URL in `core/services/sse.service.ts`

### Blank Screen
- Check browser console for errors
- Ensure Angular dependencies are installed: `npm install`
- Try clearing cache: `npm cache clean --force`

### Styles Not Loading
- Check that `styles.css` is included in `angular.json`
- Verify Google Fonts are loading
- Check browser developer tools for CSS errors

## Deployment

### Static Hosting (Netlify, Vercel, GitHub Pages)

1. Build the application:
```bash
npm run build
```

2. Deploy the `dist/stock-ticker-frontend` folder

3. Update API URL for production backend

### Docker

Create `Dockerfile`:
```dockerfile
FROM node:18 as build
WORKDIR /app
COPY package*.json ./
RUN npm install
COPY . .
RUN npm run build

FROM nginx:alpine
COPY --from=build /app/dist/stock-ticker-frontend /usr/share/nginx/html
```

Build and run:
```bash
docker build -t stock-ticker-frontend .
docker run -p 80:80 stock-ticker-frontend
```

## Dependencies

- **Angular 19** - Framework
- **RxJS 7.8** - Reactive programming
- **TypeScript 5.6** - Type safety
- **Zone.js** - Change detection

## License

MIT
