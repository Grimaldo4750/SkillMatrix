import { Search } from "lucide-react";
import { iconProps } from "@/design-tokens/icons";

/** The search box every list screen offers over its `search` query parameter (FR-025). */
export function SearchInput({
  value,
  onChange,
  placeholder,
}: {
  value: string;
  onChange: (value: string) => void;
  placeholder: string;
}) {
  return (
    <div className="flex items-center gap-2 rounded-lg border border-strong bg-surface px-3 py-2">
      <Search {...iconProps("sm")} className="text-tertiary" />
      <input
        type="text"
        value={value}
        onChange={(event) => onChange(event.target.value)}
        placeholder={placeholder}
        className="w-full bg-transparent text-subhead text-primary outline-none placeholder:text-tertiary"
      />
    </div>
  );
}
