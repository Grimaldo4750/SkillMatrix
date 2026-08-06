import { z } from "zod";
import { catalogCode, catalogDescription, catalogName } from "@/lib/catalogSchema";

export interface Area {
  id: string;
  isActive: boolean;
  createdOn: string;
  rowVersion: string;
  plantId: string;
  code: string;
  name: string;
  description: string | null;
}

export const areaFormSchema = z.object({
  plantId: z.string().min(1),
  code: catalogCode,
  name: catalogName,
  description: catalogDescription,
});

export type AreaFormValues = z.infer<typeof areaFormSchema>;

export interface UpdateAreaInput extends AreaFormValues {
  rowVersion: string;
}
