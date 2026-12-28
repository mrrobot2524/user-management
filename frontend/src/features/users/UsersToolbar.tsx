import { Lock, LockOpen, Trash2, UserRoundX } from "lucide-react";
import { ToolbarButton } from "../../shared/ui/ToolbarButton";
import { useUserAction, type User } from "./usersApi";

type UsersToolbarProps = {
  users: User[];
  selectedIds: string[];
  onDone: () => void;
};

export function UsersToolbar({
  users,
  selectedIds,
  onDone,
}: UsersToolbarProps) {
  const { mutate, isPending } = useUserAction();
  const nothingSelected = selectedIds.length === 0;
  const hasUnverified = users.some((user) => user.status === "unverified");

  return (
    <div
      role="toolbar"
      aria-label="Действия"
      className="mb-2 flex flex-wrap items-center gap-2"
    >
      <ToolbarButton
        label="Заблокировать"
        icon={<Lock size={16} />}
        showLabel
        disabled={nothingSelected || isPending}
        onClick={() =>
          mutate({ action: "block", ids: selectedIds }, { onSuccess: onDone })
        }
      />
      <ToolbarButton
        label="Разблокировать"
        icon={<LockOpen size={16} />}
        disabled={nothingSelected || isPending}
        onClick={() =>
          mutate({ action: "unblock", ids: selectedIds }, { onSuccess: onDone })
        }
      />
      <ToolbarButton
        label="Удалить"
        icon={<Trash2 size={16} />}
        danger
        disabled={nothingSelected || isPending}
        onClick={() =>
          mutate({ action: "delete", ids: selectedIds }, { onSuccess: onDone })
        }
      />
      <ToolbarButton
        label="Удалить всех неподтверждённых"
        icon={<UserRoundX size={16} />}
        danger
        disabled={!hasUnverified || isPending}
        onClick={() =>
          mutate(
            { action: "delete-unverified", ids: [] },
            { onSuccess: onDone },
          )
        }
      />
      <span className="ml-auto text-sm text-muted">
        Выбрано: {selectedIds.length}
      </span>
    </div>
  );
}
