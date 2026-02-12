import { createContext, useContext, useState, useEffect, useCallback, ReactNode } from 'react';
import { Notification, AuditLog } from '../types';

interface NotificationContextType {
  notifications: Notification[];
  unreadCount: number;
  addNotification: (notif: Omit<Notification, 'id' | 'timestamp'>) => void;
  clearNotifications: () => void;
  markAllRead: () => void;
  recentAuditLogs: AuditLog[];
}

const NotificationContext = createContext<NotificationContextType | undefined>(undefined);

export function NotificationProvider({ children }: { children: ReactNode }) {
  const [notifications, setNotifications] = useState<Notification[]>([]);
  const [unreadCount, setUnreadCount] = useState(0);
  const [recentAuditLogs, setRecentAuditLogs] = useState<AuditLog[]>([]);
  const [, setConnection] = useState<any>(null);

  const addNotification = useCallback((notif: Omit<Notification, 'id' | 'timestamp'>) => {
    const newNotification: Notification = {
      ...notif,
      id: Date.now().toString() + Math.random().toString(36).substr(2, 9),
      timestamp: new Date(),
    };
    setNotifications(prev => [newNotification, ...prev].slice(0, 50));
    setUnreadCount(prev => prev + 1);
  }, []);

  useEffect(() => {
    let hubConnection: any = null;

    const startConnection = async () => {
      try {
        const signalR = await import('@microsoft/signalr');
        const token = localStorage.getItem('token');
        
        hubConnection = new signalR.HubConnectionBuilder()
          .withUrl('http://localhost:5091/hubs/notifications', {
            accessTokenFactory: () => token || '',
          })
          .withAutomaticReconnect()
          .build();

        hubConnection.on('Notification', (data: any) => {
          addNotification({
            type: data.type || 'info',
            title: data.title || 'Notification',
            message: data.message || '',
          });
        });

        hubConnection.on('AuditLogCreated', (log: AuditLog) => {
          setRecentAuditLogs(prev => [log, ...prev].slice(0, 20));
        });

        await hubConnection.start();
        setConnection(hubConnection);
      } catch (err) {
        console.log('SignalR connection failed, will retry...', err);
        setTimeout(startConnection, 5000);
      }
    };

    const token = localStorage.getItem('token');
    if (token) {
      startConnection();
    }

    return () => {
      if (hubConnection) {
        hubConnection.stop();
      }
    };
  }, [addNotification]);

  const clearNotifications = () => {
    setNotifications([]);
    setUnreadCount(0);
  };

  const markAllRead = () => {
    setUnreadCount(0);
  };

  return (
    <NotificationContext.Provider value={{ notifications, unreadCount, addNotification, clearNotifications, markAllRead, recentAuditLogs }}>
      {children}
    </NotificationContext.Provider>
  );
}

export function useNotifications() {
  const context = useContext(NotificationContext);
  if (context === undefined) {
    throw new Error('useNotifications must be used within a NotificationProvider');
  }
  return context;
}
