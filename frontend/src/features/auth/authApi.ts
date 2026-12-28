import { useMutation, useQueryClient } from "@tanstack/react-query";
import { http } from "../../shared/api/http";
import type { User } from "../users/usersApi";
import type { LoginForm, RegisterForm } from "./schemas";
import { sessionKey } from "./session";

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
