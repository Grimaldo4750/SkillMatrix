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
import { shiftQueries } from "./shifts.queries";
import { toInputTime, type ShiftFormValues } from "./shifts.schema";
import { ShiftFormDialog } from "./ShiftFormDialog";

export function ShiftDetailPage() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const { id } = useParams<{ id: string }>();
  const { data: shift, refetch } = shiftQueries.useById(id);
  const updateShift = shiftQueries.useUpdate();
  const deactivateShift = shiftQueries.useDeactivate();
  const activateShift = shiftQueries.useActivate();
  const deleteShift = shiftQueries.useDelete();

  const [isEditing, setIsEditing] = useState(false);
  const [isDeactivating, setIsDeactivating] = useState(false);
  const [isActivating, setIsActivating] = useState(false);
  const [isDeleting, setIsDeleting] = useState(false);
  const [hasConflict, setHasConflict] = useState(false);
  const [blockingReferences, setBlockingReferences] = useState<BlockingReference[] | null>(null);

  if (shift === undefined || shift === null || id === undefined) {
    return null;
  }

  async function handleUpdate(values: ShiftFormValues) {
    try {
      await updateShift.mutateAsync({ id: id!, body: { ...values, rowVersion: shift!.rowVersion } });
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
      await deactivateShift.mutateAsync({ id: id!, body: { reason, rowVersion: shift!.rowVersion } });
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
    await activateShift.mutateAsync({ id: id!, body: { reason, rowVersion: shift!.rowVersion } });
    setIsActivating(false);
  }

  async function handleDelete() {
    try {
      await deleteShift.mutateAsync({ id: id!, rowVersion: shift!.rowVersion });
      void navigate("/organization/shifts");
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
      title={shift.name}
      subtitle={shift.code}
      actions={
        <Can scopes={["org:write"]}>
          <Button variant="secondary" onClick={() => setIsEditing(true)}>
            {t("page.common.edit")}
          </Button>
          {shift.isActive ? (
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

      <div className="grid grid-cols-1 gap-4 rounded-2xl border border-subtle bg-surface p-6 sm:grid-cols-3">
        <div>
          <p className="text-caption text-tertiary">{t("page.organization.shifts.startTime")}</p>
          <p className="text-subhead text-primary">{shift.startTime.slice(0, 5)}</p>
        </div>
        <div>
          <p className="text-caption text-tertiary">{t("page.organization.shifts.endTime")}</p>
          <p className="text-subhead text-primary">{shift.endTime.slice(0, 5)}</p>
        </div>
        <div>
          <p className="text-caption text-tertiary">{t("page.organization.shifts.crossesMidnight")}</p>
          <p className="text-subhead text-primary">{shift.crossesMidnight ? t("page.organization.plants.yes") : t("page.organization.plants.no")}</p>
        </div>
      </div>

      {isEditing && (
        <ShiftFormDialog
          title={t("page.organization.shifts.editTitle")}
          defaultValues={{ ...shift, startTime: toInputTime(shift.startTime), endTime: toInputTime(shift.endTime) }}
          onSubmit={handleUpdate}
          onClose={() => setIsEditing(false)}
        />
      )}

      {isDeactivating && (
        <ReasonDialog
          title={t("page.common.deactivate")}
          confirmLabel={t("page.common.confirm")}
          confirmVariant="danger"
          isSubmitting={deactivateShift.isPending}
          onConfirm={(reason) => void handleDeactivate(reason)}
          onClose={() => setIsDeactivating(false)}
        />
      )}

      {isActivating && (
        <ReasonDialog
          title={t("page.common.activate")}
          confirmLabel={t("page.common.confirm")}
          isSubmitting={activateShift.isPending}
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
          isSubmitting={deleteShift.isPending}
          onConfirm={() => void handleDelete()}
          onClose={() => setIsDeleting(false)}
        />
      )}
    </PageShell>
  );
}
