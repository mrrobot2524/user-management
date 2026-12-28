import * as Tooltip from "@radix-ui/react-tooltip";
import type { ReactNode } from "react";

type ToolbarButtonProps = {
  label: string;
  icon: ReactNode;
  showLabel?: boolean;
  danger?: boolean;
  disabled: boolean;
  onClick: () => void;
};

export function ToolbarButton({
  label,
  icon,
  showLabel = false,
  danger = false,
  disabled,
  onClick,
}: ToolbarButtonProps) {
  return (
    <Tooltip.Root>
      <Tooltip.Trigger asChild>
        <span className="inline-flex">
          <button
            type="button"
            aria-label={label}
            disabled={disabled}
            onClick={onClick}
            className={`flex cursor-pointer  h-9 items-center gap-2 rounded border border-muted/50 px-3 hover:bg-ink/5 disabled:pointer-events-none disabled:opacity-40  ${danger ? "text-danger" : "text-accent"}`}
          >
            {icon}
            {showLabel && label}
          </button>
        </span>
      </Tooltip.Trigger>
      <Tooltip.Portal>
        <Tooltip.Content
          sideOffset={6}
          className="rounded bg-ink px-2 py-1 text-sm text-white"
        >
          {label}
        </Tooltip.Content>
      </Tooltip.Portal>
    </Tooltip.Root>
  );
}
