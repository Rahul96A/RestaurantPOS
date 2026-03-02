export const APP_NAME = 'RestaurantPOS';
export const CURRENCY_SYMBOL = '\u20B9';
export const DEFAULT_TERMINAL = 'T-001';

export const ORDER_TYPES = [
  { value: 'DineIn', label: 'Dine In' },
  { value: 'TakeAway', label: 'Take Away' },
  { value: 'Delivery', label: 'Delivery' },
] as const;

export const PAYMENT_METHODS = [
  { value: 'Cash', label: 'Cash' },
  { value: 'Card', label: 'Card' },
  { value: 'UPI', label: 'UPI' },
] as const;

export const KOT_STATUS_COLORS: Record<string, string> = {
  Received: 'blue',
  Preparing: 'orange',
  Ready: 'green',
  Served: 'gray',
  Cancelled: 'red',
};

export const LOYALTY_TIER_COLORS: Record<string, string> = {
  Bronze: 'orange',
  Silver: 'gray',
  Gold: 'yellow',
  Platinum: 'violet',
};

export const ROLE_LABELS: Record<string, string> = {
  Admin: 'Administrator',
  Manager: 'Manager',
  Cashier: 'Cashier',
  Kitchen: 'Kitchen Staff',
};
