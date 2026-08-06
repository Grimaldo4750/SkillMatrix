/**
 * The only spacing scale steps this application may use for padding, margin, and gap
 * (Principle XI). These map directly onto Tailwind's own default spacing scale (each step is
 * that number times the 4px base unit), so no custom Tailwind theme override is needed —
 * this constant exists only to document, and let code review check against, the allowed set.
 */
export const SPACING_SCALE = [1, 2, 3, 4, 6, 8, 10, 12, 16, 20, 24] as const;

export type SpacingStep = (typeof SPACING_SCALE)[number];
