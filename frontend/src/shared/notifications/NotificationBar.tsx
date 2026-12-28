import { X } from "lucide-react";
import { useEffect } from "react";
import { useNotificationStore } from "./notificationStore";

const SUCCESS_LIFETIME = 5000;

export function NotificationBar() {
  const { current, close } = useNotificationStore();

  useEffect(() => {
    if (current?.kind !== "success") {
      return;
    }

    const timer = setTimeout(close, SUCCESS_LIFETIME);
    return () => clearTimeout(timer);
  }, [current, close]);

  if (!current) {
    return null;
  }

  const color = current.kind === "success" ? "border-accent" : "border-danger";

  return (
    <div
      role={current.kind === "success" ? "status" : "alert"}
      className={`fixed inset-x-4 bottom-4 mx-auto flex max-w-md items-start gap-3 rounded border border-l-4 bg-white px-4 py-3 ${color}`}
    >
      <p className="flex-1">{current.text}</p>
      <button
        type="button"
        aria-label="Закрыть"
        className="py-1 text-muted"
        onClick={close}
      >
        <X size={16} />
      </button>
    </div>
  );
}
