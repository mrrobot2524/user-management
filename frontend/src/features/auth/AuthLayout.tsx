import type { ReactNode } from "react";

type AuthLayoutProps = {
  title: string;
  footer: ReactNode;
  children: ReactNode;
};

export function AuthLayout({ title, footer, children }: AuthLayoutProps) {
  return (
    <main className="mx-auto max-w-sm px-4 py-12 sm:py-24">
      <h1 className="mb-6 text-2xl font-semibold">{title}</h1>
      {children}
      <p className="mt-6 border-t border-line pt-4 text-sm text-muted">
        {footer}
      </p>
    </main>
  );
}
