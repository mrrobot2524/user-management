import type { ComponentProps } from "react";

type CheckboxProps = ComponentProps<"input"> & {
  indeterminate?: boolean;
};

export function Checkbox({ indeterminate = false, ...props }: CheckboxProps) {
  return (
    <input
      type="checkbox"
      ref={(element) => {
        if (element) {
          element.indeterminate = indeterminate;
        }
      }}
      className="block size-4 accent-accent"
      {...props}
    />
  );
}
