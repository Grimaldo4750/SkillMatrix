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
import { jobPositionQueries } from "./jobPositions.queries";
import type { JobPositionFormValues } from "./jobPositions.schema";
import { JobPositionFormDialog } from "./JobPositionFormDialog";
import { JobPositionLevelsSection } from "@/features/organization/job-position-levels/JobPositionLevelsSection";

export function JobPositionDetailPage() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const { id } = useParams<{ id: string }>();
  const { data: jobPosition, refetch } = jobPositionQueries.useById(id);
  const updateJobPosition = jobPositionQueries.useUpdate();
  const deactivateJobPosition = jobPositionQueries.useDeactivate();
  const activateJobPosition = jobPositionQueries.useActivate();
  const deleteJobPosition = jobPositionQueries.useDelete();

  const [isEditing, setIsEditing] = useState(false);
  const [isDeactivating, setIsDeactivating] = useState(false);
  const [isActivating, setIsActivating] = useState(false);
  const [isDeleting, setIsDeleting] = useState(false);
  const [hasConflict, setHasConflict] = useState(false);
  const [blockingReferences, setBlockingReferences] = useState<BlockingReference[] | null>(null);

  if (jobPosition === undefined || jobPosition === null || id === undefined) {
    return null;
  }

  async function handleUpdate(values: JobPositionFormValues) {
    try {
      await updateJobPosition.mutateAsync({ id: id!, body: { ...values, rowVersion: jobPosition!.rowVersion } });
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
      await deactivateJobPosition.mutateAsync({ id: id!, body: { reason, rowVersion: jobPosition!.rowVersion } });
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
    await activateJobPosition.mutateAsync({ id: id!, body: { reason, rowVersion: jobPosition!.rowVersion } });
    setIsActivating(false);
  }

  async function handleDelete() {
    try {
      await deleteJobPosition.mutateAsync({ id: id!, rowVersion: jobPosition!.rowVersion });
      void navigate("/organization/job-positions");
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
      title={jobPosition.name}
      subtitle={jobPosition.code}
      actions={
        <Can scopes={["org:write"]}>
          <Button variant="secondary" onClick={() => setIsEditing(true)}>
            {t("page.common.edit")}
          </Button>
          {jobPosition.isActive ? (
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
        <p className="text-caption text-tertiary">{t("page.organization.jobPositions.description")}</p>
        <p className="text-subhead text-primary">{jobPosition.description ?? "—"}</p>
      </div>

      <JobPositionLevelsSection jobPositionId={id} />

      {isEditing && (
        <JobPositionFormDialog
          title={t("page.organization.jobPositions.editTitle")}
          defaultValues={{ ...jobPosition, description: jobPosition.description ?? undefined }}
          onSubmit={handleUpdate}
          onClose={() => setIsEditing(false)}
        />
      )}

      {isDeactivating && (
        <ReasonDialog
          title={t("page.common.deactivate")}
          confirmLabel={t("page.common.confirm")}
          confirmVariant="danger"
          isSubmitting={deactivateJobPosition.isPending}
          onConfirm={(reason) => void handleDeactivate(reason)}
          onClose={() => setIsDeactivating(false)}
        />
      )}

      {isActivating && (
        <ReasonDialog
          title={t("page.common.activate")}
          confirmLabel={t("page.common.confirm")}
          isSubmitting={activateJobPosition.isPending}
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
          isSubmitting={deleteJobPosition.isPending}
          onConfirm={() => void handleDelete()}
          onClose={() => setIsDeleting(false)}
        />
      )}
    </PageShell>
  );
}
