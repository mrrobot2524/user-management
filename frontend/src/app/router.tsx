import { createBrowserRouter, Navigate } from "react-router";
import { LoginPage } from "../features/auth/LoginPage";
import { UsersPage } from "../features/users/UsersPage";

export const router = createBrowserRouter([
  { path: "/", element: <UsersPage /> },
  { path: "/login", element: <LoginPage /> },
  { path: "*", element: <Navigate to="/" replace /> },
]);
