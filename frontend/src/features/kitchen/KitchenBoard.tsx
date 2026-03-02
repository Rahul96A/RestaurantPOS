import { useEffect, useState } from 'react';
import { Grid, Card, Text, Badge, Button, Group, Stack, Title, ScrollArea } from '@mantine/core';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { kitchenApi } from '../../api/endpoints';
import { useKitchenHub } from '../../hooks/useKitchenHub';
import { KOT_STATUS_COLORS } from '../../shared/constants';
import type { KotDto, KotStatus } from '../../entities/types';

export function KitchenBoard() {
  const queryClient = useQueryClient();
  const { latestKot } = useKitchenHub();

  const { data: kots = [] } = useQuery({
    queryKey: ['activeKots'],
    queryFn: () => kitchenApi.getActive().then((r) => r.data),
    refetchInterval: 30000,
  });

  useEffect(() => {
    if (latestKot) {
      queryClient.invalidateQueries({ queryKey: ['activeKots'] });
    }
  }, [latestKot, queryClient]);

  const updateStatus = useMutation({
    mutationFn: ({ id, status }: { id: string; status: KotStatus }) =>
      kitchenApi.updateStatus(id, { status }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['activeKots'] }),
  });

  const getNextStatus = (current: KotStatus): KotStatus | null => {
    const flow: Record<string, KotStatus> = {
      Received: 'Preparing',
      Preparing: 'Ready',
      Ready: 'Served',
    };
    return flow[current] || null;
  };

  const columns: { status: KotStatus; label: string }[] = [
    { status: 'Received', label: 'New Orders' },
    { status: 'Preparing', label: 'Preparing' },
    { status: 'Ready', label: 'Ready to Serve' },
  ];

  const kotsByStatus = (status: KotStatus) => kots.filter((k) => k.status === status);

  return (
    <Stack>
      <Title order={3}>Kitchen Display</Title>
      <Grid gutter="md">
        {columns.map((col) => (
          <Grid.Col span={4} key={col.status}>
            <Card withBorder radius="md" bg="gray.0" mih={500}>
              <Group justify="space-between" mb="sm">
                <Text fw={700}>{col.label}</Text>
                <Badge color={KOT_STATUS_COLORS[col.status]} size="lg">
                  {kotsByStatus(col.status).length}
                </Badge>
              </Group>

              <ScrollArea h="calc(100vh - 240px)">
                <Stack gap="sm">
                  {kotsByStatus(col.status).map((kot) => (
                    <KotCard
                      key={kot.id}
                      kot={kot}
                      onAdvance={() => {
                        const next = getNextStatus(kot.status);
                        if (next) updateStatus.mutate({ id: kot.id, status: next });
                      }}
                    />
                  ))}
                </Stack>
              </ScrollArea>
            </Card>
          </Grid.Col>
        ))}
      </Grid>
    </Stack>
  );
}

function KotCard({ kot, onAdvance }: { kot: KotDto; onAdvance: () => void }) {
  const [elapsed, setElapsed] = useState(() =>
    Math.round((Date.now() - new Date(kot.createdAt).getTime()) / 60000),
  );

  useEffect(() => {
    const interval = setInterval(() => {
      setElapsed(Math.round((Date.now() - new Date(kot.createdAt).getTime()) / 60000));
    }, 60000);
    return () => clearInterval(interval);
  }, [kot.createdAt]);

  return (
    <Card withBorder shadow="xs" radius="sm" padding="sm">
      <Group justify="space-between" mb="xs">
        <Text fw={700} size="sm">
          {kot.kotNumber}
        </Text>
        <Badge color={elapsed > kot.estimatedMinutes ? 'red' : 'gray'} size="sm">
          {elapsed}m / {kot.estimatedMinutes}m
        </Badge>
      </Group>

      {kot.orderNumber && (
        <Text size="xs" c="dimmed" mb="xs">
          Order: {kot.orderNumber}
        </Text>
      )}

      <Stack gap={2} mb="xs">
        {kot.items.map((item) => (
          <Group key={item.id} justify="space-between">
            <Text size="sm">
              {item.quantity}x {item.itemName}
            </Text>
            {item.specialInstructions && (
              <Text size="xs" c="orange" fs="italic">
                {item.specialInstructions}
              </Text>
            )}
          </Group>
        ))}
      </Stack>

      <Button size="xs" fullWidth onClick={onAdvance}>
        {kot.status === 'Received'
          ? 'Start Preparing'
          : kot.status === 'Preparing'
            ? 'Mark Ready'
            : 'Mark Served'}
      </Button>
    </Card>
  );
}
