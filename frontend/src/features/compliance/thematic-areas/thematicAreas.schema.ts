import { z } from "zod";

/** An official STPS thematic area. The official text is fixed by law and never edited. */
export interface ThematicArea {
  id: string;
  officialCode: string;
  officialName: string;
  englishLabel: string | null;
  isActive: boolean;
  createdOn: string;
  rowVersion: string;
}

export const thematicAreaLabelSchema = z.object({
  englishLabel: z.string().trim().max(200).optional(),
});

export type ThematicAreaLabelValues = z.infer<typeof thematicAreaLabelSchema>;

export interface UpdateThematicAreaInput extends ThematicAreaLabelValues {
  rowVersion: string;
}
