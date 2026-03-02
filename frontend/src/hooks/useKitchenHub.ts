import { useEffect, useRef, useState, useCallback } from 'react';
import * as signalR from '@microsoft/signalr';
import type { KotDto } from '../entities/types';

const API_BASE = import.meta.env.VITE_API_URL || 'http://localhost:5000';

export function useKitchenHub() {
  const connectionRef = useRef<signalR.HubConnection | null>(null);
  const [connected, setConnected] = useState(false);
  const [latestKot, setLatestKot] = useState<KotDto | null>(null);

  useEffect(() => {
    const token = localStorage.getItem('accessToken');
    if (!token) return;

    const connection = new signalR.HubConnectionBuilder()
      .withUrl(`${API_BASE}/hubs/kitchen`, {
        accessTokenFactory: () => token,
      })
      .withAutomaticReconnect()
      .build();

    connection.on('NewKot', (kot: KotDto) => setLatestKot(kot));
    connection.on('KotUpdated', (kot: KotDto) => setLatestKot(kot));
    connection.on('KotItemUpdated', (kot: KotDto) => setLatestKot(kot));

    connection
      .start()
      .then(() => setConnected(true))
      .catch(console.error);

    connectionRef.current = connection;

    return () => {
      connection.stop();
    };
  }, []);

  const joinStation = useCallback((station: string) => {
    connectionRef.current?.invoke('JoinStation', station);
  }, []);

  return { connected, latestKot, joinStation };
}
