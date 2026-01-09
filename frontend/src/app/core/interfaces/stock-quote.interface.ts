export interface StockQuote {
  symbol: string;
  price: number;
  change: number;
  changePercent: number;
  volume: number;
  timestamp: string;
  trend: 'Up' | 'Down' | 'Neutral';
}
