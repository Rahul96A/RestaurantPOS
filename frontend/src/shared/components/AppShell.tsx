import { useState } from 'react';
import {
  AppShell as MantineAppShell,
  NavLink,
  Group,
  Title,
  Text,
  Menu,
  UnstyledButton,
  Avatar,
  Badge,
} from '@mantine/core';
import {
  RiDashboardLine,
  RiShoppingCartLine,
  RiMenuLine,
  RiStackLine,
  RiUserHeartLine,
  RiFireLine,
  RiGlobalLine,
  RiTeamLine,
  RiLogoutBoxLine,
} from 'react-icons/ri';
import { useAuth } from '../../hooks/useAuth';
import { ROLE_LABELS } from '../constants';

const NAV_ITEMS = [
  {
    label: 'POS Terminal',
    icon: RiShoppingCartLine,
    path: '/',
    roles: ['Admin', 'Manager', 'Cashier'],
  },
  { label: 'Menu Builder', icon: RiMenuLine, path: '/menu', roles: ['Admin', 'Manager'] },
  { label: 'Inventory', icon: RiStackLine, path: '/inventory', roles: ['Admin', 'Manager'] },
  {
    label: 'Customers',
    icon: RiUserHeartLine,
    path: '/customers',
    roles: ['Admin', 'Manager', 'Cashier'],
  },
  { label: 'Kitchen', icon: RiFireLine, path: '/kitchen', roles: ['Admin', 'Manager', 'Kitchen'] },
  {
    label: 'Online Orders',
    icon: RiGlobalLine,
    path: '/online-orders',
    roles: ['Admin', 'Manager'],
  },
  { label: 'Staff', icon: RiTeamLine, path: '/staff', roles: ['Admin'] },
];

interface AppShellProps {
  children: React.ReactNode;
  activePath: string;
  onNavigate: (path: string) => void;
}

export function AppShell({ children, activePath, onNavigate }: AppShellProps) {
  const { user, logout, terminalId } = useAuth();
  const [navOpened, setNavOpened] = useState(true);

  const filteredNav = NAV_ITEMS.filter((item) => user && item.roles.includes(user.role));

  return (
    <MantineAppShell
      header={{ height: 60 }}
      navbar={{ width: 240, breakpoint: 'sm', collapsed: { mobile: !navOpened } }}
      padding="md"
    >
      <MantineAppShell.Header>
        <Group h="100%" px="md" justify="space-between">
          <Group>
            <UnstyledButton onClick={() => setNavOpened(!navOpened)}>
              <RiDashboardLine size={24} />
            </UnstyledButton>
            <Title order={3}>RestaurantPOS</Title>
            <Badge variant="outline" size="sm">
              {terminalId}
            </Badge>
          </Group>
          <Menu shadow="md" width={200}>
            <Menu.Target>
              <UnstyledButton>
                <Group gap="xs">
                  <Avatar radius="xl" size="sm" color="blue">
                    {user?.fullName?.charAt(0)}
                  </Avatar>
                  <div>
                    <Text size="sm" fw={500}>
                      {user?.fullName}
                    </Text>
                    <Text size="xs" c="dimmed">
                      {user?.role && ROLE_LABELS[user.role]}
                    </Text>
                  </div>
                </Group>
              </UnstyledButton>
            </Menu.Target>
            <Menu.Dropdown>
              <Menu.Item leftSection={<RiLogoutBoxLine />} onClick={logout} color="red">
                Logout
              </Menu.Item>
            </Menu.Dropdown>
          </Menu>
        </Group>
      </MantineAppShell.Header>

      <MantineAppShell.Navbar p="xs">
        {filteredNav.map((item) => (
          <NavLink
            key={item.path}
            label={item.label}
            leftSection={<item.icon size={18} />}
            active={activePath === item.path}
            onClick={() => onNavigate(item.path)}
            variant="filled"
          />
        ))}
      </MantineAppShell.Navbar>

      <MantineAppShell.Main>{children}</MantineAppShell.Main>
    </MantineAppShell>
  );
}
