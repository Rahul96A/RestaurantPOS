import { Card, Text, Badge, Group, Stack, Title, Table, Progress } from '@mantine/core';
import { useQuery } from '@tanstack/react-query';
import { RiAlertLine } from 'react-icons/ri';
import { inventoryApi } from '../../api/endpoints';
import { CURRENCY_SYMBOL } from '../../shared/constants';

export function InventoryDashboard() {
  const { data: stock = [] } = useQuery({
    queryKey: ['stock'],
    queryFn: () => inventoryApi.getStock().then((r) => r.data),
  });

  const { data: lowStock = [] } = useQuery({
    queryKey: ['lowStock'],
    queryFn: () => inventoryApi.getLowStock().then((r) => r.data),
  });

  const { data: suppliers = [] } = useQuery({
    queryKey: ['suppliers'],
    queryFn: () => inventoryApi.getSuppliers().then((r) => r.data),
  });

  return (
    <Stack>
      <Title order={3}>Inventory Dashboard</Title>

      {/* Low Stock Alerts */}
      {lowStock.length > 0 && (
        <Card withBorder bg="red.0" radius="md">
          <Group mb="sm">
            <RiAlertLine color="red" size={20} />
            <Text fw={700} c="red">
              Low Stock Alerts ({lowStock.length})
            </Text>
          </Group>
          <Group>
            {lowStock.map((item) => (
              <Badge key={item.id} color="red" variant="light" size="lg">
                {item.name}: {item.currentStock} {item.unit}
              </Badge>
            ))}
          </Group>
        </Card>
      )}

      {/* Stock Table */}
      <Card withBorder radius="md">
        <Title order={5} mb="sm">
          Stock Levels
        </Title>
        <Table striped highlightOnHover>
          <Table.Thead>
            <Table.Tr>
              <Table.Th>Item</Table.Th>
              <Table.Th>SKU</Table.Th>
              <Table.Th>Stock</Table.Th>
              <Table.Th>Level</Table.Th>
              <Table.Th>Cost/Unit</Table.Th>
              <Table.Th>Supplier</Table.Th>
              <Table.Th>Status</Table.Th>
            </Table.Tr>
          </Table.Thead>
          <Table.Tbody>
            {stock.map((item) => {
              const pct =
                item.minimumStock > 0
                  ? Math.min((item.currentStock / (item.minimumStock * 3)) * 100, 100)
                  : 100;
              return (
                <Table.Tr key={item.id}>
                  <Table.Td fw={500}>{item.name}</Table.Td>
                  <Table.Td>{item.sku}</Table.Td>
                  <Table.Td>
                    {item.currentStock} {item.unit}
                  </Table.Td>
                  <Table.Td w={150}>
                    <Progress
                      value={pct}
                      color={pct < 30 ? 'red' : pct < 60 ? 'yellow' : 'green'}
                      size="sm"
                    />
                  </Table.Td>
                  <Table.Td>
                    {CURRENCY_SYMBOL}
                    {item.costPerUnit}/{item.unit}
                  </Table.Td>
                  <Table.Td>{item.supplierName || '-'}</Table.Td>
                  <Table.Td>
                    <Badge color={item.isLowStock ? 'red' : 'green'} size="sm">
                      {item.isLowStock ? 'Low' : 'OK'}
                    </Badge>
                  </Table.Td>
                </Table.Tr>
              );
            })}
          </Table.Tbody>
        </Table>
      </Card>

      {/* Suppliers */}
      <Card withBorder radius="md">
        <Title order={5} mb="sm">
          Suppliers ({suppliers.length})
        </Title>
        <Table>
          <Table.Thead>
            <Table.Tr>
              <Table.Th>Name</Table.Th>
              <Table.Th>Contact</Table.Th>
              <Table.Th>Email</Table.Th>
              <Table.Th>Phone</Table.Th>
              <Table.Th>GST</Table.Th>
            </Table.Tr>
          </Table.Thead>
          <Table.Tbody>
            {suppliers.map((s) => (
              <Table.Tr key={s.id}>
                <Table.Td fw={500}>{s.name}</Table.Td>
                <Table.Td>{s.contactPerson}</Table.Td>
                <Table.Td>{s.email}</Table.Td>
                <Table.Td>{s.phone}</Table.Td>
                <Table.Td>{s.gstNumber || '-'}</Table.Td>
              </Table.Tr>
            ))}
          </Table.Tbody>
        </Table>
      </Card>
    </Stack>
  );
}
