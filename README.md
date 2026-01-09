# Stock Market Dashboard - Professional Architecture

A production-ready real-time stock market dashboard demonstrating Server-Sent Events (SSE) with .NET 10 backend and Angular frontend, structured according to industry best practices.

![Stock Market Dashboard](https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge&logo=.net)
![Angular](https://img.shields.io/badge/Angular-19-DD0031?style=for-the-badge&logo=angular)
![TypeScript](https://img.shields.io/badge/TypeScript-5.6-3178C6?style=for-the-badge&logo=typescript)

## 🌟 Features

- **Real-Time Stock Price Updates** - Live streaming of stock prices with automatic updates
- **Market Summary Dashboard** - Aggregate market statistics updated in real-time
- **Live Notifications** - Push notifications for important market events
- **Beautiful UI** - Modern, responsive design with smooth animations
- **Professional Architecture** - Industry-standard folder structure and separation of concerns
- **Clean Code** - SOLID principles, dependency injection, and service-oriented design

## 🏗️ Architecture

### Backend (.NET 10) - Clean Architecture

```
backend/
├── Models/                   # Domain models
│   ├── StockQuote.cs
│   ├── Notification.cs
│   └── MarketSummary.cs
├── Services/                 # Business logic
│   ├── IStockService.cs
│   ├── StockService.cs
│   ├── INotificationService.cs
│   └── NotificationService.cs
├── Endpoints/                # API endpoints
│   ├── StockEndpoints.cs
│   ├── MarketEndpoints.cs
│   └── NotificationEndpoints.cs
├── Configuration/            # App configuration
│   └── CorsConfiguration.cs
├── Extensions/               # Service extensions
│   └── ServiceCollectionExtensions.cs
└── Program.cs               # Application entry point
```

**Key Design Patterns:**
- **Dependency Injection** - All services registered in DI container
- **Interface Segregation** - Services defined with clear interfaces
- **Endpoint Grouping** - Logical API endpoint organization
- **Configuration as Code** - Centralized configuration management

### Frontend (Angular) - Feature-Based Architecture

```
frontend/src/app/
├── core/                     # Singleton services & app-wide code
│   ├── interfaces/           # TypeScript interfaces
│   │   ├── stock-quote.interface.ts
│   │   ├── market-summary.interface.ts
│   │   ├── notification.interface.ts
│   │   └── index.ts          # Barrel export
│   └── services/             # Core services
│       ├── sse.service.ts    # Server-Sent Events service
│       └── index.ts          # Barrel export
├── features/                 # Feature modules
│   └── dashboard/            # Dashboard feature
│       ├── stock-card/       # Stock card component (3 files)
│       │   ├── stock-card.component.ts
│       │   ├── stock-card.component.html
│       │   └── stock-card.component.css
│       ├── market-summary/   # Market summary component (3 files)
│       │   ├── market-summary.component.ts
│       │   ├── market-summary.component.html
│       │   └── market-summary.component.css
│       └── notifications/    # Notifications component (3 files)
│           ├── notifications.component.ts
│           ├── notifications.component.html
│           └── notifications.component.css
├── environments/             # Environment configs
│   ├── environment.ts
│   └── environment.prod.ts
├── app.component.ts          # Root component logic
├── app.component.html        # Root component template
└── app.component.css         # Root component styles
```

**Key Design Patterns:**
- **Feature-Based Structure** - Components organized by feature
- **Core Module** - Singleton services in core folder
- **Environment Configuration** - Environment-specific settings

## 🚀 Quick Start

### Backend

```bash
cd backend
dotnet restore
dotnet build
dotnet run
```

Server runs on `http://localhost:5000`

### Frontend

```bash
cd frontend
npm install
npm start
```

App runs on `http://localhost:4200`

## 📚 Project Structure Benefits

### ✅ Scalability
- Easy to add new features
- Clear separation of concerns

### ✅ Maintainability
- Predictable file locations
- Consistent naming conventions

### ✅ Testability
- Services isolated and mockable
- Dependency injection enabled

## 📝 License

MIT License
