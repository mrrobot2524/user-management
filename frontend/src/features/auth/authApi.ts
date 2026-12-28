import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { http } from "@/shared/api/http";
import type { LoginForm, RegisterForm } from "./schemas";
import { sessionKey } from "./session";
import { usersKey, type User } from "@/features/users/usersApi";

export function useLogin() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (form: LoginForm) => http.post<User>("/auth/login", form),
    onSuccess: (user) => queryClient.setQueryData(sessionKey, user),
  });
}

export function useRegister() {
  return useMutation({
    mutationFn: (form: RegisterForm) => http.post<User>("/auth/register", form),
  });
}

export function useLogout() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: () => http.post("/auth/logout"),
    onSuccess: () => {
      queryClient.setQueryData(sessionKey, null);
      queryClient.removeQueries({ queryKey: usersKey });
    },
  });
}

export function useEmailConfirmation(token: string) {
  return useQuery({
    queryKey: ["email-confirmation", token],
    queryFn: () => http.post<User>("/auth/confirm-email", { token }),
    staleTime: Infinity,
  });
}
