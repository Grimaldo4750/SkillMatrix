import type { FieldValues, UseFormSetError } from "react-hook-form";
import type { FieldError } from "@/api/envelope";

/**
 * Maps the API envelope's field-level errors onto a react-hook-form instance, so each field
 * shows the backend's own translation key rather than a frontend-invented message (FR-026).
 */
export function applyApiFieldErrors<TValues extends FieldValues>(
  setError: UseFormSetError<TValues>,
  errors: FieldError[] | null,
): void {
  if (errors === null) {
    return;
  }
  for (const error of errors) {
    setError(error.field as never, { type: "server", message: error.message });
  }
}
