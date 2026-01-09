import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { StockQuote, MarketSummary, Notification } from '../interfaces';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class SseService {
  private readonly apiUrl = environment.apiUrl;

  connectToMarketStream(): Observable<{ type: string, data: StockQuote | MarketSummary }> {
    return new Observable(observer => {
      const eventSource = new EventSource(`${this.apiUrl}/market/stream`);

      eventSource.onmessage = (event: MessageEvent) => {
        try {
          const parsed = JSON.parse(event.data);
          
          if (parsed.eventType === 'stockPrice') {
            observer.next({ type: 'stockPrice', data: parsed.data });
          } else if (parsed.eventType === 'marketSummary') {
            observer.next({ type: 'marketSummary', data: parsed.data });
          }
        } catch (error) {
          observer.error(error);
        }
      };

      eventSource.onerror = (error) => {
        observer.error(error);
      };

      return () => {
        eventSource.close();
      };
    });
  }

  connectToNotifications(): Observable<Notification> {
    return new Observable(observer => {
      const eventSource = new EventSource(`${this.apiUrl}/notifications`);

      eventSource.onmessage = (event: MessageEvent) => {
        try {
          const parsed = JSON.parse(event.data);
          
          if (parsed.eventType === 'notification' && parsed.data) {
            observer.next(parsed.data);
          }
        } catch (error) {
          observer.error(error);
        }
      };

      eventSource.onerror = (error) => {
        observer.error(error);
      };

      return () => {
        eventSource.close();
      };
    });
  }
}
