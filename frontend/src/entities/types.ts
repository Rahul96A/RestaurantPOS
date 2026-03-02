// Auth
export interface LoginRequest {
  username: string;
  password: string;
  terminalId: string;
}

export interface LoginResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
  user: UserDto;
}

export interface UserDto {
  id: string;
  username: string;
  fullName: string;
  email: string;
  role: UserRole;
}

export type UserRole = 'Admin' | 'Manager' | 'Cashier' | 'Kitchen';

// Orders
export interface OrderDto {
  id: string;
  orderNumber: string;
  terminalId: string;
  orderType: string;
  status: OrderStatus;
  tableNumber?: string;
  guestCount?: number;
  subTotal: number;
  taxAmount: number;
  discountAmount: number;
  grandTotal: number;
  currency: string;
  notes?: string;
  createdAt: string;
  customerName?: string;
  createdByName: string;
  items: OrderItemDto[];
  taxes: OrderTaxDto[];
  payments: PaymentDto[];
}

export type OrderStatus =
  | 'Draft'
  | 'Confirmed'
  | 'InProgress'
  | 'Ready'
  | 'Served'
  | 'Completed'
  | 'Cancelled';

export interface OrderItemDto {
  id: string;
  menuItemId: string;
  itemName: string;
  quantity: number;
  unitPrice: number;
  lineTotal: number;
  discountType?: string;
  discountValue: number;
  discountAmount: number;
  specialInstructions?: string;
  modifiersJson?: string;
  modifierTotal: number;
}

export interface OrderTaxDto {
  id: string;
  taxType: string;
  taxName: string;
  taxRate: number;
  taxableAmount: number;
  taxAmount: number;
}

export interface PaymentDto {
  id: string;
  method: string;
  amount: number;
  currency: string;
  transactionReference?: string;
  paidAt: string;
}

export interface CreateOrderRequest {
  terminalId: string;
  orderType: string;
  tableNumber?: string;
  guestCount?: number;
  customerId?: string;
  notes?: string;
  items: CreateOrderItemRequest[];
}

export interface CreateOrderItemRequest {
  menuItemId: string;
  quantity: number;
  discountType?: string;
  discountValue: number;
  specialInstructions?: string;
  modifiersJson?: string;
  modifierTotal: number;
}

export interface AddPaymentRequest {
  method: string;
  amount: number;
  transactionReference?: string;
}

// Menu
export interface CategoryDto {
  id: string;
  name: string;
  description?: string;
  sortOrder: number;
  isActive: boolean;
  imageUrl?: string;
}

export interface CategoryWithItemsDto extends CategoryDto {
  items: MenuItemDto[];
}

export interface CreateCategoryRequest {
  name: string;
  description?: string;
  sortOrder: number;
  imageUrl?: string;
}

export interface MenuItemDto {
  id: string;
  categoryId: string;
  name: string;
  description?: string;
  sku: string;
  price: number;
  currency: string;
  taxType: string;
  taxRate: number;
  isVeg: boolean;
  isAvailable: boolean;
  isOnlineVisible: boolean;
  sortOrder: number;
  imageUrl?: string;
  kitchenStation?: string;
  preparationTimeMinutes: number;
}

export interface MenuItemDetailDto extends MenuItemDto {
  categoryName: string;
  modifierGroups: ModifierGroupDto[];
}

export interface CreateMenuItemRequest {
  categoryId: string;
  name: string;
  description?: string;
  sku: string;
  price: number;
  taxType: string;
  taxRate: number;
  isVeg: boolean;
  isOnlineVisible: boolean;
  sortOrder: number;
  imageUrl?: string;
  kitchenStation?: string;
  preparationTimeMinutes: number;
  modifierGroupIds?: string[];
}

export type UpdateMenuItemRequest = Omit<CreateMenuItemRequest, 'sku'> & {
  isAvailable: boolean;
};

export interface ModifierGroupDto {
  id: string;
  name: string;
  minSelection: number;
  maxSelection: number;
  isRequired: boolean;
  modifiers: ModifierDto[];
}

export interface ModifierDto {
  id: string;
  name: string;
  priceAdjustment: number;
  isDefault: boolean;
  sortOrder: number;
}

