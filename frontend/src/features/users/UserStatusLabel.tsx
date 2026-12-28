import type { UserStatus } from "./usersApi";

const labels: Record<UserStatus, string> = {
  active: "Активен",
  unverified: "Не подтверждён",
  blocked: "Заблокирован",
};

const colors: Record<UserStatus, string> = {
  active: "text-accent",
  unverified: "text-muted",
  blocked: "text-danger",
};

export function UserStatusLabel({ status }: { status: UserStatus }) {
  return <span className={colors[status]}>{labels[status]}</span>;
}
