import type { UseFormRegisterReturn } from "react-hook-form";
import { Field } from "./Field";

export interface ParentOption {
  id: string;
  label: string;
}

/** A parent-record picker for a child resource's create/edit form (FR-010). */
export function ParentSelect({
  label,
  htmlFor,
  errorKey,
  options,
  registration,
}: {
  label: string;
  htmlFor: string;
  errorKey?: string;
  options: ParentOption[];
  registration: UseFormRegisterReturn;
}) {
  return (
    <Field label={label} htmlFor={htmlFor} errorKey={errorKey}>
      <select
        id={htmlFor}
        className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
        {...registration}
      >
        <option value="">—</option>
        {options.map((option) => (
          <option key={option.id} value={option.id}>
            {option.label}
          </option>
        ))}
      </select>
    </Field>
  );
}
