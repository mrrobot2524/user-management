import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import { Link, useNavigate } from "react-router";
import { Button } from "../../shared/ui/Button";
import { TextField } from "../../shared/ui/TextField";
import { useRegister } from "./authApi";
import { AuthLayout } from "./AuthLayout";
import { registerSchema, type RegisterForm } from "./schemas";

export function RegisterPage() {
  const navigate = useNavigate();
  const registration = useRegister();
  const { register, handleSubmit, formState } = useForm<RegisterForm>({
    resolver: zodResolver(registerSchema),
    defaultValues: { name: "", email: "", password: "" },
  });

  function submit(form: RegisterForm) {
    registration.mutate(form, {
      onSuccess: (user) =>
        navigate("/login", { state: { registeredEmail: user.email } }),
    });
  }

  return (
    <AuthLayout
      title="Регистрация"
      footer={
        <>
          Уже есть аккаунт?{" "}
          <Link to="/login" className="text-accent underline">
            Войти
          </Link>
        </>
      }
    >
      <form noValidate className="space-y-4" onSubmit={handleSubmit(submit)}>
        <TextField
          label="Имя"
          autoComplete="name"
          error={formState.errors.name?.message}
          {...register("name")}
        />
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
          autoComplete="new-password"
          error={formState.errors.password?.message}
          {...register("password")}
        />

        {registration.isError && (
          <p role="alert" className="text-sm text-danger">
            {registration.error.message}
          </p>
        )}
        <Button
          type="submit"
          className="w-full"
          disabled={registration.isPending}
        >
          Зарегистрироваться
        </Button>
      </form>
    </AuthLayout>
  );
}
