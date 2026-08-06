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
import { departmentQueries } from "./departments.queries";
import type { DepartmentFormValues } from "./departments.schema";
import { DepartmentFormDialog } from "./DepartmentFormDialog";

export function DepartmentDetailPage() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const { id } = useParams<{ id: string }>();
  const { data: department, refetch } = departmentQueries.useById(id);
  const updateDepartment = departmentQueries.useUpdate();
  const deactivateDepartment = departmentQueries.useDeactivate();
  const activateDepartment = departmentQueries.useActivate();
  const deleteDepartment = departmentQueries.useDelete();

  const [isEditing, setIsEditing] = useState(false);
  const [isDeactivating, setIsDeactivating] = useState(false);
  const [isActivating, setIsActivating] = useState(false);
  const [isDeleting, setIsDeleting] = useState(false);
  const [hasConflict, setHasConflict] = useState(false);
  const [blockingReferences, setBlockingReferences] = useState<BlockingReference[] | null>(null);

  if (department === undefined || department === null || id === undefined) {
    return null;
  }

  async function handleUpdate(values: DepartmentFormValues) {
    try {
      await updateDepartment.mutateAsync({ id: id!, body: { ...values, rowVersion: department!.rowVersion } });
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
      await deactivateDepartment.mutateAsync({ id: id!, body: { reason, rowVersion: department!.rowVersion } });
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
    await activateDepartment.mutateAsync({ id: id!, body: { reason, rowVersion: department!.rowVersion } });
    setIsActivating(false);
  }

  async function handleDelete() {
    try {
      await deleteDepartment.mutateAsync({ id: id!, rowVersion: department!.rowVersion });
      void navigate("/organization/departments");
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
      title={department.name}
      subtitle={department.code}
      actions={
        <Can scopes={["org:write"]}>
          <Button variant="secondary" onClick={() => setIsEditing(true)}>
            {t("page.common.edit")}
          </Button>
          {department.isActive ? (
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
        <p className="text-caption text-tertiary">{t("page.organization.departments.description")}</p>
        <p className="text-subhead text-primary">{department.description ?? "—"}</p>
      </div>

      {isEditing && (
        <DepartmentFormDialog
          title={t("page.organization.departments.editTitle")}
          defaultValues={{ ...department, description: department.description ?? undefined }}
          onSubmit={handleUpdate}
          onClose={() => setIsEditing(false)}
        />
      )}

      {isDeactivating && (
        <ReasonDialog
          title={t("page.common.deactivate")}
          confirmLabel={t("page.common.confirm")}
          confirmVariant="danger"
          isSubmitting={deactivateDepartment.isPending}
          onConfirm={(reason) => void handleDeactivate(reason)}
          onClose={() => setIsDeactivating(false)}
        />
      )}

      {isActivating && (
        <ReasonDialog
          title={t("page.common.activate")}
          confirmLabel={t("page.common.confirm")}
          isSubmitting={activateDepartment.isPending}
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
          isSubmitting={deleteDepartment.isPending}
          onConfirm={() => void handleDelete()}
          onClose={() => setIsDeleting(false)}
        />
      )}
    </PageShell>
  );
}
