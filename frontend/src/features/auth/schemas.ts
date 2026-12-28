import { z } from "zod";

export const loginSchema = z.object({
  email: z.string().trim().min(1, "Введите адрес электронной почты."),
  password: z.string().min(1, "Введите пароль."),
  rememberMe: z.boolean(),
});

export const registerSchema = z.object({
  name: z
    .string()
    .trim()
    .min(1, "Введите имя.")
    .max(100, "Имя слишком длинное."),
  email: z
    .string()
    .trim()
    .pipe(z.email("Введите правильный адрес электронной почты.")),
  password: z.string().min(1, "Введите пароль."),
});

export type LoginForm = z.infer<typeof loginSchema>;
export type RegisterForm = z.infer<typeof registerSchema>;
