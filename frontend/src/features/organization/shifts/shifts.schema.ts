import { z } from "zod";
import { catalogCode, catalogName } from "@/lib/catalogSchema";

export interface Shift {
  id: string;
  isActive: boolean;
  createdOn: string;
  rowVersion: string;
  plantId: string;
  code: string;
  name: string;
  startTime: string;
  endTime: string;
  crossesMidnight: boolean;
}

const timeOfDay = z.string().regex(/^\d{2}:\d{2}(:\d{2})?$/);

export const shiftFormSchema = z.object({
  plantId: z.string().min(1),
  code: catalogCode,
  name: catalogName,
  startTime: timeOfDay,
  endTime: timeOfDay,
});

export type ShiftFormValues = z.infer<typeof shiftFormSchema>;

export interface UpdateShiftInput extends ShiftFormValues {
  rowVersion: string;
}

/** HTML `<input type="time">` values omit seconds; the API expects `HH:mm:ss`. */
export function toApiTime(value: string): string {
  return value.length === 5 ? `${value}:00` : value;
}

/** Truncates the API's `HH:mm:ss` down to the `HH:mm` an `<input type="time">` accepts. */
export function toInputTime(value: string): string {
  return value.slice(0, 5);
}
