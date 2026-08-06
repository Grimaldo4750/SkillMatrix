import { useState } from "react";
import { useTranslation } from "react-i18next";
import { Plus } from "lucide-react";
import { iconProps } from "@/design-tokens/icons";
import { Table } from "@/components/ui/Table";
import { Button } from "@/components/ui/Button";
import { ReasonDialog } from "@/components/ui/ReasonDialog";
import { ConfirmDialog } from "@/components/ui/ConfirmDialog";
import { Can } from "@/auth/ScopeGuard";
import {
  useActivateJobPositionLevel,
  useCreateJobPositionLevel,
  useDeactivateJobPositionLevel,
  useDeleteJobPositionLevel,
  useJobPositionLevels,
  useUpdateJobPositionLevel,
} from "./jobPositionLevels.queries";
import type { JobPositionLevel, JobPositionLevelFormValues } from "./jobPositionLevels.schema";
import { JobPositionLevelFormDialog } from "./JobPositionLevelFormDialog";

/** The levels of one job position, managed inline from the job position's own detail screen. */
export function JobPositionLevelsSection({ jobPositionId }: { jobPositionId: string }) {
  const { t } = useTranslation();
  const { data: levels } = useJobPositionLevels(jobPositionId);
  const createLevel = useCreateJobPositionLevel(jobPositionId);
  const updateLevel = useUpdateJobPositionLevel(jobPositionId);
  const deactivateLevel = useDeactivateJobPositionLevel(jobPositionId);
  const activateLevel = useActivateJobPositionLevel(jobPositionId);
  const deleteLevel = useDeleteJobPositionLevel(jobPositionId);

  const [isCreating, setIsCreating] = useState(false);
  const [editingLevel, setEditingLevel] = useState<JobPositionLevel | null>(null);
  const [reasonAction, setReasonAction] = useState<{ level: JobPositionLevel; kind: "deactivate" | "activate" } | null>(
    null,
  );
  const [deletingLevel, setDeletingLevel] = useState<JobPositionLevel | null>(null);

  async function handleCreate(values: JobPositionLevelFormValues) {
    await createLevel.mutateAsync(values);
    setIsCreating(false);
  }

  async function handleUpdate(values: JobPositionLevelFormValues) {
    if (editingLevel === null) return;
    await updateLevel.mutateAsync({ id: editingLevel.id, body: { ...values, rowVersion: editingLevel.rowVersion } });
    setEditingLevel(null);
  }

  async function handleReasonConfirm(reason: string) {
    if (reasonAction === null) return;
    const body = { reason, rowVersion: reasonAction.level.rowVersion };
    if (reasonAction.kind === "deactivate") {
      await deactivateLevel.mutateAsync({ id: reasonAction.level.id, body });
    } else {
      await activateLevel.mutateAsync({ id: reasonAction.level.id, body });
    }
    setReasonAction(null);
  }

  async function handleDelete() {
    if (deletingLevel === null) return;
    await deleteLevel.mutateAsync({ id: deletingLevel.id, rowVersion: deletingLevel.rowVersion });
    setDeletingLevel(null);
  }

  return (
    <div className="rounded-2xl border border-subtle bg-surface p-6">
      <div className="mb-4 flex items-center justify-between">
        <h2 className="text-title-3 text-primary">{t("page.organization.jobPositions.levelsTitle")}</h2>
        <Can scopes={["org:write"]}>
          <Button variant="secondary" onClick={() => setIsCreating(true)}>
            <Plus {...iconProps("sm")} />
            {t("page.common.create")}
          </Button>
        </Can>
      </div>

      <Table<JobPositionLevel>
        rows={levels?.items ?? []}
        rowKey={(row) => row.id}
        emptyMessage={t("page.common.emptyList")}
        columns={[
          { key: "ordinal", header: t("page.organization.jobPositionLevels.ordinal"), render: (row) => String(row.ordinal) },
          { key: "code", header: t("page.organization.jobPositionLevels.code"), render: (row) => row.code },
          { key: "name", header: t("page.organization.jobPositionLevels.name"), render: (row) => row.name },
          {
            key: "actions",
            header: "",
            render: (row) => (
              <Can scopes={["org:write"]}>
                <div className="flex gap-2">
                  <Button variant="ghost" onClick={() => setEditingLevel(row)}>
                    {t("page.common.edit")}
                  </Button>
                  {row.isActive ? (
                    <Button variant="ghost" onClick={() => setReasonAction({ level: row, kind: "deactivate" })}>
                      {t("page.common.deactivate")}
                    </Button>
                  ) : (
                    <>
                      <Button variant="ghost" onClick={() => setReasonAction({ level: row, kind: "activate" })}>
                        {t("page.common.activate")}
                      </Button>
                      <Button variant="ghost" onClick={() => setDeletingLevel(row)}>
                        {t("page.common.delete")}
                      </Button>
                    </>
                  )}
                </div>
              </Can>
            ),
          },
        ]}
      />

      {isCreating && (
        <JobPositionLevelFormDialog
          title={t("page.organization.jobPositionLevels.createTitle")}
          onSubmit={handleCreate}
          onClose={() => setIsCreating(false)}
        />
      )}

      {editingLevel !== null && (
        <JobPositionLevelFormDialog
          title={t("page.organization.jobPositionLevels.editTitle")}
          defaultValues={editingLevel}
          onSubmit={handleUpdate}
          onClose={() => setEditingLevel(null)}
        />
      )}

      {reasonAction !== null && (
        <ReasonDialog
          title={t(`page.common.${reasonAction.kind}`)}
          confirmLabel={t("page.common.confirm")}
          confirmVariant={reasonAction.kind === "deactivate" ? "danger" : "primary"}
          isSubmitting={deactivateLevel.isPending || activateLevel.isPending}
          onConfirm={(reason) => void handleReasonConfirm(reason)}
          onClose={() => setReasonAction(null)}
        />
      )}

      {deletingLevel !== null && (
        <ConfirmDialog
          title={t("page.common.deleteConfirmTitle")}
          message={t("page.common.deleteConfirmMessage")}
          confirmLabel={t("page.common.delete")}
          cancelLabel={t("page.common.cancel")}
          isSubmitting={deleteLevel.isPending}
          onConfirm={() => void handleDelete()}
          onClose={() => setDeletingLevel(null)}
        />
      )}
    </div>
  );
}
