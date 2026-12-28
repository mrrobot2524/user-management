import { createBrowserRouter, Navigate } from "react-router";
import { GuestOnly } from "../features/auth/GuestOnly";
import { LoginPage } from "../features/auth/LoginPage";
import { RegisterPage } from "../features/auth/RegisterPage";
import { RequireAuth } from "../features/auth/RequireAuth";
import { UsersPage } from "../features/users/UsersPage";
import { AppLayout } from "./AppLayout";
import { ConfirmEmailPage } from "../features/auth/ConfirmEmailPage";

export const router = createBrowserRouter([
  { path: "/confirm-email", element: <ConfirmEmailPage /> },
  {
    element: <GuestOnly />,
    children: [
      { path: "/login", element: <LoginPage /> },
      { path: "/register", element: <RegisterPage /> },
    ],
  },
  {
    element: <RequireAuth />,
    children: [
      {
        element: <AppLayout />,
        children: [{ path: "/", element: <UsersPage /> }],
      },
    ],
  },
  { path: "*", element: <Navigate to="/" replace /> },
]);
