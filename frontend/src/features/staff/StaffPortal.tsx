import { useState } from 'react';
import {
  Card,
  Badge,
  Group,
  Stack,
  Title,
  Table,
  Button,
  Modal,
  TextInput,
  Select,
  PasswordInput,
} from '@mantine/core';
import { useForm } from '@mantine/form';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { RiUserAddLine } from 'react-icons/ri';
import { staffApi } from '../../api/endpoints';
import { ROLE_LABELS } from '../../shared/constants';

export function StaffPortal() {
  const queryClient = useQueryClient();
  const [addOpen, setAddOpen] = useState(false);

  const { data: users = [] } = useQuery({
    queryKey: ['staff'],
    queryFn: () => staffApi.getAll().then((r) => r.data),
  });

  const { data: logs = [] } = useQuery({
    queryKey: ['auditLogs'],
    queryFn: () => staffApi.getAuditLogs(undefined, 30).then((r) => r.data),
  });

  const form = useForm({
    initialValues: {
      username: '',
      fullName: '',
      email: '',
      phone: '',
      password: '',
      role: 'Cashier' as const,
    },
    validate: {
      username: (v) => (v.length < 3 ? 'Min 3 characters' : null),
      email: (v) => (/^\S+@\S+$/.test(v) ? null : 'Invalid email'),
      password: (v) => (v.length < 6 ? 'Min 6 characters' : null),
    },
  });

  const createUser = useMutation({
    mutationFn: () => staffApi.create(form.values),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['staff'] });
      setAddOpen(false);
      form.reset();
    },
  });

  return (
    <Stack>
      <Group justify="space-between">
        <Title order={3}>Staff Portal</Title>
        <Button leftSection={<RiUserAddLine />} onClick={() => setAddOpen(true)}>
          Add Staff
        </Button>
      </Group>

      <Card withBorder radius="md">
        <Title order={5} mb="sm">
          Team Members
        </Title>
        <Table striped>
          <Table.Thead>
            <Table.Tr>
              <Table.Th>Name</Table.Th>
              <Table.Th>Username</Table.Th>
              <Table.Th>Email</Table.Th>
              <Table.Th>Role</Table.Th>
              <Table.Th>Status</Table.Th>
              <Table.Th>Last Login</Table.Th>
            </Table.Tr>
          </Table.Thead>
          <Table.Tbody>
            {users.map((user) => (
              <Table.Tr key={user.id}>
                <Table.Td fw={500}>{user.fullName}</Table.Td>
                <Table.Td>{user.username}</Table.Td>
                <Table.Td>{user.email}</Table.Td>
                <Table.Td>
                  <Badge>{ROLE_LABELS[user.role] || user.role}</Badge>
                </Table.Td>
                <Table.Td>
                  <Badge color={user.isActive ? 'green' : 'red'} size="sm">
                    {user.isActive ? 'Active' : 'Inactive'}
                  </Badge>
                </Table.Td>
                <Table.Td>
                  {user.lastLoginAt ? new Date(user.lastLoginAt).toLocaleString() : 'Never'}
                </Table.Td>
              </Table.Tr>
            ))}
          </Table.Tbody>
        </Table>
      </Card>

      <Card withBorder radius="md">
        <Title order={5} mb="sm">
          Activity Log
        </Title>
        <Table striped>
          <Table.Thead>
            <Table.Tr>
              <Table.Th>User</Table.Th>
              <Table.Th>Action</Table.Th>
              <Table.Th>Entity</Table.Th>
              <Table.Th>Time</Table.Th>
              <Table.Th>IP</Table.Th>
            </Table.Tr>
          </Table.Thead>
          <Table.Tbody>
            {logs.map((log) => (
              <Table.Tr key={log.id}>
                <Table.Td>{log.userName}</Table.Td>
                <Table.Td>{log.action}</Table.Td>
                <Table.Td>{log.entityType}</Table.Td>
                <Table.Td>{new Date(log.createdAt).toLocaleString()}</Table.Td>
                <Table.Td>{log.ipAddress || '-'}</Table.Td>
              </Table.Tr>
            ))}
          </Table.Tbody>
        </Table>
      </Card>

      <Modal opened={addOpen} onClose={() => setAddOpen(false)} title="Add Staff">
        <form onSubmit={form.onSubmit(() => createUser.mutate())}>
          <Stack>
            <TextInput label="Username" {...form.getInputProps('username')} required />
            <TextInput label="Full Name" {...form.getInputProps('fullName')} required />
            <TextInput label="Email" {...form.getInputProps('email')} required />
            <TextInput label="Phone" {...form.getInputProps('phone')} />
            <PasswordInput label="Password" {...form.getInputProps('password')} required />
            <Select
              label="Role"
              data={Object.entries(ROLE_LABELS).map(([v, l]) => ({ value: v, label: l }))}
              {...form.getInputProps('role')}
            />
            <Button type="submit" loading={createUser.isPending}>
              Create User
            </Button>
          </Stack>
        </form>
      </Modal>
    </Stack>
  );
}
