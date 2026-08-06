import { useTranslation } from "react-i18next";
import type { BlockingReference } from "@/api/client";

/**
 * Names the specific records blocking a refused deactivation or deletion (spec.md's edge
 * case for a permanent-delete attempt on a record with dependents).
 */
export function BlockingReferencesList({ references }: { references: BlockingReference[] }) {
  const { t } = useTranslation();

  return (
    <ul className="list-inside list-disc text-footnote text-secondary">
      {references.map((reference) => (
        <li key={reference.entityType}>
          {t("page.common.blockingReferenceCount", { count: reference.count, entityType: reference.entityType })}
        </li>
      ))}
    </ul>
  );
}
