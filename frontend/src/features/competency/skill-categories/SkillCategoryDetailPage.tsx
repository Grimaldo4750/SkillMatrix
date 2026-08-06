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
import { skillCategoryQueries } from "./skillCategories.queries";
import type { SkillCategoryFormValues } from "./skillCategories.schema";
import { SkillCategoryFormDialog } from "./SkillCategoryFormDialog";

export function SkillCategoryDetailPage() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const { id } = useParams<{ id: string }>();
  const { data: skillCategory, refetch } = skillCategoryQueries.useById(id);
  const updateSkillCategory = skillCategoryQueries.useUpdate();
  const deactivateSkillCategory = skillCategoryQueries.useDeactivate();
  const activateSkillCategory = skillCategoryQueries.useActivate();
  const deleteSkillCategory = skillCategoryQueries.useDelete();

  const [isEditing, setIsEditing] = useState(false);
  const [isDeactivating, setIsDeactivating] = useState(false);
  const [isActivating, setIsActivating] = useState(false);
  const [isDeleting, setIsDeleting] = useState(false);
  const [hasConflict, setHasConflict] = useState(false);
  const [blockingReferences, setBlockingReferences] = useState<BlockingReference[] | null>(null);

  if (skillCategory === undefined || skillCategory === null || id === undefined) {
    return null;
  }

  async function handleUpdate(values: SkillCategoryFormValues) {
    try {
      await updateSkillCategory.mutateAsync({ id: id!, body: { ...values, rowVersion: skillCategory!.rowVersion } });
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
      await deactivateSkillCategory.mutateAsync({ id: id!, body: { reason, rowVersion: skillCategory!.rowVersion } });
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
    await activateSkillCategory.mutateAsync({ id: id!, body: { reason, rowVersion: skillCategory!.rowVersion } });
    setIsActivating(false);
  }

  async function handleDelete() {
    try {
      await deleteSkillCategory.mutateAsync({ id: id!, rowVersion: skillCategory!.rowVersion });
      void navigate("/competency/skill-categories");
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
      title={skillCategory.name}
      subtitle={skillCategory.code}
      actions={
        <Can scopes={["competency:write"]}>
          <Button variant="secondary" onClick={() => setIsEditing(true)}>
            {t("page.common.edit")}
          </Button>
          {skillCategory.isActive ? (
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
        <p className="text-caption text-tertiary">{t("page.competency.skillCategories.description")}</p>
        <p className="text-subhead text-primary">{skillCategory.description ?? "—"}</p>
      </div>

      {isEditing && (
        <SkillCategoryFormDialog
          title={t("page.competency.skillCategories.editTitle")}
          defaultValues={{ ...skillCategory, description: skillCategory.description ?? undefined }}
          onSubmit={handleUpdate}
          onClose={() => setIsEditing(false)}
        />
      )}

      {isDeactivating && (
        <ReasonDialog
          title={t("page.common.deactivate")}
          confirmLabel={t("page.common.confirm")}
          confirmVariant="danger"
          isSubmitting={deactivateSkillCategory.isPending}
          onConfirm={(reason) => void handleDeactivate(reason)}
          onClose={() => setIsDeactivating(false)}
        />
      )}

      {isActivating && (
        <ReasonDialog
          title={t("page.common.activate")}
          confirmLabel={t("page.common.confirm")}
          isSubmitting={activateSkillCategory.isPending}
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
          isSubmitting={deleteSkillCategory.isPending}
          onConfirm={() => void handleDelete()}
          onClose={() => setIsDeleting(false)}
        />
      )}
    </PageShell>
  );
}
