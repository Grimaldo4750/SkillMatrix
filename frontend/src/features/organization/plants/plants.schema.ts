import { z } from "zod";
import { catalogCode, catalogName } from "@/lib/catalogSchema";

/** A work centre, the root of the organizational hierarchy. No hard delete (regulated). */
export interface Plant {
  id: string;
  isActive: boolean;
  createdOn: string;
  rowVersion: string;
  code: string;
  name: string;
  legalName: string;
  rfc: string;
  address: string;
  timeZoneId: string;
}

export interface PlantObligations {
  activeHeadcount: number;
  mixedCommissionRequired: boolean;
  nom035ObligationSet: "Basic" | "Intermediate" | "Full";
}

export const plantFormSchema = z.object({
  code: catalogCode,
  name: catalogName,
  legalName: catalogName,
  // Exact RFC structure is validated by the backend (a legal-entity RFC is 12 characters);
  // this is only a soft client-side length hint, not a reimplementation of that rule.
  rfc: z.string().trim().min(12).max(13),
  address: z.string().trim().min(1).max(500),
  timeZoneId: z.string().trim().min(1),
});

export type PlantFormValues = z.infer<typeof plantFormSchema>;

export interface UpdatePlantInput extends PlantFormValues {
  rowVersion: string;
}
