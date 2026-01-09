import { Component, input } from '@angular/core';
import { MarketSummary } from '../../../core/interfaces';

@Component({
  selector: 'app-market-summary',
  standalone: true,
  imports: [],
  templateUrl: './market-summary.component.html',
  styleUrls: ['./market-summary.component.css']
})
export class MarketSummaryComponent {
  summary = input<MarketSummary | null>(null);

  formatVolume(volume: number): string {
    if (volume >= 1000000) {
      return (volume / 1000000).toFixed(2) + 'M';
    }
    return volume.toString();
  }

  formatNumber(num: number): string {
    return num.toLocaleString();
  }

  formatTime(timestamp: string): string {
    const date = new Date(timestamp);
    return date.toLocaleTimeString();
  }
}
