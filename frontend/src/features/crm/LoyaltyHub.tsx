import { useState } from 'react';
import {
  Card,
  Text,
  Badge,
  Group,
  Stack,
  Title,
  TextInput,
  Table,
  Button,
  Modal,
  NumberInput,
  Textarea,
} from '@mantine/core';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { RiSearchLine } from 'react-icons/ri';
import { customerApi } from '../../api/endpoints';
import { CURRENCY_SYMBOL, LOYALTY_TIER_COLORS } from '../../shared/constants';

export function LoyaltyHub() {
  const queryClient = useQueryClient();
  const [searchQuery, setSearchQuery] = useState('');
  const [selectedCustomer, setSelectedCustomer] = useState<string | null>(null);
  const [adjustOpen, setAdjustOpen] = useState(false);
  const [adjustPoints, setAdjustPoints] = useState(0);
  const [adjustReason, setAdjustReason] = useState('');

  const { data: customers = [] } = useQuery({
    queryKey: ['customers', searchQuery],
    queryFn: () => customerApi.search(searchQuery).then((r) => r.data),
    enabled: searchQuery.length >= 2,
  });

  const { data: customerDetail } = useQuery({
    queryKey: ['customer', selectedCustomer],
    queryFn: () => customerApi.get(selectedCustomer!).then((r) => r.data),
    enabled: !!selectedCustomer,
  });

  const adjust = useMutation({
    mutationFn: () =>
      customerApi.adjustPoints(selectedCustomer!, {
        points: adjustPoints,
        reason: adjustReason,
      }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['customer', selectedCustomer] });
      setAdjustOpen(false);
      setAdjustPoints(0);
      setAdjustReason('');
    },
  });

  return (
    <Stack>
      <Group justify="space-between">
        <Title order={3}>Loyalty Hub</Title>
      </Group>

      <TextInput
        placeholder="Search by name, phone, or email..."
        leftSection={<RiSearchLine />}
        value={searchQuery}
        onChange={(e) => setSearchQuery(e.target.value)}
        size="md"
      />

      <Grid columns={12}>
        {/* Search Results / Customer List */}
        <Grid.Col span={selectedCustomer ? 5 : 12}>
          <Table striped highlightOnHover>
            <Table.Thead>
              <Table.Tr>
                <Table.Th>Name</Table.Th>
                <Table.Th>Phone</Table.Th>
                <Table.Th>Tier</Table.Th>
                <Table.Th>Points</Table.Th>
                <Table.Th>Spent</Table.Th>
              </Table.Tr>
            </Table.Thead>
            <Table.Tbody>
              {customers.map((c) => (
                <Table.Tr
                  key={c.id}
                  onClick={() => setSelectedCustomer(c.id)}
                  style={{ cursor: 'pointer' }}
                  bg={selectedCustomer === c.id ? 'blue.0' : undefined}
                >
                  <Table.Td fw={500}>{c.name}</Table.Td>
                  <Table.Td>{c.phone}</Table.Td>
                  <Table.Td>
                    <Badge color={LOYALTY_TIER_COLORS[c.tier]} size="sm">
                      {c.tier}
                    </Badge>
                  </Table.Td>
                  <Table.Td>{c.loyaltyPoints}</Table.Td>
                  <Table.Td>
                    {CURRENCY_SYMBOL}
                    {c.totalSpent.toLocaleString()}
                  </Table.Td>
                </Table.Tr>
              ))}
            </Table.Tbody>
          </Table>
        </Grid.Col>

        {/* Customer Detail */}
        {customerDetail && (
          <Grid.Col span={7}>
            <Card withBorder radius="md">
              <Group justify="space-between" mb="md">
                <div>
                  <Title order={4}>{customerDetail.name}</Title>
                  <Text c="dimmed">{customerDetail.phone}</Text>
                </div>
                <Badge color={LOYALTY_TIER_COLORS[customerDetail.tier]} size="xl">
                  {customerDetail.tier}
                </Badge>
              </Group>

              <Group grow mb="md">
                <Card withBorder p="xs" radius="sm" ta="center">
                  <Text size="xl" fw={700} c="blue">
                    {customerDetail.loyaltyPoints}
                  </Text>
                  <Text size="xs" c="dimmed">
                    Points
                  </Text>
                </Card>
                <Card withBorder p="xs" radius="sm" ta="center">
                  <Text size="xl" fw={700}>
                    {CURRENCY_SYMBOL}
                    {customerDetail.totalSpent.toLocaleString()}
                  </Text>
                  <Text size="xs" c="dimmed">
                    Total Spent
                  </Text>
                </Card>
                <Card withBorder p="xs" radius="sm" ta="center">
                  <Text size="xl" fw={700}>
                    {customerDetail.visitCount}
                  </Text>
                  <Text size="xs" c="dimmed">
                    Visits
                  </Text>
                </Card>
              </Group>

              <Button variant="outline" size="xs" mb="md" onClick={() => setAdjustOpen(true)}>
                Adjust Points
              </Button>

              <Title order={6} mb="xs">
                Recent Transactions
              </Title>
              <Table>
                <Table.Thead>
                  <Table.Tr>
                    <Table.Th>Type</Table.Th>
                    <Table.Th>Points</Table.Th>
                    <Table.Th>Balance</Table.Th>
                    <Table.Th>Reason</Table.Th>
                    <Table.Th>Date</Table.Th>
                  </Table.Tr>
                </Table.Thead>
                <Table.Tbody>
                  {customerDetail.recentTransactions?.map((t) => (
                    <Table.Tr key={t.id}>
                      <Table.Td>
                        <Badge
                          color={
                            t.transactionType === 'Earn'
                              ? 'green'
                              : t.transactionType === 'Redeem'
                                ? 'red'
                                : 'blue'
                          }
                          size="sm"
                        >
                          {t.transactionType}
                        </Badge>
                      </Table.Td>
                      <Table.Td c={t.points > 0 ? 'green' : 'red'} fw={500}>
                        {t.points > 0 ? '+' : ''}
                        {t.points}
                      </Table.Td>
                      <Table.Td>{t.balanceAfter}</Table.Td>
                      <Table.Td>{t.reason || '-'}</Table.Td>
                      <Table.Td>{new Date(t.createdAt).toLocaleDateString()}</Table.Td>
                    </Table.Tr>
                  ))}
                </Table.Tbody>
              </Table>
            </Card>
          </Grid.Col>
        )}
      </Grid>

      <Modal opened={adjustOpen} onClose={() => setAdjustOpen(false)} title="Adjust Points">
        <Stack>
          <NumberInput
            label="Points (negative to deduct)"
            value={adjustPoints}
            onChange={(v) => setAdjustPoints(Number(v) || 0)}
          />
          <Textarea
            label="Reason"
            value={adjustReason}
            onChange={(e) => setAdjustReason(e.target.value)}
            required
          />
          <Button onClick={() => adjust.mutate()} loading={adjust.isPending}>
            Apply
          </Button>
        </Stack>
      </Modal>
    </Stack>
  );
}

function Grid({ columns, children }: { columns: number; children: React.ReactNode }) {
  return (
    <div style={{ display: 'grid', gridTemplateColumns: `repeat(${columns}, 1fr)`, gap: 16 }}>
      {children}
    </div>
  );
}

Grid.Col = function Col({ span, children }: { span: number; children: React.ReactNode }) {
  return <div style={{ gridColumn: `span ${span}` }}>{children}</div>;
};
