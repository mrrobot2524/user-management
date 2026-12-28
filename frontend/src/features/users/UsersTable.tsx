import {
  useTable,
  type OnChangeFn,
  type RowSelectionState,
} from "@tanstack/react-table";
import { columns, features } from "./columns";
import type { User } from "./usersApi";

type UsersTableProps = {
  users: User[];
  selection: RowSelectionState;
  onSelectionChange: OnChangeFn<RowSelectionState>;
};

export function UsersTable({
  users,
  selection,
  onSelectionChange,
}: UsersTableProps) {
  const table = useTable({
    features,
    columns,
    data: users,
    getRowId: (user) => user.id,
    state: { rowSelection: selection },
    onRowSelectionChange: onSelectionChange,
  });

  return (
    <div className="overflow-x-auto">
      <table className="w-full text-left whitespace-nowrap">
        <thead className="border-b border-ink text-sm">
          {table.getHeaderGroups().map((group) => (
            <tr key={group.id}>
              {group.headers.map((header) => (
                <th key={header.id} className="px-3 py-2 font-medium">
                  <table.FlexRender header={header} />
                </th>
              ))}
            </tr>
          ))}
        </thead>
        <tbody>
          {table.getRowModel().rows.map((row) => (
            <tr
              key={row.id}
              className={`border-b border-line ${row.getIsSelected() ? "bg-accent/5" : ""}`}
            >
              {row.getAllCells().map((cell) => (
                <td key={cell.id} className="px-3 py-2">
                  <table.FlexRender cell={cell} />
                </td>
              ))}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
