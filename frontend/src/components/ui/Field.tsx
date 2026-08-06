import type { ReactNode } from "react";
import { FieldError } from "./FieldError";

/** A labeled form field wrapper, showing its translated error message when one is present. */
export function Field({
  label,
  htmlFor,
  errorKey,
  children,
}: {
  label: string;
  htmlFor: string;
  errorKey?: string;
  children: ReactNode;
}) {
  return (
    <div className="flex flex-col gap-1">
      <label htmlFor={htmlFor} className="text-footnote font-medium text-secondary">
        {label}
      </label>
      {children}
      <FieldError messageKey={errorKey} />
    </div>
  );
}
