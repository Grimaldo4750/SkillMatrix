import { z } from "zod";

/** An official STPS thematic area. The official text is fixed by law and never edited. */
export interface SpecificOccupation {
  id: string;
  officialCode: string;
  officialName: string;
  englishLabel: string | null;
  isActive: boolean;
  createdOn: string;
  rowVersion: string;
}

export const specificOccupationLabelSchema = z.object({
  englishLabel: z.string().trim().max(200).optional(),
});

export type SpecificOccupationLabelValues = z.infer<typeof specificOccupationLabelSchema>;

export interface UpdateSpecificOccupationInput extends SpecificOccupationLabelValues {
  rowVersion: string;
}
