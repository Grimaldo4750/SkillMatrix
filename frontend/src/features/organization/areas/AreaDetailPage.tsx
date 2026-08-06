import { useState } from "react";
import { useTranslation } from "react-i18next";
import { useNavigate, useParams } from "react-router";
import { ApiError, type BlockingReference } from "@/api/client";
import { ResponseCode } from "@/api/envelope";
import { PageShell } from "@/components/layout/PageShell";
import { Button } from "@/components/ui/Button";
import { ConflictBanner } from "@/components/ui/ConflictBanner";
import { ReasonDialog } from "@/components/ui/ReasonDialog";
import { ConfirmDialog } from "@/components/ui/ConfirmDialog";
import { BlockingReferencesList } from "@/components/ui/BlockingReferencesList";
import { Can } from "@/auth/ScopeGuard";
import { areaQueries } from "./areas.queries";
import type { AreaFormValues } from "./areas.schema";
import { AreaFormDialog } from "./AreaFormDialog";

export function AreaDetailPage() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const { id } = useParams<{ id: string }>();
  const { data: area, refetch } = areaQueries.useById(id);
  const updateArea = areaQueries.useUpdate();
  const deactivateArea = areaQueries.useDeactivate();
  const activateArea = areaQueries.useActivate();
  const deleteArea = areaQueries.useDelete();

  const [isEditing, setIsEditing] = useState(false);
  const [isDeactivating, setIsDeactivating] = useState(false);
  const [isActivating, setIsActivating] = useState(false);
  const [isDeleting, setIsDeleting] = useState(false);
  const [hasConflict, setHasConflict] = useState(false);
  const [blockingReferences, setBlockingReferences] = useState<BlockingReference[] | null>(null);

  if (area === undefined || area === null || id === undefined) {
    return null;
  }

  async function handleUpdate(values: AreaFormValues) {
    try {
      await updateArea.mutateAsync({ id: id!, body: { ...values, rowVersion: area!.rowVersion } });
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
    try {
      await deactivateArea.mutateAsync({ id: id!, body: { reason, rowVersion: area!.rowVersion } });
      setIsDeactivating(false);
      setBlockingReferences(null);
    } catch (error) {
      if (error instanceof ApiError && error.responseCode === ResponseCode.BusinessRuleViolation) {
        setBlockingReferences(error.blockingReferences ?? []);
        return;
      }
      throw error;
    }
  }

  async function handleActivate(reason: string) {
    await activateArea.mutateAsync({ id: id!, body: { reason, rowVersion: area!.rowVersion } });
    setIsActivating(false);
  }

  async function handleDelete() {
    try {
      await deleteArea.mutateAsync({ id: id!, rowVersion: area!.rowVersion });
      void navigate("/organization/areas");
    } catch (error) {
      if (error instanceof ApiError && error.responseCode === ResponseCode.BusinessRuleViolation) {
        setBlockingReferences(error.blockingReferences ?? []);
        return;
      }
      throw error;
    }
  }

  return (
    <PageShell
      title={area.name}
      subtitle={area.code}
      actions={
        <Can scopes={["org:write"]}>
          <Button variant="secondary" onClick={() => setIsEditing(true)}>
            {t("page.common.edit")}
          </Button>
          {area.isActive ? (
            <Button variant="danger" onClick={() => setIsDeactivating(true)}>
              {t("page.common.deactivate")}
            </Button>
          ) : (
            <>
              <Button variant="primary" onClick={() => setIsActivating(true)}>
                {t("page.common.activate")}
              </Button>
              <Button variant="danger" onClick={() => setIsDeleting(true)}>
                {t("page.common.delete")}
              </Button>
            </>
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

      {blockingReferences !== null && blockingReferences.length > 0 && (
        <div className="rounded-lg border border-danger bg-canvas px-4 py-3">
          <p className="text-subhead text-primary">{t("error.catalog.hasActiveDependents")}</p>
          <BlockingReferencesList references={blockingReferences} />
        </div>
      )}

      <div className="rounded-2xl border border-subtle bg-surface p-6">
        <p className="text-caption text-tertiary">{t("page.organization.areas.description")}</p>
        <p className="text-subhead text-primary">{area.description ?? "—"}</p>
      </div>

      {isEditing && (
        <AreaFormDialog
          title={t("page.organization.areas.editTitle")}
          defaultValues={{ ...area, description: area.description ?? undefined }}
          onSubmit={handleUpdate}
          onClose={() => setIsEditing(false)}
        />
      )}

      {isDeactivating && (
        <ReasonDialog
          title={t("page.common.deactivate")}
          confirmLabel={t("page.common.confirm")}
          confirmVariant="danger"
          isSubmitting={deactivateArea.isPending}
          onConfirm={(reason) => void handleDeactivate(reason)}
          onClose={() => setIsDeactivating(false)}
        />
      )}

      {isActivating && (
        <ReasonDialog
          title={t("page.common.activate")}
          confirmLabel={t("page.common.confirm")}
          isSubmitting={activateArea.isPending}
          onConfirm={(reason) => void handleActivate(reason)}
          onClose={() => setIsActivating(false)}
        />
      )}

      {isDeleting && (
        <ConfirmDialog
          title={t("page.common.deleteConfirmTitle")}
          message={t("page.common.deleteConfirmMessage")}
          confirmLabel={t("page.common.delete")}
          cancelLabel={t("page.common.cancel")}
          isSubmitting={deleteArea.isPending}
          onConfirm={() => void handleDelete()}
          onClose={() => setIsDeleting(false)}
        />
      )}
    </PageShell>
  );
}
