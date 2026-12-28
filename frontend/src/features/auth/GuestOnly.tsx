import { Navigate, Outlet } from "react-router";
import { useSession } from "./session";

export function GuestOnly() {
  const session = useSession();

  return session.data ? <Navigate to="/" replace /> : <Outlet />;
}
