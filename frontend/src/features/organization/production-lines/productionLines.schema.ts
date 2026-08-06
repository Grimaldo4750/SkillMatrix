import { z } from "zod";
import { catalogCode, catalogDescription, catalogName } from "@/lib/catalogSchema";

export interface ProductionLine {
  id: string;
  isActive: boolean;
  createdOn: string;
  rowVersion: string;
  departmentId: string;
  code: string;
  name: string;
  description: string | null;
}

export const productionLineFormSchema = z.object({
  departmentId: z.string().min(1),
  code: catalogCode,
  name: catalogName,
  description: catalogDescription,
});

export type ProductionLineFormValues = z.infer<typeof productionLineFormSchema>;

export interface UpdateProductionLineInput extends ProductionLineFormValues {
  rowVersion: string;
}
