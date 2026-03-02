import { useState } from 'react';
import { MantineProvider } from '@mantine/core';
import { Notifications } from '@mantine/notifications';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { useAuth } from './hooks/useAuth';
import { AppShell } from './shared/components/AppShell';
import { LoginPage } from './features/auth/LoginPage';
import { PosTerminal } from './features/pos/PosTerminal';
import { MenuBuilder } from './features/menu/MenuBuilder';
import { InventoryDashboard } from './features/inventory/InventoryDashboard';
import { LoyaltyHub } from './features/crm/LoyaltyHub';
import { KitchenBoard } from './features/kitchen/KitchenBoard';
import { OnlineOrders } from './features/online-orders/OnlineOrders';
import { StaffPortal } from './features/staff/StaffPortal';
import '@mantine/core/styles.css';
import '@mantine/notifications/styles.css';

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      staleTime: 30_000,
      retry: 1,
    },
  },
});

const ROUTES: Record<string, React.ComponentType> = {
  '/': PosTerminal,
  '/menu': MenuBuilder,
  '/inventory': InventoryDashboard,
  '/customers': LoyaltyHub,
  '/kitchen': KitchenBoard,
  '/online-orders': OnlineOrders,
  '/staff': StaffPortal,
};

export default function App() {
  const { isAuthenticated } = useAuth();
  const [currentPath, setCurrentPath] = useState('/');

  if (!isAuthenticated) {
    return (
      <MantineProvider>
        <QueryClientProvider client={queryClient}>
          <LoginPage onSuccess={() => setCurrentPath('/')} />
        </QueryClientProvider>
      </MantineProvider>
    );
  }

  const PageComponent = ROUTES[currentPath] || PosTerminal;

  return (
    <MantineProvider>
      <Notifications position="top-right" />
      <QueryClientProvider client={queryClient}>
        <AppShell activePath={currentPath} onNavigate={setCurrentPath}>
          <PageComponent />
        </AppShell>
      </QueryClientProvider>
    </MantineProvider>
  );
}
