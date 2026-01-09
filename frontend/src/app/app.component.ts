import { Component, signal, OnInit, OnDestroy, inject } from "@angular/core";
import { Subscription } from "rxjs";
import { SseService } from "./core/services";
import { StockQuote, MarketSummary, Notification } from "./core/interfaces";
import { StockCardComponent } from "./features/dashboard/stock-card/stock-card.component";
import { MarketSummaryComponent } from "./features/dashboard/market-summary/market-summary.component";
import { NotificationsComponent } from "./features/dashboard/notifications/notifications.component";

@Component({
  selector: "app-root",
  standalone: true,
  imports: [
    StockCardComponent,
    MarketSummaryComponent,
    NotificationsComponent,
  ],
  templateUrl: "./app.component.html",
  styleUrls: ["./app.component.css"],
})
export class AppComponent implements OnInit, OnDestroy {
  private readonly sseService = inject(SseService);

  // Signal-based state
  protected readonly stocks = signal<StockQuote[]>([]);
  protected readonly marketSummary = signal<MarketSummary | null>(null);
  protected readonly notifications = signal<Notification[]>([]);
  protected readonly isConnected = signal(false);

  private marketSubscription?: Subscription;
  private notificationSubscription?: Subscription;

  ngOnInit(): void {
    this.connectToMarketStream();
    this.connectToNotifications();
  }

  ngOnDestroy(): void {
    this.marketSubscription?.unsubscribe();
    this.notificationSubscription?.unsubscribe();
  }

  private connectToMarketStream(): void {
    this.marketSubscription = this.sseService.connectToMarketStream().subscribe({
      next: (event) => {
        this.isConnected.set(true);

        if (event.type === "stockPrice") {
          const stockData = event.data as StockQuote;
          const currentStocks = this.stocks();
          const existingIndex = currentStocks.findIndex(
            (s) => s.symbol === stockData.symbol
          );

          if (existingIndex >= 0) {
            const updatedStocks = [...currentStocks];
            updatedStocks[existingIndex] = stockData;
            this.stocks.set(updatedStocks);
          } else {
            this.stocks.set([...currentStocks, stockData]);
          }
        } else if (event.type === "marketSummary") {
          this.marketSummary.set(event.data as MarketSummary);
        }
      },
      error: () => {
        this.isConnected.set(false);
      }
    });
  }

  private connectToNotifications(): void {
    this.notificationSubscription = this.sseService.connectToNotifications().subscribe({
      next: (notification) => {
        const currentNotifications = this.notifications();
        this.notifications.set([notification, ...currentNotifications].slice(0, 10));
      }
    });
  }
}
