const formatter = new Intl.DateTimeFormat("ru", {
  dateStyle: "medium",
  timeStyle: "short",
});

export function formatDate(value: string) {
  return formatter.format(new Date(value));
}
