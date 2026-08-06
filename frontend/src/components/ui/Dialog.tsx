import type { ReactNode } from "react";
import { X } from "lucide-react";
import { iconProps } from "@/design-tokens/icons";

/** The one modal dialog primitive used for forms and confirmations across every screen. */
export function Dialog({
  title,
  onClose,
  children,
}: {
  title: string;
  onClose: () => void;
  children: ReactNode;
}) {
  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-primary/40 p-4"
      onClick={onClose}
    >
      <div
        className="max-h-[90vh] w-full max-w-lg overflow-y-auto rounded-2xl border border-subtle bg-surface p-6"
        onClick={(event) => event.stopPropagation()}
      >
        <div className="mb-4 flex items-center justify-between">
          <h2 className="text-title-3 text-primary">{title}</h2>
          <button
            type="button"
            onClick={onClose}
            className="rounded-md p-1 text-tertiary hover:text-primary"
            aria-label="Close"
          >
            <X {...iconProps("sm")} />
          </button>
        </div>
        {children}
      </div>
    </div>
  );
}
