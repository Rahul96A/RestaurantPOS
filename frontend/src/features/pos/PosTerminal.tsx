import { useState } from 'react';
import {
  Grid,
  Card,
  Text,
  Group,
  Badge,
  Button,
  Stack,
  Title,
  ActionIcon,
  Select,
  TextInput,
  Divider,
  Paper,
  ScrollArea,
} from '@mantine/core';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { RiAddLine, RiSubtractLine, RiDeleteBinLine } from 'react-icons/ri';
import { menuApi, orderApi } from '../../api/endpoints';
import { useAuth } from '../../hooks/useAuth';
import { CURRENCY_SYMBOL, ORDER_TYPES } from '../../shared/constants';
import type { MenuItemDto, CreateOrderItemRequest } from '../../entities/types';

interface CartItem extends CreateOrderItemRequest {
  name: string;
  unitPrice: number;
}

export function PosTerminal() {
  const { terminalId } = useAuth();
  const queryClient = useQueryClient();
  const [cart, setCart] = useState<CartItem[]>([]);
  const [orderType, setOrderType] = useState('DineIn');
  const [tableNumber, setTableNumber] = useState('');
  const [selectedCategory, setSelectedCategory] = useState<string | null>(null);

  const { data: menu } = useQuery({
    queryKey: ['fullMenu'],
    queryFn: () => menuApi.getFullMenu().then((r) => r.data),
  });

  const createOrder = useMutation({
    mutationFn: (items: CartItem[]) =>
      orderApi.create({
        terminalId,
        orderType,
        tableNumber: tableNumber || undefined,
        items: items.map(({ name: _name, unitPrice: _unitPrice, ...rest }) => rest),
      }),
    onSuccess: () => {
      setCart([]);
      queryClient.invalidateQueries({ queryKey: ['orders'] });
    },
  });

  const addToCart = (item: MenuItemDto) => {
    setCart((prev) => {
      const existing = prev.find((c) => c.menuItemId === item.id);
      if (existing) {
        return prev.map((c) => (c.menuItemId === item.id ? { ...c, quantity: c.quantity + 1 } : c));
      }
      return [
        ...prev,
        {
          menuItemId: item.id,
          name: item.name,
          unitPrice: item.price,
          quantity: 1,
          discountValue: 0,
          modifierTotal: 0,
        },
      ];
    });
  };

  const updateQty = (menuItemId: string, delta: number) => {
    setCart((prev) =>
      prev
        .map((c) =>
          c.menuItemId === menuItemId ? { ...c, quantity: Math.max(0, c.quantity + delta) } : c,
        )
        .filter((c) => c.quantity > 0),
    );
  };

  const removeFromCart = (menuItemId: string) => {
    setCart((prev) => prev.filter((c) => c.menuItemId !== menuItemId));
  };

  const subTotal = cart.reduce((sum, item) => sum + item.unitPrice * item.quantity, 0);
  const taxAmount = subTotal * 0.05;
  const grandTotal = subTotal + taxAmount;

  const categories = menu || [];
  const activeCategory = selectedCategory
    ? categories.find((c) => c.id === selectedCategory)
    : categories[0];

  return (
    <Grid gutter="md">
      {/* Menu Panel */}
      <Grid.Col span={7}>
        <Stack gap="sm">
          <Group>
            {categories.map((cat) => (
              <Button
                key={cat.id}
                variant={activeCategory?.id === cat.id ? 'filled' : 'outline'}
                size="sm"
                onClick={() => setSelectedCategory(cat.id)}
              >
                {cat.name}
              </Button>
            ))}
          </Group>

          <ScrollArea h="calc(100vh - 200px)">
            <Grid gutter="xs">
              {activeCategory?.items
                ?.filter((item) => item.isAvailable)
                .map((item) => (
                  <Grid.Col span={4} key={item.id}>
                    <Card
                      shadow="xs"
                      padding="sm"
                      radius="md"
                      withBorder
                      style={{ cursor: 'pointer' }}
                      onClick={() => addToCart(item)}
                    >
                      <Group justify="space-between" mb={4}>
                        <Text fw={500} size="sm" lineClamp={1}>
                          {item.name}
                        </Text>
                        <Badge color={item.isVeg ? 'green' : 'red'} size="xs" variant="dot">
                          {item.isVeg ? 'VEG' : 'NON'}
                        </Badge>
                      </Group>
                      <Text fw={700} size="sm" c="blue">
                        {CURRENCY_SYMBOL}
                        {item.price}
                      </Text>
                    </Card>
                  </Grid.Col>
                ))}
            </Grid>
          </ScrollArea>
        </Stack>
      </Grid.Col>

      {/* Cart Panel */}
      <Grid.Col span={5}>
        <Paper withBorder p="md" radius="md">
          <Title order={4} mb="sm">
            Current Order
          </Title>

          <Group mb="sm">
            <Select
              size="xs"
              data={ORDER_TYPES.map((t) => t)}
              value={orderType}
              onChange={(v) => v && setOrderType(v)}
              style={{ flex: 1 }}
            />
            <TextInput
              size="xs"
              placeholder="Table #"
              value={tableNumber}
              onChange={(e) => setTableNumber(e.target.value)}
              style={{ width: 80 }}
            />
          </Group>

          <ScrollArea h="calc(100vh - 420px)">
            <Stack gap="xs">
              {cart.map((item) => (
                <Group key={item.menuItemId} justify="space-between">
                  <div style={{ flex: 1 }}>
                    <Text size="sm" fw={500}>
                      {item.name}
                    </Text>
                    <Text size="xs" c="dimmed">
                      {CURRENCY_SYMBOL}
                      {item.unitPrice} x {item.quantity}
                    </Text>
                  </div>
                  <Group gap={4}>
                    <ActionIcon
                      size="sm"
                      variant="outline"
                      onClick={() => updateQty(item.menuItemId, -1)}
                    >
                      <RiSubtractLine size={12} />
                    </ActionIcon>
                    <Text size="sm" fw={500} w={24} ta="center">
                      {item.quantity}
                    </Text>
                    <ActionIcon
                      size="sm"
                      variant="outline"
                      onClick={() => updateQty(item.menuItemId, 1)}
                    >
                      <RiAddLine size={12} />
                    </ActionIcon>
                    <ActionIcon
                      size="sm"
                      color="red"
                      variant="subtle"
                      onClick={() => removeFromCart(item.menuItemId)}
                    >
                      <RiDeleteBinLine size={12} />
                    </ActionIcon>
                  </Group>
                  <Text size="sm" fw={600} w={70} ta="right">
                    {CURRENCY_SYMBOL}
                    {(item.unitPrice * item.quantity).toFixed(2)}
                  </Text>
                </Group>
              ))}
            </Stack>
          </ScrollArea>

          <Divider my="sm" />

          <Stack gap={4}>
            <Group justify="space-between">
              <Text size="sm">Subtotal</Text>
              <Text size="sm">
                {CURRENCY_SYMBOL}
                {subTotal.toFixed(2)}
              </Text>
            </Group>
            <Group justify="space-between">
              <Text size="sm">Tax (5% GST)</Text>
              <Text size="sm">
                {CURRENCY_SYMBOL}
                {taxAmount.toFixed(2)}
              </Text>
            </Group>
            <Divider />
            <Group justify="space-between">
              <Text fw={700}>Grand Total</Text>
              <Text fw={700} size="lg" c="blue">
                {CURRENCY_SYMBOL}
                {grandTotal.toFixed(2)}
              </Text>
            </Group>
          </Stack>

          <Group mt="md" grow>
            <Button variant="outline" onClick={() => setCart([])} disabled={cart.length === 0}>
              Clear
            </Button>
            <Button
              onClick={() => createOrder.mutate(cart)}
              loading={createOrder.isPending}
              disabled={cart.length === 0}
            >
              Place Order
            </Button>
          </Group>
        </Paper>
      </Grid.Col>
    </Grid>
  );
}
