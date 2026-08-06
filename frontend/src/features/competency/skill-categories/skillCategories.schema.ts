import { z } from "zod";
import { catalogCode, catalogDescription, catalogName } from "@/lib/catalogSchema";

export interface SkillCategory {
  id: string;
  isActive: boolean;
  createdOn: string;
  rowVersion: string;
  code: string;
  name: string;
  description: string | null;
}

export const skillCategoryFormSchema = z.object({
  code: catalogCode,
  name: catalogName,
  description: catalogDescription,
});

export type SkillCategoryFormValues = z.infer<typeof skillCategoryFormSchema>;

export interface UpdateSkillCategoryInput extends SkillCategoryFormValues {
  rowVersion: string;
}
