import { useState } from 'react';
import { Card, Badge, Group, Stack, Title, Table, Select, Button } from '@mantine/core';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { onlineOrderApi } from '../../api/endpoints';
import { CURRENCY_SYMBOL } from '../../shared/constants';

const PLATFORM_COLORS: Record<string, string> = {
  Zomato: 'red',
  Swiggy: 'orange',
  Direct: 'blue',
  Other: 'gray',
};

const STATUS_COLORS: Record<string, string> = {
  Received: 'blue',
  Confirmed: 'cyan',
  Preparing: 'orange',
  ReadyForPickup: 'yellow',
  Dispatched: 'teal',
  Delivered: 'green',
  Cancelled: 'red',
  Rejected: 'red',
};

export function OnlineOrders() {
  const queryClient = useQueryClient();
  const [statusFilter, setStatusFilter] = useState<string>('Received');

  const { data: orders = [] } = useQuery({
    queryKey: ['onlineOrders', statusFilter],
    queryFn: () => onlineOrderApi.getByStatus(statusFilter).then((r) => r.data),
  });

  const updateStatus = useMutation({
    mutationFn: ({ id, status }: { id: string; status: string }) =>
      onlineOrderApi.updateStatus(id, status),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['onlineOrders'] }),
  });

  return (
    <Stack>
      <Group justify="space-between">
        <Title order={3}>Online Orders</Title>
        <Select
          value={statusFilter}
          onChange={(v) => v && setStatusFilter(v)}
          data={['Received', 'Confirmed', 'Preparing', 'Dispatched', 'Delivered']}
          w={200}
        />
      </Group>

      <Card withBorder radius="md">
        <Table striped highlightOnHover>
          <Table.Thead>
            <Table.Tr>
              <Table.Th>Order ID</Table.Th>
              <Table.Th>Platform</Table.Th>
              <Table.Th>Customer</Table.Th>
              <Table.Th>Phone</Table.Th>
              <Table.Th>Total</Table.Th>
              <Table.Th>Status</Table.Th>
              <Table.Th>Time</Table.Th>
              <Table.Th>Actions</Table.Th>
            </Table.Tr>
          </Table.Thead>
          <Table.Tbody>
            {orders.map((order) => (
              <Table.Tr key={order.id}>
                <Table.Td fw={500}>{order.externalOrderId}</Table.Td>
                <Table.Td>
                  <Badge color={PLATFORM_COLORS[order.platform]}>{order.platform}</Badge>
                </Table.Td>
                <Table.Td>{order.customerName}</Table.Td>
                <Table.Td>{order.customerPhone}</Table.Td>
                <Table.Td>
                  {CURRENCY_SYMBOL}
                  {order.orderTotal}
                </Table.Td>
                <Table.Td>
                  <Badge color={STATUS_COLORS[order.status]}>{order.status}</Badge>
                </Table.Td>
                <Table.Td>{new Date(order.createdAt).toLocaleTimeString()}</Table.Td>
                <Table.Td>
                  <Group gap={4}>
                    {order.status === 'Received' && (
                      <Button
                        size="xs"
                        color="green"
                        onClick={() =>
                          updateStatus.mutate({
                            id: order.id,
                            status: 'Confirmed',
                          })
                        }
                      >
                        Accept
                      </Button>
                    )}
                    {order.status === 'Confirmed' && (
                      <Button
                        size="xs"
                        onClick={() =>
                          updateStatus.mutate({
                            id: order.id,
                            status: 'Preparing',
                          })
                        }
                      >
                        Prepare
                      </Button>
                    )}
                    {order.status === 'Preparing' && (
                      <Button
                        size="xs"
                        onClick={() =>
                          updateStatus.mutate({
                            id: order.id,
                            status: 'Dispatched',
                          })
                        }
                      >
                        Dispatch
                      </Button>
                    )}
                  </Group>
                </Table.Td>
              </Table.Tr>
            ))}
          </Table.Tbody>
        </Table>
      </Card>
    </Stack>
  );
}
