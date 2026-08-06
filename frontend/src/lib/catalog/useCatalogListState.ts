import { useMemo, useState } from "react";
import { activeFilterToQueryParam, type ActiveFilterValue } from "@/components/ui/ActiveInactiveFilter";
import type { CatalogListParams } from "./createCatalogQueries";

/** The shared search/pagination/active-filter state every list screen offers (FR-025). */
export function useCatalogListState(parentId?: string) {
  const [pageIndex, setPageIndex] = useState(0);
  const [search, setSearch] = useState("");
  const [activeFilter, setActiveFilter] = useState<ActiveFilterValue>("all");

  const params = useMemo<CatalogListParams>(
    () => ({
      pageIndex,
      pageSize: 50,
      search: search.length > 0 ? search : undefined,
      isActive: activeFilterToQueryParam(activeFilter),
      parentId,
    }),
    [pageIndex, search, activeFilter, parentId],
  );

  function updateSearch(value: string) {
    setSearch(value);
    setPageIndex(0);
  }

  function updateActiveFilter(value: ActiveFilterValue) {
    setActiveFilter(value);
    setPageIndex(0);
  }

  return { pageIndex, setPageIndex, search, updateSearch, activeFilter, updateActiveFilter, params };
}
