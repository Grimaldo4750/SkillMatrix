import { z } from "zod";
import { catalogCode, catalogDescription, catalogName } from "@/lib/catalogSchema";

export interface JobPosition {
  id: string;
  isActive: boolean;
  createdOn: string;
  rowVersion: string;
  departmentId: string;
  code: string;
  name: string;
  description: string | null;
}

export const jobPositionFormSchema = z.object({
  departmentId: z.string().min(1),
  code: catalogCode,
  name: catalogName,
  description: catalogDescription,
});

export type JobPositionFormValues = z.infer<typeof jobPositionFormSchema>;

export interface UpdateJobPositionInput extends JobPositionFormValues {
  rowVersion: string;
}
