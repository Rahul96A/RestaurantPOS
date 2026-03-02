import { create } from 'zustand';
import type { UserDto } from '../entities/types';

interface AuthState {
  user: UserDto | null;
  accessToken: string | null;
  isAuthenticated: boolean;
  terminalId: string;
  login: (user: UserDto, accessToken: string, refreshToken: string) => void;
  logout: () => void;
  setTerminalId: (id: string) => void;
}

export const useAuth = create<AuthState>((set) => ({
  user: JSON.parse(localStorage.getItem('user') || 'null'),
  accessToken: localStorage.getItem('accessToken'),
  isAuthenticated: !!localStorage.getItem('accessToken'),
  terminalId: localStorage.getItem('terminalId') || 'T-001',

  login: (user, accessToken, refreshToken) => {
    localStorage.setItem('user', JSON.stringify(user));
    localStorage.setItem('accessToken', accessToken);
    localStorage.setItem('refreshToken', refreshToken);
    set({ user, accessToken, isAuthenticated: true });
  },

  logout: () => {
    localStorage.removeItem('user');
    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');
    set({ user: null, accessToken: null, isAuthenticated: false });
  },

  setTerminalId: (id) => {
    localStorage.setItem('terminalId', id);
    set({ terminalId: id });
  },
}));
