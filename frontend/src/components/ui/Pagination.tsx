import { ChevronLeft, ChevronRight } from "lucide-react";
import { iconProps } from "@/design-tokens/icons";
import { Button } from "./Button";

/** Page controls for a list screen, matching the `pageIndex`/`pageSize` query contract. */
export function Pagination({
  pageIndex,
  pageSize,
  totalCount,
  onPageIndexChange,
  previousLabel,
  nextLabel,
  ofLabel,
}: {
  pageIndex: number;
  pageSize: number;
  totalCount: number;
  onPageIndexChange: (pageIndex: number) => void;
  previousLabel: string;
  nextLabel: string;
  ofLabel: (page: number, pageCount: number) => string;
}) {
  const pageCount = Math.max(1, Math.ceil(totalCount / pageSize));

  return (
    <div className="flex items-center justify-between gap-4">
      <span className="text-footnote text-secondary">{ofLabel(pageIndex + 1, pageCount)}</span>
      <div className="flex gap-2">
        <Button
          variant="ghost"
          disabled={pageIndex <= 0}
          onClick={() => onPageIndexChange(pageIndex - 1)}
          aria-label={previousLabel}
        >
          <ChevronLeft {...iconProps("sm")} />
        </Button>
        <Button
          variant="ghost"
          disabled={pageIndex + 1 >= pageCount}
          onClick={() => onPageIndexChange(pageIndex + 1)}
          aria-label={nextLabel}
        >
          <ChevronRight {...iconProps("sm")} />
        </Button>
      </div>
    </div>
  );
}
