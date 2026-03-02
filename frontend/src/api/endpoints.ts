import { api } from './client';
import type {
  LoginRequest,
  LoginResponse,
  OrderDto,
  CreateOrderRequest,
  AddPaymentRequest,
  CategoryDto,
  CategoryWithItemsDto,
  CreateCategoryRequest,
  MenuItemDto,
  MenuItemDetailDto,
  CreateMenuItemRequest,
  UpdateMenuItemRequest,
  StockItemDto,
  CreateStockItemRequest,
  SupplierDto,
  CreateSupplierRequest,
  PurchaseOrderDto,
  CreatePurchaseOrderRequest,
  CustomerDto,
  CustomerDetailDto,
  CreateCustomerRequest,
  AdjustPointsRequest,
  KotDto,
  UpdateKotStatusRequest,
  OnlineOrderDto,
  StaffUserDto,
  CreateUserRequest,
  AuditLogDto,
} from '../entities/types';

// Auth
export const authApi = {
  login: (data: LoginRequest) => api.post<LoginResponse>('/auth/login', data),
  refresh: (refreshToken: string) => api.post<LoginResponse>('/auth/refresh', { refreshToken }),
  logout: () => api.post('/auth/logout'),
};

// Orders
export const orderApi = {
  create: (data: CreateOrderRequest) => api.post<OrderDto>('/orders', data),
  get: (id: string) => api.get<OrderDto>(`/orders/${id}`),
  getByTerminal: (terminalId: string) => api.get<OrderDto[]>(`/orders/terminal/${terminalId}`),
  getByStatus: (status: string) => api.get<OrderDto[]>(`/orders/status/${status}`),
  getByDateRange: (from: string, to: string) =>
    api.get<OrderDto[]>(`/orders/date-range?from=${from}&to=${to}`),
  confirm: (id: string) => api.post<OrderDto>(`/orders/${id}/confirm`),
  cancel: (id: string) => api.post<OrderDto>(`/orders/${id}/cancel`),
  complete: (id: string) => api.post<OrderDto>(`/orders/${id}/complete`),
  addPayment: (id: string, data: AddPaymentRequest) =>
    api.post<OrderDto>(`/orders/${id}/payments`, data),
};

// Menu
export const menuApi = {
  getFullMenu: () => api.get<CategoryWithItemsDto[]>('/menu/full'),
  getCategories: () => api.get<CategoryDto[]>('/menu/categories'),
  createCategory: (data: CreateCategoryRequest) => api.post<CategoryDto>('/menu/categories', data),
  getAvailableItems: () => api.get<MenuItemDto[]>('/menu/items/available'),
  getItem: (id: string) => api.get<MenuItemDetailDto>(`/menu/items/${id}`),
  createItem: (data: CreateMenuItemRequest) => api.post<MenuItemDto>('/menu/items', data),
  updateItem: (id: string, data: UpdateMenuItemRequest) =>
    api.put<MenuItemDto>(`/menu/items/${id}`, data),
  deleteItem: (id: string) => api.delete(`/menu/items/${id}`),
  toggleOnline: (id: string) => api.post(`/menu/items/${id}/toggle-online`),
};

// Inventory
export const inventoryApi = {
  getStock: () => api.get<StockItemDto[]>('/inventory/stock'),
  getLowStock: () => api.get<StockItemDto[]>('/inventory/stock/low'),
  createStock: (data: CreateStockItemRequest) => api.post<StockItemDto>('/inventory/stock', data),
  getSuppliers: () => api.get<SupplierDto[]>('/inventory/suppliers'),
  createSupplier: (data: CreateSupplierRequest) =>
    api.post<SupplierDto>('/inventory/suppliers', data),
  createPO: (data: CreatePurchaseOrderRequest) =>
    api.post<PurchaseOrderDto>('/inventory/purchase-orders', data),
  getPO: (id: string) => api.get<PurchaseOrderDto>(`/inventory/purchase-orders/${id}`),
};

// CRM
export const customerApi = {
  search: (q: string) => api.get<CustomerDto[]>(`/customers/search?q=${q}`),
  get: (id: string) => api.get<CustomerDetailDto>(`/customers/${id}`),
  create: (data: CreateCustomerRequest) => api.post<CustomerDto>('/customers', data),
  adjustPoints: (id: string, data: AdjustPointsRequest) =>
    api.post(`/customers/${id}/adjust-points`, data),
};

// Kitchen
export const kitchenApi = {
  createKot: (orderId: string) => api.post<KotDto>(`/kitchen/kot/${orderId}`),
  getActive: () => api.get<KotDto[]>('/kitchen/active'),
  getByStation: (station: string) => api.get<KotDto[]>(`/kitchen/station/${station}`),
  updateStatus: (id: string, data: UpdateKotStatusRequest) =>
    api.put<KotDto>(`/kitchen/kot/${id}/status`, data),
};

// Online Orders
export const onlineOrderApi = {
  getByPlatform: (platform: string) =>
    api.get<OnlineOrderDto[]>(`/online-orders/platform/${platform}`),
  getByStatus: (status: string) => api.get<OnlineOrderDto[]>(`/online-orders/status/${status}`),
  updateStatus: (id: string, status: string) =>
    api.put<OnlineOrderDto>(`/online-orders/${id}/status`, { status }),
};

// Staff
export const staffApi = {
  getAll: () => api.get<StaffUserDto[]>('/staff'),
  get: (id: string) => api.get<StaffUserDto>(`/staff/${id}`),
  create: (data: CreateUserRequest) => api.post<StaffUserDto>('/staff', data),
  getAuditLogs: (userId?: string, take = 50) =>
    api.get<AuditLogDto[]>(`/staff/audit-logs?take=${take}${userId ? `&userId=${userId}` : ''}`),
};
