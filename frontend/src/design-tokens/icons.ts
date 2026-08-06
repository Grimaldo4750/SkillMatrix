import type { LucideProps } from "lucide-react";

/** The only stroke width and sizes any icon in this application may use (Principle XI). */
export const ICON_STROKE_WIDTH = 1.75;

export const ICON_SIZES = {
  sm: 16,
  md: 20,
  lg: 24,
} as const;

export type IconSize = keyof typeof ICON_SIZES;

/** Default props every lucide-react icon in this application is rendered with. */
export function iconProps(size: IconSize = "md"): Partial<LucideProps> {
  return {
    size: ICON_SIZES[size],
    strokeWidth: ICON_STROKE_WIDTH,
  };
}
