import { z } from "zod";
import { catalogCode, catalogDescription, catalogName } from "@/lib/catalogSchema";

export interface Department {
  id: string;
  isActive: boolean;
  createdOn: string;
  rowVersion: string;
  areaId: string;
  code: string;
  name: string;
  description: string | null;
}

export const departmentFormSchema = z.object({
  areaId: z.string().min(1),
  code: catalogCode,
  name: catalogName,
  description: catalogDescription,
});

export type DepartmentFormValues = z.infer<typeof departmentFormSchema>;

export interface UpdateDepartmentInput extends DepartmentFormValues {
  rowVersion: string;
}
