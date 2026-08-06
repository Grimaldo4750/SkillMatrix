import { useTranslation } from "react-i18next";
import { RefreshCw } from "lucide-react";
import { iconProps } from "@/design-tokens/icons";
import { Button } from "./Button";

/**
 * Shown when a save fails because the record's version is stale (FR-027). Surfaces the
 * backend's own `error.catalog.rowVersionMismatch` translation key and requires the user to
 * reload the current version before retrying.
 */
export function ConflictBanner({ onReload }: { onReload: () => void }) {
  const { t } = useTranslation();

  return (
    <div className="flex items-center justify-between gap-4 rounded-lg border border-warning bg-canvas px-4 py-3">
      <p className="text-subhead text-primary">{t("error.catalog.rowVersionMismatch")}</p>
      <Button variant="secondary" onClick={onReload}>
        <RefreshCw {...iconProps("sm")} />
        {t("page.common.reload")}
      </Button>
    </div>
  );
}
