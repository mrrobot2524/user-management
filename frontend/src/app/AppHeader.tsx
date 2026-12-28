import { useLogout } from "../features/auth/authApi";
import { useSession } from "../features/auth/session";

export function AppHeader() {
  const session = useSession();
  const logout = useLogout();

  return (
    <header className="border-b border-line">
      <div className="mx-auto flex max-w-5xl items-center justify-between gap-4 px-4 py-3">
        <span className="truncate">{session.data?.name}</span>
        <button
          type="button"
          className="text-accent underline"
          disabled={logout.isPending}
          onClick={() => logout.mutate()}
        >
          Выйти
        </button>
      </div>
    </header>
  );
}
