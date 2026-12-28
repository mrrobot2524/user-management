import type { RowSelectionState } from "@tanstack/react-table";
import { useState } from "react";
import { useUsers } from "./usersApi";
import { UsersTable } from "./UsersTable";
import { UsersToolbar } from "./UsersToolbar";

export function UsersPage() {
  const users = useUsers();
  const [selection, setSelection] = useState<RowSelectionState>({});
  const list = users.data ?? [];
  const selectedIds = list
    .filter((user) => selection[user.id])
    .map((user) => user.id);

  return (
    <main className="mx-auto max-w-5xl px-4 pt-6 pb-24">
      <h1 className="mb-4 text-2xl font-semibold">Пользователи</h1>
      <UsersToolbar
        users={list}
        selectedIds={selectedIds}
        onDone={() => setSelection({})}
      />

      {users.isPending && <p className="text-muted">Загрузка…</p>}
      {users.isError && <p className="text-danger">{users.error.message}</p>}
      {users.isSuccess && (
        <UsersTable
          users={users.data}
          selection={selection}
          onSelectionChange={setSelection}
        />
      )}
    </main>
  );
}
