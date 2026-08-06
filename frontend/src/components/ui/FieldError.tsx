import { useTranslation } from "react-i18next";

/**
 * Renders a field-level error by resolving its translation key. Never renders raw API text
 * (FR-026) — an unresolved key falls back to i18next's own key display, never to a sentence
 * fabricated on the frontend.
 */
export function FieldError({ messageKey }: { messageKey?: string }) {
  const { t } = useTranslation();
  if (messageKey === undefined) {
    return null;
  }
  return <p className="text-footnote text-danger">{t(messageKey)}</p>;
}
