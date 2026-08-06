import { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { useTranslation } from "react-i18next";
import { useParams } from "react-router";
import { ApiError } from "@/api/client";
import { ResponseCode } from "@/api/envelope";
import { PageShell } from "@/components/layout/PageShell";
import { HeroCard } from "@/components/layout/HeroCard";
import { Table } from "@/components/ui/Table";
import { Button } from "@/components/ui/Button";
import { ConflictBanner } from "@/components/ui/ConflictBanner";
import { ReasonDialog } from "@/components/ui/ReasonDialog";
import { Dialog } from "@/components/ui/Dialog";
import { Field } from "@/components/ui/Field";
import { Can } from "@/auth/ScopeGuard";
import { productionLineQueries } from "@/features/organization/production-lines/productionLines.queries";
import { shiftQueries } from "@/features/organization/shifts/shifts.queries";
import {
  useDeactivateEmployee,
  useActivateEmployee,
  useEmployeeAssignments,
  useEmployeeById,
  useTerminateEmployee,
  useUpdateEmployee,
} from "./employees.queries";
import {
  terminateFormSchema,
  type EmployeeAssignment,
  type EmployeeFormValues,
  type TerminateFormValues,
} from "./employees.schema";
import { EmployeeFormDialog } from "./EmployeeFormDialog";

export function EmployeeDetailPage() {
  const { t } = useTranslation();
  const { id } = useParams<{ id: string }>();
  const { data: employee, refetch } = useEmployeeById(id);
  const { data: assignments } = useEmployeeAssignments(id);
  const { data: productionLines } = productionLineQueries.useList({ pageSize: 200 });
  const { data: shifts } = shiftQueries.useList({ pageSize: 200 });
  const updateEmployee = useUpdateEmployee();
  const deactivateEmployee = useDeactivateEmployee();
  const activateEmployee = useActivateEmployee();
  const terminateEmployee = useTerminateEmployee();

  const [isEditing, setIsEditing] = useState(false);
  const [isDeactivating, setIsDeactivating] = useState(false);
  const [isActivating, setIsActivating] = useState(false);
  const [isTerminating, setIsTerminating] = useState(false);
  const [hasConflict, setHasConflict] = useState(false);

  const {
    register: registerTerminate,
    handleSubmit: handleTerminateSubmit,
    formState: { errors: terminateErrors, isSubmitting: isSubmittingTerminate },
  } = useForm<TerminateFormValues>({ resolver: zodResolver(terminateFormSchema) });

  if (employee === undefined || employee === null || id === undefined) {
    return null;
  }

  const currentAssignment = assignments?.find((assignment) => assignment.effectiveTo === null);
  const currentProductionLine = productionLines?.items.find((line) => line.id === currentAssignment?.productionLineId);
  const currentShift = shifts?.items.find((shift) => shift.id === currentAssignment?.shiftId);

  async function handleUpdate(values: EmployeeFormValues, assignmentChangeReason?: string) {
    try {
      await updateEmployee.mutateAsync({
        id: id!,
        body: { ...values, assignmentChangeReason, rowVersion: employee!.rowVersion },
      });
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
    await deactivateEmployee.mutateAsync({ id: id!, body: { reason, rowVersion: employee!.rowVersion } });
    setIsDeactivating(false);
  }

  async function handleActivate(reason: string) {
    await activateEmployee.mutateAsync({ id: id!, body: { reason, rowVersion: employee!.rowVersion } });
    setIsActivating(false);
  }

  async function handleTerminate(values: TerminateFormValues) {
    await terminateEmployee.mutateAsync({ id: id!, body: { ...values, rowVersion: employee!.rowVersion } });
    setIsTerminating(false);
  }

  const status =
    employee.terminationDate !== null
      ? { label: t("page.people.employees.terminated"), tone: "danger" as const }
      : employee.isActive
        ? { label: t("page.common.filterActive"), tone: "success" as const }
        : { label: t("page.common.filterInactive"), tone: "warning" as const };

  return (
    <PageShell title={t("page.people.employees.listTitle")}>
      {hasConflict && (
        <ConflictBanner
          onReload={() => {
            setHasConflict(false);
            void refetch();
          }}
        />
      )}

      <HeroCard
        initials={`${employee.firstName[0]}${employee.paternalSurname[0]}`}
        fullName={`${employee.firstName} ${employee.paternalSurname} ${employee.maternalSurname ?? ""}`.trim()}
        subtitle={employee.employeeNumber}
        status={status}
        roleContext={[
          ...(currentProductionLine !== undefined
            ? [{ label: t("page.people.employees.productionLine"), value: currentProductionLine.name }]
            : []),
          ...(currentShift !== undefined ? [{ label: t("page.people.employees.shift"), value: currentShift.name }] : []),
        ]}
        metrics={[
          { label: t("page.people.employees.hireDate"), value: employee.hireDate },
          ...(employee.terminationDate !== null
            ? [{ label: t("page.people.employees.terminationDate"), value: employee.terminationDate }]
            : []),
        ]}
        actions={
          <Can scopes={["people:write"]}>
            <Button variant="secondary" onClick={() => setIsEditing(true)}>
              {t("page.common.edit")}
            </Button>
            {employee.isActive ? (
              <>
                <Button variant="danger" onClick={() => setIsDeactivating(true)}>
                  {t("page.common.deactivate")}
                </Button>
                {employee.terminationDate === null && (
                  <Button variant="danger" onClick={() => setIsTerminating(true)}>
                    {t("page.people.employees.terminate")}
                  </Button>
                )}
              </>
            ) : (
              employee.terminationDate === null && (
                <Button variant="primary" onClick={() => setIsActivating(true)}>
                  {t("page.common.activate")}
                </Button>
              )
            )}
          </Can>
        }
      />

      <div className="rounded-2xl border border-subtle bg-surface p-6">
        <h2 className="mb-4 text-title-3 text-primary">{t("page.people.employees.assignmentHistoryTitle")}</h2>
        <Table<EmployeeAssignment>
          rows={assignments ?? []}
          rowKey={(row) => row.id}
          emptyMessage={t("page.common.emptyList")}
          columns={[
            { key: "from", header: t("page.people.employees.effectiveFrom"), render: (row) => row.effectiveFrom },
            {
              key: "to",
              header: t("page.people.employees.effectiveTo"),
              render: (row) => row.effectiveTo ?? t("page.people.employees.current"),
            },
            {
              key: "line",
              header: t("page.people.employees.productionLine"),
              render: (row) => productionLines?.items.find((line) => line.id === row.productionLineId)?.name ?? "—",
            },
            {
              key: "shift",
              header: t("page.people.employees.shift"),
              render: (row) => shifts?.items.find((shift) => shift.id === row.shiftId)?.name ?? "—",
            },
          ]}
        />
      </div>

      {isEditing && (
        <EmployeeFormDialog
          title={t("page.people.employees.editTitle")}
          requireAssignmentChangeReason
          defaultValues={{
            employeeNumber: employee.employeeNumber,
            firstName: employee.firstName,
            paternalSurname: employee.paternalSurname,
            maternalSurname: employee.maternalSurname ?? undefined,
            curp: employee.curp,
            rfc: employee.rfc,
            socialSecurityNumber: employee.socialSecurityNumber,
            birthDate: employee.birthDate,
            hireDate: employee.hireDate,
            corporateEmail: employee.corporateEmail ?? undefined,
            jobPositionLevelId: currentAssignment?.jobPositionLevelId ?? "",
            productionLineId: currentAssignment?.productionLineId ?? "",
            shiftId: currentAssignment?.shiftId ?? "",
          }}
          onSubmit={handleUpdate}
          onClose={() => setIsEditing(false)}
        />
      )}

      {isDeactivating && (
        <ReasonDialog
          title={t("page.common.deactivate")}
          confirmLabel={t("page.common.confirm")}
          confirmVariant="danger"
          isSubmitting={deactivateEmployee.isPending}
          onConfirm={(reason) => void handleDeactivate(reason)}
          onClose={() => setIsDeactivating(false)}
        />
      )}

      {isActivating && (
        <ReasonDialog
          title={t("page.common.activate")}
          confirmLabel={t("page.common.confirm")}
          isSubmitting={activateEmployee.isPending}
          onConfirm={(reason) => void handleActivate(reason)}
          onClose={() => setIsActivating(false)}
        />
      )}

      {isTerminating && (
        <Dialog title={t("page.people.employees.terminate")} onClose={() => setIsTerminating(false)}>
          <form
            onSubmit={(event) => {
              void handleTerminateSubmit(handleTerminate)(event);
            }}
            className="flex flex-col gap-4"
          >
            <Field
              label={t("page.people.employees.terminationDate")}
              htmlFor="terminationDate"
              errorKey={terminateErrors.terminationDate?.message}
            >
              <input
                id="terminationDate"
                type="date"
                className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
                {...registerTerminate("terminationDate")}
              />
            </Field>
            <Field
              label={t("page.common.reasonLabel")}
              htmlFor="reason"
              errorKey={terminateErrors.reason?.message}
            >
              <textarea
                id="reason"
                rows={3}
                className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
                {...registerTerminate("reason")}
              />
            </Field>
            <div className="flex justify-end gap-2">
              <Button variant="ghost" onClick={() => setIsTerminating(false)} disabled={isSubmittingTerminate}>
                {t("page.common.cancel")}
              </Button>
              <Button type="submit" variant="danger" disabled={isSubmittingTerminate}>
                {t("page.people.employees.terminate")}
              </Button>
            </div>
          </form>
        </Dialog>
      )}
    </PageShell>
  );
}
