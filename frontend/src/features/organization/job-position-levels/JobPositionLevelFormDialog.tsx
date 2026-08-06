import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { useTranslation } from "react-i18next";
import { ApiError } from "@/api/client";
import { Dialog } from "@/components/ui/Dialog";
import { Field } from "@/components/ui/Field";
import { Button } from "@/components/ui/Button";
import { applyApiFieldErrors } from "@/lib/catalog/applyApiFieldErrors";
import {
  jobPositionLevelFormSchema,
  type JobPositionLevelFormInput,
  type JobPositionLevelFormValues,
} from "./jobPositionLevels.schema";

export function JobPositionLevelFormDialog({
  title,
  defaultValues,
  onSubmit,
  onClose,
}: {
  title: string;
  defaultValues?: JobPositionLevelFormValues;
  onSubmit: (values: JobPositionLevelFormValues) => Promise<void>;
  onClose: () => void;
}) {
  const { t } = useTranslation();
  const {
    register,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<JobPositionLevelFormInput>({
    resolver: zodResolver(jobPositionLevelFormSchema),
    defaultValues: defaultValues && { ...defaultValues, ordinal: String(defaultValues.ordinal) },
  });

  async function submit(values: JobPositionLevelFormInput) {
    try {
      await onSubmit({ ...values, ordinal: Number(values.ordinal) });
    } catch (error) {
      if (error instanceof ApiError) {
        applyApiFieldErrors(setError, error.errors);
      }
    }
  }

  return (
    <Dialog title={title} onClose={onClose}>
      <form onSubmit={(event) => void handleSubmit(submit)(event)} className="flex flex-col gap-4">
        <Field label={t("page.organization.jobPositionLevels.code")} htmlFor="code" errorKey={errors.code?.message}>
          <input
            id="code"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("code")}
          />
        </Field>
        <Field label={t("page.organization.jobPositionLevels.name")} htmlFor="name" errorKey={errors.name?.message}>
          <input
            id="name"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("name")}
          />
        </Field>
        <Field
          label={t("page.organization.jobPositionLevels.ordinal")}
          htmlFor="ordinal"
          errorKey={errors.ordinal?.message}
        >
          <input
            id="ordinal"
            type="number"
            min={1}
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("ordinal")}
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
