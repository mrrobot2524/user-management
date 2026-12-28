import { create } from "zustand";

type Notification = {
  kind: "success" | "error";
  text: string;
};

type NotificationState = {
  current: Notification | null;
  show: (notification: Notification) => void;
  close: () => void;
};

export const useNotificationStore = create<NotificationState>((set) => ({
  current: null,
  show: (current) => set({ current }),
  close: () => set({ current: null }),
}));

export const notify = {
  success: (text: string) =>
    useNotificationStore.getState().show({ kind: "success", text }),
  error: (text: string) =>
    useNotificationStore.getState().show({ kind: "error", text }),
};
