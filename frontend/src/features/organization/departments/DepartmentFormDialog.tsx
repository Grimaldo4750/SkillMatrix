import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { useTranslation } from "react-i18next";
import { ApiError } from "@/api/client";
import { Dialog } from "@/components/ui/Dialog";
import { Field } from "@/components/ui/Field";
import { Button } from "@/components/ui/Button";
import { ParentSelect } from "@/components/ui/ParentSelect";
import { applyApiFieldErrors } from "@/lib/catalog/applyApiFieldErrors";
import { areaQueries } from "@/features/organization/areas/areas.queries";
import { departmentFormSchema, type DepartmentFormValues } from "./departments.schema";

export function DepartmentFormDialog({
  title,
  defaultValues,
  onSubmit,
  onClose,
}: {
  title: string;
  defaultValues?: DepartmentFormValues;
  onSubmit: (values: DepartmentFormValues) => Promise<void>;
  onClose: () => void;
}) {
  const { t } = useTranslation();
  const { data: areas } = areaQueries.useList({ pageSize: 200, isActive: true });
  const {
    register,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<DepartmentFormValues>({ resolver: zodResolver(departmentFormSchema), defaultValues });

  async function submit(values: DepartmentFormValues) {
    try {
      await onSubmit(values);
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
          label={t("page.organization.departments.area")}
          htmlFor="areaId"
          errorKey={errors.areaId?.message}
          options={(areas?.items ?? []).map((area) => ({ id: area.id, label: area.name }))}
          registration={register("areaId")}
        />
        <Field label={t("page.organization.departments.code")} htmlFor="code" errorKey={errors.code?.message}>
          <input
            id="code"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("code")}
          />
        </Field>
        <Field label={t("page.organization.departments.name")} htmlFor="name" errorKey={errors.name?.message}>
          <input
            id="name"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("name")}
          />
        </Field>
        <Field
          label={t("page.organization.departments.description")}
          htmlFor="description"
          errorKey={errors.description?.message}
        >
          <textarea
            id="description"
            rows={2}
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("description")}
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
