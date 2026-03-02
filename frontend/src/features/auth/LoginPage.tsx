import { useState } from 'react';
import {
  Container,
  Paper,
  Title,
  TextInput,
  PasswordInput,
  Button,
  Stack,
  Alert,
  Select,
  Center,
} from '@mantine/core';
import { useForm } from '@mantine/form';
import { authApi } from '../../api/endpoints';
import { useAuth } from '../../hooks/useAuth';

interface LoginPageProps {
  onSuccess: () => void;
}

export function LoginPage({ onSuccess }: LoginPageProps) {
  const { login, setTerminalId } = useAuth();
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  const form = useForm({
    initialValues: {
      username: '',
      password: '',
      terminalId: 'T-001',
    },
    validate: {
      username: (v) => (v.length < 1 ? 'Username is required' : null),
      password: (v) => (v.length < 1 ? 'Password is required' : null),
    },
  });

  const handleSubmit = async (values: typeof form.values) => {
    setError('');
    setLoading(true);
    try {
      const { data } = await authApi.login(values);
      setTerminalId(values.terminalId);
      login(data.user, data.accessToken, data.refreshToken);
      onSuccess();
    } catch (err: unknown) {
      const error = err as { response?: { data?: { message?: string } } };
      setError(error.response?.data?.message || 'Login failed');
    } finally {
      setLoading(false);
    }
  };

  return (
    <Center h="100vh" bg="gray.1">
      <Container size={420}>
        <Paper withBorder shadow="md" p={30} radius="md">
          <Title ta="center" order={2} mb="lg">
            RestaurantPOS
          </Title>

          {error && (
            <Alert color="red" mb="md">
              {error}
            </Alert>
          )}

          <form onSubmit={form.onSubmit(handleSubmit)}>
            <Stack>
              <TextInput label="Username" placeholder="admin" {...form.getInputProps('username')} />
              <PasswordInput
                label="Password"
                placeholder="Password"
                {...form.getInputProps('password')}
              />
              <Select
                label="Terminal"
                data={['T-001', 'T-002', 'T-003', 'T-004']}
                {...form.getInputProps('terminalId')}
              />
              <Button type="submit" fullWidth loading={loading}>
                Sign In
              </Button>
            </Stack>
          </form>
        </Paper>
      </Container>
    </Center>
  );
}
