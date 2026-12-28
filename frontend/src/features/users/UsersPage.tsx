import { useUsers } from "./usersApi";

export function UsersPage() {
  const users = useUsers();

  return (
    <main className="mx-auto max-w-5xl px-4 py-16">
      <h1 className="text-2xl font-semibold">Пользователи</h1>

      {users.isPending && <p className="mt-4 text-muted">Загрузка…</p>}
      {users.isError && (
        <p className="mt-4 text-danger">{users.error.message}</p>
      )}
      {users.isSuccess && (
        <ul className="mt-4 divide-y divide-line">
          {users.data.map((user) => (
            <li key={user.id} className="py-2">
              {user.name}, {user.email}: {user.status}
            </li>
          ))}
        </ul>
      )}
    </main>
  );
}
