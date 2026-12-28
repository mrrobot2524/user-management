import { Navigate, Outlet } from "react-router";
import { useSession } from "./session";

export function RequireAuth() {
  const session = useSession();

  if (session.isPending) {
    return <p className="p-4 text-muted">Загрузка…</p>;
  }

  if (session.isError) {
    return <p className="p-4 text-danger">{session.error.message}</p>;
  }

  return session.data ? <Outlet /> : <Navigate to="/login" replace />;
}
