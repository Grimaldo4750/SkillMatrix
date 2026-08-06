import { Dialog } from "./Dialog";
import { Button } from "./Button";

/** A plain yes/no confirmation, used for the hard-delete action, which carries no reason. */
export function ConfirmDialog({
  title,
  message,
  confirmLabel,
  cancelLabel,
  isSubmitting,
  onConfirm,
  onClose,
}: {
  title: string;
  message: string;
  confirmLabel: string;
  cancelLabel: string;
  isSubmitting: boolean;
  onConfirm: () => void;
  onClose: () => void;
}) {
  return (
    <Dialog title={title} onClose={onClose}>
      <p className="text-subhead text-secondary">{message}</p>
      <div className="mt-4 flex justify-end gap-2">
        <Button variant="ghost" onClick={onClose} disabled={isSubmitting}>
          {cancelLabel}
        </Button>
        <Button variant="danger" onClick={onConfirm} disabled={isSubmitting}>
          {confirmLabel}
        </Button>
      </div>
    </Dialog>
  );
}
