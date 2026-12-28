import { Link, useSearchParams } from "react-router";
import { useEmailConfirmation } from "./authApi";

export function ConfirmEmailPage() {
  const [params] = useSearchParams();
  const confirmation = useEmailConfirmation(params.get("token") ?? "");

  return (
    <main className="mx-auto max-w-sm px-4 py-12 sm:py-24">
      <h1 className="mb-4 text-2xl font-semibold">Подтверждение почты</h1>

      {confirmation.isPending && (
        <p className="text-muted">Проверяем ссылку…</p>
      )}
      {confirmation.isError && (
        <p className="text-danger">{confirmation.error.message}</p>
      )}
      {confirmation.isSuccess && (
        <p>
          {confirmation.data.status === "blocked"
            ? "Адрес подтверждён, но аккаунт заблокирован."
            : `Готово, адрес ${confirmation.data.email} подтверждён.`}
        </p>
      )}

      <Link to="/" className="mt-6 inline-block text-accent underline">
        Перейти на сайт
      </Link>
    </main>
  );
}
