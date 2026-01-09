import { Component, input, signal, effect } from '@angular/core';
import { StockQuote } from '../../../core/interfaces';

@Component({
  selector: 'app-stock-card',
  standalone: true,
  imports: [],
  templateUrl: './stock-card.component.html',
  styleUrls: ['./stock-card.component.css']
})
export class StockCardComponent {
  stock = input.required<StockQuote>();
  protected readonly isUpdated = signal(false);

  constructor() {
    effect(() => {
      const currentStock = this.stock();
      if (currentStock) {
        this.isUpdated.set(true);
        setTimeout(() => this.isUpdated.set(false), 500);
      }
    });
  }

  formatVolume(volume: number): string {
    if (volume >= 1000000) {
      return (volume / 1000000).toFixed(2) + 'M';
    } else if (volume >= 1000) {
      return (volume / 1000).toFixed(2) + 'K';
    }
    return volume.toString();
  }

  formatTime(timestamp: string): string {
    const date = new Date(timestamp);
    return date.toLocaleTimeString();
  }
}
