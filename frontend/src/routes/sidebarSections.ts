import { useMemo } from "react";
import { useTranslation } from "react-i18next";
import type { LucideIcon } from "lucide-react";
import type { SidebarSection } from "@/components/layout/SidebarDrawer";
import { useSession } from "@/auth/SessionContext";

export interface SidebarItemConfig {
  to: string;
  labelKey: string;
  icon: LucideIcon;
}

export interface SidebarSectionConfig {
  labelKey: string;
  /** The section is shown only when the signed-in session holds every one of these scopes. */
  requiredScopes: string[];
  items: SidebarItemConfig[];
}

/**
 * Filters the full set of registered sidebar sections down to the ones the signed-in session's
 * scopes allow (FR-005), and resolves their translation keys reactively so a locale switch
 * updates every label without needing to rebuild the registry itself.
 */
export function useSidebarSections(configs: SidebarSectionConfig[]): SidebarSection[] {
  const { hasScopes } = useSession();
  const { t } = useTranslation();

  return useMemo(
    () =>
      configs
        .filter((config) => hasScopes(...config.requiredScopes))
        .map(
          (config): SidebarSection => ({
            label: t(config.labelKey),
            items: config.items.map((item) => ({ to: item.to, label: t(item.labelKey), icon: item.icon })),
          }),
        ),
    [configs, hasScopes, t],
  );
}
