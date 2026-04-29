import { writable } from 'svelte/store';

export type NotificationType = 'success' | 'error' | 'warning' | 'info';

export interface Notification {
  id: string;
  type: NotificationType;
  title: string;
  message?: string;
  duration?: number; // in milliseconds, 0 = permanent
  timestamp: number;
}

export interface NotificationState {
  notifications: Notification[];
}

const initialState: NotificationState = {
  notifications: [],
};

/**
 * Shared notification store
 * Any microfrontend can add notifications that will be displayed by the Shell
 */
function createNotificationStore() {
  const { subscribe, set, update } = writable<NotificationState>(initialState);

  function generateId(): string {
    return `notif-${Date.now()}-${Math.random().toString(36).substr(2, 9)}`;
  }

  return {
    subscribe,

    add(
      type: NotificationType,
      title: string,
      message?: string,
      duration: number = 5000
    ) {
      const notification: Notification = {
        id: generateId(),
        type,
        title,
        message,
        duration,
        timestamp: Date.now(),
      };

      update((state) => ({
        ...state,
        notifications: [...state.notifications, notification],
      }));

      // Auto-remove after duration (if not permanent)
      if (duration > 0) {
        setTimeout(() => {
          this.remove(notification.id);
        }, duration);
      }

      return notification.id;
    },

    success(title: string, message?: string, duration?: number) {
      return this.add('success', title, message, duration);
    },

    error(title: string, message?: string, duration?: number) {
      return this.add('error', title, message, duration);
    },

    warning(title: string, message?: string, duration?: number) {
      return this.add('warning', title, message, duration);
    },

    info(title: string, message?: string, duration?: number) {
      return this.add('info', title, message, duration);
    },

    remove(id: string) {
      update((state) => ({
        ...state,
        notifications: state.notifications.filter((n) => n.id !== id),
      }));
    },

    clear() {
      set(initialState);
    },
  };
}

export const notificationStore = createNotificationStore();
