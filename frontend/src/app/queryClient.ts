import { MutationCache, QueryCache, QueryClient } from "@tanstack/react-query";
import { sessionKey } from "../features/auth/session";
import { ApiError } from "../shared/api/http";
import { notify } from "../shared/notifications/notificationStore";

function handleError(error: Error) {
  if (error instanceof ApiError && error.code === "session_ended") {
    queryClient.setQueryData(sessionKey, null);
    notify.error(error.message);
  }
}

export const queryClient = new QueryClient({
  queryCache: new QueryCache({ onError: handleError }),
  mutationCache: new MutationCache({ onError: handleError }),
  defaultOptions: {
    queries: { retry: false },
  },
});
