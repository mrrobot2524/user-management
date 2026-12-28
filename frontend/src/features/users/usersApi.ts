import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { http } from "../../shared/api/http";
import { notify } from "../../shared/notifications/notificationStore";

export type UserStatus = "unverified" | "active" | "blocked";

export type User = {
  id: string;
  name: string;
  email: string;
  status: UserStatus;
  lastLoginAt: string | null;
  createdAt: string;
};

export const usersKey = ["users"];

export function useUsers() {
  return useQuery({
    queryKey: usersKey,
    queryFn: () => http.get<User[]>("/users"),
  });
}

type UserAction = "block" | "unblock" | "delete" | "delete-unverified";

const actionResults: Record<UserAction, string> = {
  block: "Заблокировано",
  unblock: "Разблокировано",
  delete: "Удалено",
  "delete-unverified": "Удалено неподтверждённых",
};

export function useUserAction() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ action, ids }: { action: UserAction; ids: string[] }) =>
      http.post<{ affected: number }>(`/users/${action}`, { ids }),
    onSuccess: ({ affected }, { action }) => {
      notify.success(`${actionResults[action]}: ${affected}`);
      return queryClient.invalidateQueries({ queryKey: usersKey });
    },
    onError: (error) => notify.error(error.message),
  });
}
