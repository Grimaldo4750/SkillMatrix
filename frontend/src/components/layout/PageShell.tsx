import type { ReactNode } from "react";

/**
 * The consistent per-page wrapper: a title, an optional subtitle, an action-button row, and a
 * content slot. Every screen's page-level title and actions live here rather than in a top bar,
 * which this application never has (Principle XI).
 */
export function PageShell({
  title,
  subtitle,
  actions,
  children,
}: {
  title: string;
  subtitle?: string;
  actions?: ReactNode;
  children: ReactNode;
}) {
  return (
    <div className="flex flex-col gap-6 p-6 md:p-8">
      <div className="flex flex-wrap items-start justify-between gap-4">
        <div>
          <h1 className="text-title-1 text-primary">{title}</h1>
          {subtitle !== undefined && <p className="mt-1 text-callout text-secondary">{subtitle}</p>}
        </div>
        {actions !== undefined && <div className="flex items-center gap-2">{actions}</div>}
      </div>
      {children}
    </div>
  );
}
