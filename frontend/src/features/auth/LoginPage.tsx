import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import { Link, useLocation } from "react-router";
import { Button } from "../../shared/ui/Button";
import { TextField } from "../../shared/ui/TextField";
import { useLogin } from "./authApi";
import { AuthLayout } from "./AuthLayout";
import { loginSchema, type LoginForm } from "./schemas";

export function LoginPage() {
  const login = useLogin();
  const registeredEmail: string | undefined =
    useLocation().state?.registeredEmail;
  const { register, handleSubmit, formState } = useForm<LoginForm>({
    resolver: zodResolver(loginSchema),
    defaultValues: {
      email: registeredEmail ?? "",
      password: "",
      rememberMe: false,
    },
  });

  return (
    <AuthLayout
      title="Вход"
      footer={
        <>
          Нет аккаунта?{" "}
          <Link to="/register" className="text-accent underline">
            Зарегистрироваться
          </Link>
        </>
      }
    >
      {registeredEmail && (
        <p role="status" className="mb-4 border-l-2 border-accent pl-3 text-sm">
          Аккаунт создан. Ссылка для подтверждения отправлена на{" "}
          {registeredEmail}. Войти можно уже сейчас.
        </p>
      )}

      <form
        noValidate
        className="space-y-4"
        onSubmit={handleSubmit((form) => login.mutate(form))}
      >
        <TextField
          label="Электронная почта"
          type="email"
          autoComplete="email"
          error={formState.errors.email?.message}
          {...register("email")}
        />
        <TextField
          label="Пароль"
          type="password"
          autoComplete="current-password"
          error={formState.errors.password?.message}
          {...register("password")}
        />
        <label className="flex items-center gap-2 text-sm">
          <input
            type="checkbox"
            className="size-4 accent-accent"
            {...register("rememberMe")}
          />
          Запомнить меня
        </label>

        {login.isError && (
          <p role="alert" className="text-sm text-danger">
            {login.error.message}
          </p>
        )}
        <Button type="submit" className="w-full" disabled={login.isPending}>
          Войти
        </Button>
      </form>
    </AuthLayout>
  );
}
