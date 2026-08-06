export type ActiveFilterValue = "all" | "active" | "inactive";

/** The active/inactive/all segmented filter every list screen offers (FR-025). */
export function ActiveInactiveFilter({
  value,
  onChange,
  labels,
}: {
  value: ActiveFilterValue;
  onChange: (value: ActiveFilterValue) => void;
  labels: Record<ActiveFilterValue, string>;
}) {
  const options: ActiveFilterValue[] = ["all", "active", "inactive"];

  return (
    <div className="inline-flex rounded-lg border border-strong p-1">
      {options.map((option) => (
        <button
          key={option}
          type="button"
          onClick={() => onChange(option)}
          className={`rounded-md px-3 py-1 text-footnote font-medium ${
            value === option ? "bg-accent text-accent-contrast" : "text-secondary"
          }`}
        >
          {labels[option]}
        </button>
      ))}
    </div>
  );
}

/** Maps the segmented filter value onto the `isActive` query parameter, or omits it for "all". */
export function activeFilterToQueryParam(value: ActiveFilterValue): boolean | undefined {
  if (value === "active") return true;
  if (value === "inactive") return false;
  return undefined;
}
