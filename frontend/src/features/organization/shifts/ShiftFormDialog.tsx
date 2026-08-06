import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { useTranslation } from "react-i18next";
import { ApiError } from "@/api/client";
import { Dialog } from "@/components/ui/Dialog";
import { Field } from "@/components/ui/Field";
import { Button } from "@/components/ui/Button";
import { ParentSelect } from "@/components/ui/ParentSelect";
import { applyApiFieldErrors } from "@/lib/catalog/applyApiFieldErrors";
import { plantQueries } from "@/features/organization/plants/plants.queries";
import { shiftFormSchema, toApiTime, type ShiftFormValues } from "./shifts.schema";

export function ShiftFormDialog({
  title,
  defaultValues,
  onSubmit,
  onClose,
}: {
  title: string;
  defaultValues?: ShiftFormValues;
  onSubmit: (values: ShiftFormValues) => Promise<void>;
  onClose: () => void;
}) {
  const { t } = useTranslation();
  const { data: plants } = plantQueries.useList({ pageSize: 200, isActive: true });
  const {
    register,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<ShiftFormValues>({ resolver: zodResolver(shiftFormSchema), defaultValues });

  async function submit(values: ShiftFormValues) {
    try {
      await onSubmit({ ...values, startTime: toApiTime(values.startTime), endTime: toApiTime(values.endTime) });
    } catch (error) {
      if (error instanceof ApiError) {
        applyApiFieldErrors(setError, error.errors);
      }
    }
  }

  return (
    <Dialog title={title} onClose={onClose}>
      <form onSubmit={(event) => void handleSubmit(submit)(event)} className="flex flex-col gap-4">
        <ParentSelect
          label={t("page.organization.shifts.plant")}
          htmlFor="plantId"
          errorKey={errors.plantId?.message}
          options={(plants?.items ?? []).map((plant) => ({ id: plant.id, label: plant.name }))}
          registration={register("plantId")}
        />
        <Field label={t("page.organization.shifts.code")} htmlFor="code" errorKey={errors.code?.message}>
          <input
            id="code"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("code")}
          />
        </Field>
        <Field label={t("page.organization.shifts.name")} htmlFor="name" errorKey={errors.name?.message}>
          <input
            id="name"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("name")}
          />
        </Field>
        <Field
          label={t("page.organization.shifts.startTime")}
          htmlFor="startTime"
          errorKey={errors.startTime?.message}
        >
          <input
            id="startTime"
            type="time"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("startTime")}
          />
        </Field>
        <Field label={t("page.organization.shifts.endTime")} htmlFor="endTime" errorKey={errors.endTime?.message}>
          <input
            id="endTime"
            type="time"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("endTime")}
          />
        </Field>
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
