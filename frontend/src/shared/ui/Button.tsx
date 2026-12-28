import type { ComponentProps } from "react";

export function Button({ className = "", ...props }: ComponentProps<"button">) {
  return (
    <button
      className={`rounded cursor-pointer bg-accent px-4 py-2 font-medium text-white hover:bg-accent/90 disabled:opacity-50 ${className}`}
      {...props}
    />
  );
}
