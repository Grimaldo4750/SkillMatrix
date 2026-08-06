import { z } from "zod";

/** Shared field rules matching the backend's structural validation (Backend Standards). */
export const catalogCode = z.string().trim().min(1).max(32);
export const catalogName = z.string().trim().min(1).max(200);
export const catalogDescription = z.string().trim().max(1000).optional();
export const catalogReason = z.string().trim().min(5).max(500);
export const rowVersion = z.string();

/** The body every deactivate/activate action sends, per Backend Standards. */
export const reasonedRequestSchema = z.object({
  reason: catalogReason,
  rowVersion,
});

export type ReasonedRequest = z.infer<typeof reasonedRequestSchema>;
