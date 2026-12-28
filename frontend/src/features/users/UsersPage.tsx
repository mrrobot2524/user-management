import { Link } from "react-router";

export function UsersPage() {
  return (
    <main className="mx-auto max-w-5xl px-4 py-16">
      <h1 className="text-2xl font-semibold">Пользователи</h1>
      <p className="mt-2 text-muted">Здесь будет таблица.</p>
      <Link to="/login" className="mt-6 inline-block text-accent underline">
        На страницу входа
      </Link>
    </main>
  );
}
