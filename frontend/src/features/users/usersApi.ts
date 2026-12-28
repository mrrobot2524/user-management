import { useQuery } from "@tanstack/react-query";
import { http } from "../../shared/api/http";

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
