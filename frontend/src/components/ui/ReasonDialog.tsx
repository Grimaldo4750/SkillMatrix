import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { useTranslation } from "react-i18next";
import { z } from "zod";
import { catalogReason } from "@/lib/catalogSchema";
import { Dialog } from "./Dialog";
import { Field } from "./Field";
import { Button } from "./Button";

const reasonOnlySchema = z.object({ reason: catalogReason });
type ReasonOnlyValues = z.infer<typeof reasonOnlySchema>;

/**
 * The one reason-prompt dialog every deactivate/activate action (and any other
 * reason-carrying action) reuses, rather than each resource building its own.
 */
export function ReasonDialog({
  title,
  confirmLabel,
  confirmVariant = "primary",
  onConfirm,
  onClose,
  isSubmitting,
}: {
  title: string;
  confirmLabel: string;
  confirmVariant?: "primary" | "danger";
  onConfirm: (reason: string) => void;
  onClose: () => void;
  isSubmitting: boolean;
}) {
  const { t } = useTranslation();
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<ReasonOnlyValues>({ resolver: zodResolver(reasonOnlySchema) });

  return (
    <Dialog title={title} onClose={onClose}>
      <form
        onSubmit={(event) => {
          void handleSubmit((values) => onConfirm(values.reason))(event);
        }}
        className="flex flex-col gap-4"
      >
        <Field label={t("page.common.reasonLabel")} htmlFor="reason" errorKey={errors.reason?.message}>
          <textarea
            id="reason"
            rows={3}
            className="rounded-lg border border-strong bg-surface px-3 py-2 text-subhead text-primary outline-none"
            {...register("reason")}
          />
        </Field>
        <div className="flex justify-end gap-2">
          <Button variant="ghost" onClick={onClose} disabled={isSubmitting}>
            {t("page.common.cancel")}
          </Button>
          <Button type="submit" variant={confirmVariant} disabled={isSubmitting}>
            {confirmLabel}
          </Button>
        </div>
      </form>
    </Dialog>
  );
}
