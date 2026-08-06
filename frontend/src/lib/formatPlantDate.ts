/**
 * Formats a UTC instant in the time zone of the plant the record belongs to, never the
 * viewer's browser zone — a legally dated document must always show the date printed on the
 * physical document regardless of where it is viewed (Backend Standards, "Date and time").
 */
export function formatPlantDateTime(isoInstant: string, plantTimeZoneId: string, locale: string): string {
  return new Intl.DateTimeFormat(locale, {
    timeZone: plantTimeZoneId,
    dateStyle: "medium",
    timeStyle: "short",
  }).format(new Date(isoInstant));
}

/** Formats a UTC instant as a date only, in the plant's time zone. */
export function formatPlantDate(isoInstant: string, plantTimeZoneId: string, locale: string): string {
  return new Intl.DateTimeFormat(locale, {
    timeZone: plantTimeZoneId,
    dateStyle: "medium",
  }).format(new Date(isoInstant));
}