// Inventory
export interface StockItemDto {
  id: string;
  name: string;
  sku: string;
  unit: string;
  currentStock: number;
  minimumStock: number;
  costPerUnit: number;
  currency: string;
  isLowStock: boolean;
  supplierName?: string;
}

export interface CreateStockItemRequest {
  name: string;
  sku: string;
  unit: string;
  currentStock: number;
  minimumStock: number;
  costPerUnit: number;
  supplierId?: string;
}

export interface SupplierDto {
  id: string;
  name: string;
  contactPerson: string;
  email: string;
  phone: string;
  address?: string;
  gstNumber?: string;
  isActive: boolean;
}

export interface CreateSupplierRequest {
  name: string;
  contactPerson: string;
  email: string;
  phone: string;
  address?: string;
  gstNumber?: string;
}

export interface PurchaseOrderDto {
  id: string;
  poNumber: string;
  supplierId: string;
  supplierName: string;
  status: string;
  totalAmount: number;
  currency: string;
  expectedDeliveryDate?: string;
  notes?: string;
  createdAt: string;
  items: PurchaseOrderItemDto[];
}

export interface PurchaseOrderItemDto {
  id: string;
  stockItemId: string;
  stockItemName: string;
  orderedQuantity: number;
  receivedQuantity: number;
  unitPrice: number;
  totalPrice: number;
  unit: string;
}

export interface CreatePurchaseOrderRequest {
  supplierId: string;
  expectedDeliveryDate?: string;
  notes?: string;
  items: { stockItemId: string; orderedQuantity: number; unitPrice: number; unit: string }[];
}

// CRM
export interface CustomerDto {
  id: string;
  name: string;
  phone: string;
  email?: string;
  dateOfBirth?: string;
  address?: string;
  tier: string;
  loyaltyPoints: number;
  totalSpent: number;
  visitCount: number;
  lastVisitAt?: string;
}

export interface CustomerDetailDto extends CustomerDto {
  recentTransactions: LoyaltyTransactionDto[];
}

export interface CreateCustomerRequest {
  name: string;
  phone: string;
  email?: string;
  dateOfBirth?: string;
  address?: string;
}

export interface LoyaltyTransactionDto {
  id: string;
  transactionType: string;
  points: number;
  balanceAfter: number;
  reason?: string;
  createdAt: string;
}

export interface AdjustPointsRequest {
  points: number;
  reason: string;
}

// Kitchen
export interface KotDto {
  id: string;
  kotNumber: string;
  orderId: string;
  orderNumber?: string;
  status: KotStatus;
  station?: string;
  notes?: string;
  estimatedMinutes: number;
  createdAt: string;
  acceptedAt?: string;
  readyAt?: string;
  servedAt?: string;
  items: KotItemDto[];
}

export type KotStatus = 'Received' | 'Preparing' | 'Ready' | 'Served' | 'Cancelled';

export interface KotItemDto {
  id: string;
  menuItemId: string;
  itemName: string;
  quantity: number;
  modifiers?: string;
  specialInstructions?: string;
  status: KotStatus;
}

export interface UpdateKotStatusRequest {
  status: KotStatus;
}

// Online Orders
export interface OnlineOrderDto {
  id: string;
  externalOrderId: string;
  platform: string;
  status: string;
  customerName: string;
  customerPhone: string;
  deliveryAddress?: string;
  orderTotal: number;
  currency: string;
  pickupSlot?: string;
  deliveredAt?: string;
  linkedOrderId?: string;
  createdAt: string;
}

// Staff
export interface StaffUserDto {
  id: string;
  username: string;
  fullName: string;
  email: string;
  phone: string;
  role: UserRole;
  isActive: boolean;
  lastLoginAt?: string;
}

export interface CreateUserRequest {
  username: string;
  fullName: string;
  email: string;
  phone: string;
  password: string;
  role: UserRole;
}

export interface AuditLogDto {
  id: string;
  userId: string;
  userName: string;
  action: string;
  entityType: string;
  entityId?: string;
  ipAddress?: string;
  createdAt: string;
}
