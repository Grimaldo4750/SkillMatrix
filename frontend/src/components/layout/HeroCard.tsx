import type { ReactNode } from "react";

export interface HeroCardMetric {
  label: string;
  value: string;
}

export type HeroCardStatusTone = "success" | "warning" | "danger" | "info";

/**
 * The one shared identity-summary card, at most one per view (Principle XI). Presents, in
 * order: identity, role context, a status indicator, a metrics row, and actions. Every field
 * beyond identity is optional and simply does not render when absent.
 */
export function HeroCard({
  initials,
  fullName,
  subtitle,
  roleContext,
  status,
  metrics,
  actions,
}: {
  initials: string;
  fullName: string;
  subtitle?: string;
  roleContext?: Array<{ label: string; value: string }>;
  status?: { label: string; tone: HeroCardStatusTone };
  metrics?: HeroCardMetric[];
  actions?: ReactNode;
}) {
  return (
    <div className="flex flex-col gap-4 rounded-2xl border border-subtle bg-surface p-6">
      <div className="flex flex-wrap items-center justify-between gap-4">
        <div className="flex items-center gap-4">
          <div className="flex h-16 w-16 shrink-0 items-center justify-center rounded-full bg-canvas text-title-3 text-primary">
            {initials}
          </div>
          <div>
            <p className="text-title-2 text-primary">{fullName}</p>
            {subtitle !== undefined && <p className="text-subhead text-secondary">{subtitle}</p>}
          </div>
        </div>
        {status !== undefined && (
          <span
            className={`rounded-full px-3 py-1 text-footnote font-medium bg-${status.tone} text-accent-contrast`}
          >
            {status.label}
          </span>
        )}
      </div>

      {roleContext !== undefined && roleContext.length > 0 && (
        <div className="flex flex-wrap gap-x-8 gap-y-2">
          {roleContext.map((item) => (
            <div key={item.label}>
              <p className="text-caption text-tertiary">{item.label}</p>
              <p className="text-subhead text-primary">{item.value}</p>
            </div>
          ))}
        </div>
      )}

      {metrics !== undefined && metrics.length > 0 && (
        <div className="flex flex-wrap gap-6 border-t border-subtle pt-4">
          {metrics.map((metric) => (
            <div key={metric.label}>
              <p className="text-title-3 text-primary">{metric.value}</p>
              <p className="text-caption text-tertiary">{metric.label}</p>
            </div>
          ))}
        </div>
      )}

      {actions !== undefined && <div className="flex flex-wrap items-center gap-2">{actions}</div>}
    </div>
  );
}
