import {
  createColumnHelper,
  rowSelectionFeature,
  tableFeatures,
} from "@tanstack/react-table";
import { formatDate } from "../../shared/formatDate";
import { Checkbox } from "../../shared/ui/Checkbox";
import type { User } from "./usersApi";
import { UserStatusLabel } from "./UserStatusLabel";

export const features = tableFeatures({ rowSelectionFeature });

const helper = createColumnHelper<typeof features, User>();

export const columns = helper.columns([
  helper.display({
    id: "select",
    header: ({ table }) => (
      <Checkbox
        aria-label="Выбрать всех"
        checked={table.getIsAllRowsSelected()}
        indeterminate={
          table.getIsSomeRowsSelected() && !table.getIsAllRowsSelected()
        }
        onChange={table.getToggleAllRowsSelectedHandler()}
      />
    ),
    cell: ({ row }) => (
      <Checkbox
        aria-label={`Выбрать: ${row.original.name}`}
        checked={row.getIsSelected()}
        onChange={row.getToggleSelectedHandler()}
      />
    ),
  }),
  helper.accessor("name", { header: "Имя" }),
  helper.accessor("email", { header: "Электронная почта" }),
  helper.accessor("status", {
    header: "Статус",
    cell: ({ getValue }) => <UserStatusLabel status={getValue()} />,
  }),
  helper.accessor("lastLoginAt", {
    header: "Последний вход",
    cell: ({ getValue }) => {
      const value = getValue();
      return value ? (
        formatDate(value)
      ) : (
        <span className="text-muted">Не входил</span>
      );
    },
  }),
]);
