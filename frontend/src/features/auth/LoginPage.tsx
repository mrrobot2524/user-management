import { Link } from "react-router";

export function LoginPage() {
  return (
    <main className="mx-auto max-w-sm px-4 py-16">
      <h1 className="text-2xl font-semibold">Вход</h1>
      <p className="mt-2 text-muted">Здесь будет форма входа.</p>
      <Link to="/" className="mt-6 inline-block text-accent underline">
        К таблице пользователей
      </Link>
    </main>
  );
}
