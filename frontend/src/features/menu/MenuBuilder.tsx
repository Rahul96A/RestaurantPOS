import { useState } from 'react';
import {
  Grid,
  Card,
  Text,
  Badge,
  Button,
  Group,
  Stack,
  Title,
  ActionIcon,
  Modal,
  TextInput,
  NumberInput,
  Select,
  Checkbox,
} from '@mantine/core';
import { useForm } from '@mantine/form';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { RiAddLine, RiDeleteBinLine, RiEyeLine, RiEyeOffLine } from 'react-icons/ri';
import { menuApi } from '../../api/endpoints';
import { CURRENCY_SYMBOL } from '../../shared/constants';

export function MenuBuilder() {
  const queryClient = useQueryClient();
  const [addItemOpen, setAddItemOpen] = useState(false);

  const { data: menu = [] } = useQuery({
    queryKey: ['fullMenu'],
    queryFn: () => menuApi.getFullMenu().then((r) => r.data),
  });

  const toggleOnline = useMutation({
    mutationFn: (id: string) => menuApi.toggleOnline(id),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['fullMenu'] }),
  });

  const deleteItem = useMutation({
    mutationFn: (id: string) => menuApi.deleteItem(id),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['fullMenu'] }),
  });

  const form = useForm({
    initialValues: {
      name: '',
      sku: '',
      price: 0,
      categoryId: '',
      isVeg: true,
      kitchenStation: '',
      preparationTimeMinutes: 15,
      taxType: 'GST',
      taxRate: 5,
      isOnlineVisible: true,
      sortOrder: 0,
    },
  });

  const createItem = useMutation({
    mutationFn: () =>
      menuApi.createItem({
        ...form.values,
        modifierGroupIds: [],
      }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['fullMenu'] });
      setAddItemOpen(false);
      form.reset();
    },
  });

  return (
    <Stack>
      <Group justify="space-between">
        <Title order={3}>Menu Builder</Title>
        <Button leftSection={<RiAddLine />} onClick={() => setAddItemOpen(true)}>
          Add Item
        </Button>
      </Group>

      {menu.map((category) => (
        <Card key={category.id} withBorder radius="md">
          <Group justify="space-between" mb="sm">
            <Group>
              <Title order={5}>{category.name}</Title>
              <Badge>{category.items.length} items</Badge>
            </Group>
          </Group>

          <Grid gutter="xs">
            {category.items.map((item) => (
              <Grid.Col span={3} key={item.id}>
                <Card withBorder padding="sm" radius="sm">
                  <Group justify="space-between" mb={4}>
                    <Text fw={500} size="sm" lineClamp={1}>
                      {item.name}
                    </Text>
                    <Badge color={item.isVeg ? 'green' : 'red'} size="xs" variant="dot">
                      {item.isVeg ? 'V' : 'NV'}
                    </Badge>
                  </Group>

                  <Text size="sm" c="blue" fw={600}>
                    {CURRENCY_SYMBOL}
                    {item.price}
                  </Text>
                  <Text size="xs" c="dimmed">
                    SKU: {item.sku}
                  </Text>

                  <Group mt="xs" gap={4}>
                    <ActionIcon
                      size="sm"
                      variant="subtle"
                      color={item.isOnlineVisible ? 'green' : 'gray'}
                      onClick={() => toggleOnline.mutate(item.id)}
                      title={item.isOnlineVisible ? 'Online' : 'Offline'}
                    >
                      {item.isOnlineVisible ? <RiEyeLine size={14} /> : <RiEyeOffLine size={14} />}
                    </ActionIcon>
                    <ActionIcon
                      size="sm"
                      variant="subtle"
                      color="red"
                      onClick={() => deleteItem.mutate(item.id)}
                    >
                      <RiDeleteBinLine size={14} />
                    </ActionIcon>
                    <Badge size="xs" color={item.isAvailable ? 'green' : 'red'} variant="light">
                      {item.isAvailable ? 'In Stock' : 'Out'}
                    </Badge>
                  </Group>
                </Card>
              </Grid.Col>
            ))}
          </Grid>
        </Card>
      ))}

      <Modal
        opened={addItemOpen}
        onClose={() => setAddItemOpen(false)}
        title="Add Menu Item"
        size="lg"
      >
        <form onSubmit={form.onSubmit(() => createItem.mutate())}>
          <Stack>
            <Select
              label="Category"
              data={menu.map((c) => ({ value: c.id, label: c.name }))}
              {...form.getInputProps('categoryId')}
              required
            />
            <TextInput label="Name" {...form.getInputProps('name')} required />
            <TextInput label="SKU" {...form.getInputProps('sku')} required />
            <NumberInput
              label="Price"
              prefix={CURRENCY_SYMBOL}
              {...form.getInputProps('price')}
              required
            />
            <Group>
              <Checkbox label="Vegetarian" {...form.getInputProps('isVeg', { type: 'checkbox' })} />
              <Checkbox
                label="Show Online"
                {...form.getInputProps('isOnlineVisible', { type: 'checkbox' })}
              />
            </Group>
            <TextInput label="Kitchen Station" {...form.getInputProps('kitchenStation')} />
            <NumberInput
              label="Prep Time (min)"
              {...form.getInputProps('preparationTimeMinutes')}
            />
            <Button type="submit" loading={createItem.isPending}>
              Create Item
            </Button>
          </Stack>
        </form>
      </Modal>
    </Stack>
  );
}
