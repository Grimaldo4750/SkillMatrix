import { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { useTranslation } from "react-i18next";
import { ApiError } from "@/api/client";
import { Dialog } from "@/components/ui/Dialog";
import { Field } from "@/components/ui/Field";
import { Button } from "@/components/ui/Button";
import { ParentSelect } from "@/components/ui/ParentSelect";
import { applyApiFieldErrors } from "@/lib/catalog/applyApiFieldErrors";
import { jobPositionQueries } from "@/features/organization/job-positions/jobPositions.queries";
import { useJobPositionLevels } from "@/features/organization/job-position-levels/jobPositionLevels.queries";
import { productionLineQueries } from "@/features/organization/production-lines/productionLines.queries";
import { shiftQueries } from "@/features/organization/shifts/shifts.queries";
import { employeeFormSchema, type EmployeeFormInput, type EmployeeFormValues } from "./employees.schema";

/**
 * The employee create/edit form. A job position level is picked in two steps — job position,
 * then one of its levels — since levels are a nested resource with no global listing.
 */
export function EmployeeFormDialog({
  title,
  defaultValues,
  defaultJobPositionId,
  requireAssignmentChangeReason,
  onSubmit,
  onClose,
}: {
  title: string;
  defaultValues?: EmployeeFormValues;
  defaultJobPositionId?: string;
  requireAssignmentChangeReason: boolean;
  onSubmit: (values: EmployeeFormValues, assignmentChangeReason?: string) => Promise<void>;
  onClose: () => void;
}) {
  const { t } = useTranslation();
  const [jobPositionId, setJobPositionId] = useState(defaultJobPositionId ?? "");
  const [assignmentChangeReason, setAssignmentChangeReason] = useState("");

  const { data: jobPositions } = jobPositionQueries.useList({ pageSize: 200, isActive: true });
  const { data: levels } = useJobPositionLevels(jobPositionId);
  const { data: productionLines } = productionLineQueries.useList({ pageSize: 200, isActive: true });
  const { data: shifts } = shiftQueries.useList({ pageSize: 200, isActive: true });

  const {
    register,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<EmployeeFormInput, unknown, EmployeeFormValues>({
    resolver: zodResolver(employeeFormSchema),
    defaultValues,
  });

  async function submit(values: EmployeeFormValues) {
    try {
      await onSubmit(values, requireAssignmentChangeReason ? assignmentChangeReason : undefined);
    } catch (error) {
      if (error instanceof ApiError) {
        applyApiFieldErrors(setError, error.errors);
      }
    }
  }

  return (
    <Dialog title={title} onClose={onClose}>
      <form onSubmit={(event) => void handleSubmit(submit)(event)} className="flex flex-col gap-4">
        <Field
          label={t("page.people.employees.employeeNumber")}
          htmlFor="employeeNumber"
          errorKey={errors.employeeNumber?.message}
        >
          <input
            id="employeeNumber"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("employeeNumber")}
          />
        </Field>
        <Field label={t("page.people.employees.firstName")} htmlFor="firstName" errorKey={errors.firstName?.message}>
          <input
            id="firstName"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("firstName")}
          />
        </Field>
        <Field
          label={t("page.people.employees.paternalSurname")}
          htmlFor="paternalSurname"
          errorKey={errors.paternalSurname?.message}
        >
          <input
            id="paternalSurname"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("paternalSurname")}
          />
        </Field>
        <Field
          label={t("page.people.employees.maternalSurname")}
          htmlFor="maternalSurname"
          errorKey={errors.maternalSurname?.message}
        >
          <input
            id="maternalSurname"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("maternalSurname")}
          />
        </Field>
        <Field label={t("page.people.employees.curp")} htmlFor="curp" errorKey={errors.curp?.message}>
          <input
            id="curp"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("curp")}
          />
        </Field>
        <Field label={t("page.people.employees.rfc")} htmlFor="rfc" errorKey={errors.rfc?.message}>
          <input
            id="rfc"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("rfc")}
          />
        </Field>
        <Field
          label={t("page.people.employees.socialSecurityNumber")}
          htmlFor="socialSecurityNumber"
          errorKey={errors.socialSecurityNumber?.message}
        >
          <input
            id="socialSecurityNumber"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("socialSecurityNumber")}
          />
        </Field>
        <Field label={t("page.people.employees.birthDate")} htmlFor="birthDate" errorKey={errors.birthDate?.message}>
          <input
            id="birthDate"
            type="date"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("birthDate")}
          />
        </Field>
        <Field label={t("page.people.employees.hireDate")} htmlFor="hireDate" errorKey={errors.hireDate?.message}>
          <input
            id="hireDate"
            type="date"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("hireDate")}
          />
        </Field>
        <Field
          label={t("page.people.employees.corporateEmail")}
          htmlFor="corporateEmail"
          errorKey={errors.corporateEmail?.message}
        >
          <input
            id="corporateEmail"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("corporateEmail")}
          />
        </Field>

        <Field label={t("page.organization.jobPositions.navLabel")} htmlFor="jobPositionPicker">
          <select
            id="jobPositionPicker"
            value={jobPositionId}
            onChange={(event) => setJobPositionId(event.target.value)}
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
          >
            <option value="">—</option>
            {(jobPositions?.items ?? []).map((jobPosition) => (
              <option key={jobPosition.id} value={jobPosition.id}>
                {jobPosition.name}
              </option>
            ))}
          </select>
        </Field>
        <ParentSelect
          label={t("page.people.employees.jobPositionLevel")}
          htmlFor="jobPositionLevelId"
          errorKey={errors.jobPositionLevelId?.message}
          options={(levels?.items ?? []).map((level) => ({ id: level.id, label: level.name }))}
          registration={register("jobPositionLevelId")}
        />
        <ParentSelect
          label={t("page.people.employees.productionLine")}
          htmlFor="productionLineId"
          errorKey={errors.productionLineId?.message}
          options={(productionLines?.items ?? []).map((line) => ({ id: line.id, label: line.name }))}
          registration={register("productionLineId")}
        />
        <ParentSelect
          label={t("page.people.employees.shift")}
          htmlFor="shiftId"
          errorKey={errors.shiftId?.message}
          options={(shifts?.items ?? []).map((shift) => ({ id: shift.id, label: shift.name }))}
          registration={register("shiftId")}
        />

        {requireAssignmentChangeReason && (
          <Field label={t("page.people.employees.assignmentChangeReason")} htmlFor="assignmentChangeReason">
            <textarea
              id="assignmentChangeReason"
              rows={2}
              value={assignmentChangeReason}
              onChange={(event) => setAssignmentChangeReason(event.target.value)}
              className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            />
          </Field>
        )}

        <div className="flex justify-end gap-2">
          <Button variant="ghost" onClick={onClose} disabled={isSubmitting}>
            {t("page.common.cancel")}
          </Button>
          <Button type="submit" variant="primary" disabled={isSubmitting}>
            {t("page.common.save")}
          </Button>
        </div>
      </form>
    </Dialog>
  );
}
