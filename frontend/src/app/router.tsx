import { createBrowserRouter, Navigate } from "react-router";
import { GuestOnly } from "../features/auth/GuestOnly";
import { LoginPage } from "../features/auth/LoginPage";
import { RegisterPage } from "../features/auth/RegisterPage";
import { RequireAuth } from "../features/auth/RequireAuth";
import { UsersPage } from "../features/users/UsersPage";
import { AppLayout } from "./AppLayout";

export const router = createBrowserRouter([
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
