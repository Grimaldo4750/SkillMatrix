import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { useTranslation } from "react-i18next";
import { ApiError } from "@/api/client";
import { Dialog } from "@/components/ui/Dialog";
import { Field } from "@/components/ui/Field";
import { Button } from "@/components/ui/Button";
import { applyApiFieldErrors } from "@/lib/catalog/applyApiFieldErrors";
import { plantFormSchema, type PlantFormValues } from "./plants.schema";

const TIME_ZONES = Intl.supportedValuesOf("timeZone");

export function PlantFormDialog({
  title,
  defaultValues,
  onSubmit,
  onClose,
}: {
  title: string;
  defaultValues?: PlantFormValues;
  onSubmit: (values: PlantFormValues) => Promise<void>;
  onClose: () => void;
}) {
  const { t } = useTranslation();
  const {
    register,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<PlantFormValues>({ resolver: zodResolver(plantFormSchema), defaultValues });

  async function submit(values: PlantFormValues) {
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
        <Field label={t("page.organization.plants.code")} htmlFor="code" errorKey={errors.code?.message}>
          <input
            id="code"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("code")}
          />
        </Field>
        <Field label={t("page.organization.plants.name")} htmlFor="name" errorKey={errors.name?.message}>
          <input
            id="name"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("name")}
          />
        </Field>
        <Field
          label={t("page.organization.plants.legalName")}
          htmlFor="legalName"
          errorKey={errors.legalName?.message}
        >
          <input
            id="legalName"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("legalName")}
          />
        </Field>
        <Field label={t("page.organization.plants.rfc")} htmlFor="rfc" errorKey={errors.rfc?.message}>
          <input
            id="rfc"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("rfc")}
          />
        </Field>
        <Field label={t("page.organization.plants.address")} htmlFor="address" errorKey={errors.address?.message}>
          <textarea
            id="address"
            rows={2}
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("address")}
          />
        </Field>
        <Field
          label={t("page.organization.plants.timeZone")}
          htmlFor="timeZoneId"
          errorKey={errors.timeZoneId?.message}
        >
          <select
            id="timeZoneId"
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("timeZoneId")}
          >
            <option value="">—</option>
            {TIME_ZONES.map((zone) => (
              <option key={zone} value={zone}>
                {zone}
              </option>
            ))}
          </select>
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
