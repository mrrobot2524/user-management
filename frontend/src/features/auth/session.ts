import { useQuery } from "@tanstack/react-query";
import { ApiError, http } from "@/shared/api/http";
import type { User } from "@/features/users/usersApi";

export const sessionKey = ["session"];

async function getSession(): Promise<User | null> {
  try {
    return await http.get<User>("/auth/me");
  } catch (error) {
    if (error instanceof ApiError && error.status === 401) {
      return null;
    }

    throw error;
  }
}

export function useSession() {
  return useQuery({
    queryKey: sessionKey,
    queryFn: getSession,
    staleTime: Infinity,
  });
}
