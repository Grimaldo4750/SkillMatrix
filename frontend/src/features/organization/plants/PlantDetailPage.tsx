import { useState } from "react";
import { useTranslation } from "react-i18next";
import { useParams } from "react-router";
import { ApiError } from "@/api/client";
import { ResponseCode } from "@/api/envelope";
import { PageShell } from "@/components/layout/PageShell";
import { Button } from "@/components/ui/Button";
import { ConflictBanner } from "@/components/ui/ConflictBanner";
import { ReasonDialog } from "@/components/ui/ReasonDialog";
import { Can } from "@/auth/ScopeGuard";
import { plantQueries, usePlantObligations } from "./plants.queries";
import type { PlantFormValues } from "./plants.schema";
import { PlantFormDialog } from "./PlantFormDialog";

export function PlantDetailPage() {
  const { t } = useTranslation();
  const { id } = useParams<{ id: string }>();
  const { data: plant, refetch } = plantQueries.useById(id);
  const { data: obligations } = usePlantObligations(id);
  const updatePlant = plantQueries.useUpdate();
  const deactivatePlant = plantQueries.useDeactivate();
  const activatePlant = plantQueries.useActivate();

  const [isEditing, setIsEditing] = useState(false);
  const [isDeactivating, setIsDeactivating] = useState(false);
  const [isActivating, setIsActivating] = useState(false);
  const [hasConflict, setHasConflict] = useState(false);

  if (plant === undefined || plant === null || id === undefined) {
    return null;
  }

  async function handleUpdate(values: PlantFormValues) {
    try {
      await updatePlant.mutateAsync({ id: id!, body: { ...values, rowVersion: plant!.rowVersion } });
      setIsEditing(false);
    } catch (error) {
      if (error instanceof ApiError && error.responseCode === ResponseCode.Conflict) {
        setHasConflict(true);
        setIsEditing(false);
        return;
      }
      throw error;
    }
  }

  async function handleDeactivate(reason: string) {
    await deactivatePlant.mutateAsync({ id: id!, body: { reason, rowVersion: plant!.rowVersion } });
    setIsDeactivating(false);
  }

  async function handleActivate(reason: string) {
    await activatePlant.mutateAsync({ id: id!, body: { reason, rowVersion: plant!.rowVersion } });
    setIsActivating(false);
  }

  return (
    <PageShell
      title={plant.name}
      subtitle={plant.code}
      actions={
        <Can scopes={["org:write"]}>
          <Button variant="secondary" onClick={() => setIsEditing(true)}>
            {t("page.common.edit")}
          </Button>
          {plant.isActive ? (
            <Button variant="danger" onClick={() => setIsDeactivating(true)}>
              {t("page.common.deactivate")}
            </Button>
          ) : (
            <Button variant="primary" onClick={() => setIsActivating(true)}>
              {t("page.common.activate")}
            </Button>
          )}
        </Can>
      }
    >
      {hasConflict && (
        <ConflictBanner
          onReload={() => {
            setHasConflict(false);
            void refetch();
          }}
        />
      )}

      <div className="grid grid-cols-1 gap-4 rounded-2xl border border-subtle bg-surface p-6 sm:grid-cols-2">
        <DetailField label={t("page.organization.plants.legalName")} value={plant.legalName} />
        <DetailField label={t("page.organization.plants.rfc")} value={plant.rfc} />
        <DetailField label={t("page.organization.plants.address")} value={plant.address} />
        <DetailField label={t("page.organization.plants.timeZone")} value={plant.timeZoneId} />
      </div>

      {obligations !== null && obligations !== undefined && (
        <div className="rounded-2xl border border-subtle bg-surface p-6">
          <h2 className="mb-4 text-title-3 text-primary">{t("page.organization.plants.obligationsTitle")}</h2>
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
            <DetailField
              label={t("page.organization.plants.activeHeadcount")}
              value={String(obligations.activeHeadcount)}
            />
            <DetailField
              label={t("page.organization.plants.mixedCommissionRequired")}
              value={
                obligations.mixedCommissionRequired
                  ? t("page.organization.plants.yes")
                  : t("page.organization.plants.no")
              }
            />
            <DetailField
              label={t("page.organization.plants.nom035ObligationSet")}
              value={obligations.nom035ObligationSet}
            />
          </div>
        </div>
      )}

      {isEditing && (
        <PlantFormDialog
          title={t("page.organization.plants.editTitle")}
          defaultValues={plant}
          onSubmit={handleUpdate}
          onClose={() => setIsEditing(false)}
        />
      )}

      {isDeactivating && (
        <ReasonDialog
          title={t("page.common.deactivate")}
          confirmLabel={t("page.common.confirm")}
          confirmVariant="danger"
          isSubmitting={deactivatePlant.isPending}
          onConfirm={(reason) => void handleDeactivate(reason)}
          onClose={() => setIsDeactivating(false)}
        />
      )}

      {isActivating && (
        <ReasonDialog
          title={t("page.common.activate")}
          confirmLabel={t("page.common.confirm")}
          isSubmitting={activatePlant.isPending}
          onConfirm={(reason) => void handleActivate(reason)}
          onClose={() => setIsActivating(false)}
        />
      )}
    </PageShell>
  );
}

function DetailField({ label, value }: { label: string; value: string }) {
  return (
    <div>
      <p className="text-caption text-tertiary">{label}</p>
      <p className="text-subhead text-primary">{value}</p>
    </div>
  );
}
