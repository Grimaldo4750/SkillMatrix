import { z } from "zod";
import { catalogCode, catalogName } from "@/lib/catalogSchema";

export interface JobPositionLevel {
  id: string;
  isActive: boolean;
  createdOn: string;
  rowVersion: string;
  jobPositionId: string;
  code: string;
  name: string;
  ordinal: number;
}

/** The form's own field types — `ordinal` stays a string while the user types, matching the
 *  plain-text `<input type="number">` value; it is converted to a number only at submit time. */
export const jobPositionLevelFormSchema = z.object({
  code: catalogCode,
  name: catalogName,
  ordinal: z.string().regex(/^[1-9]\d*$/),
});

export type JobPositionLevelFormInput = z.infer<typeof jobPositionLevelFormSchema>;

/** The shape actually sent to the API, after converting `ordinal` to a number. */
export interface JobPositionLevelFormValues {
  code: string;
  name: string;
  ordinal: number;
}

export interface UpdateJobPositionLevelInput extends JobPositionLevelFormValues {
  rowVersion: string;
}
