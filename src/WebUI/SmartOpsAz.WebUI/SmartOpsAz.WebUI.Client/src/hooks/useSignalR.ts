import { useEffect } from 'react';
import { signalrService } from '../services/signalrService';

export const useSignalR = () => {
  useEffect(() => {
    const connect = async () => {
      try {
        await signalrService.connect();
      } catch (error) {
        console.error('Failed to connect to SignalR:', error);
      }
    };

    connect();

    return () => {
      signalrService.disconnect().catch(console.error);
    };
  }, []);

  return { signalrService };
};