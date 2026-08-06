import { useState } from "react";
import { useTranslation } from "react-i18next";
import { useNavigate } from "react-router";
import { Plus } from "lucide-react";
import { iconProps } from "@/design-tokens/icons";
import { PageShell } from "@/components/layout/PageShell";
import { Table } from "@/components/ui/Table";
import { SearchInput } from "@/components/ui/SearchInput";
import { ActiveInactiveFilter } from "@/components/ui/ActiveInactiveFilter";
import { Pagination } from "@/components/ui/Pagination";
import { Button } from "@/components/ui/Button";
import { Can } from "@/auth/ScopeGuard";
import { useCatalogListState } from "@/lib/catalog/useCatalogListState";
import { shiftQueries } from "./shifts.queries";
import type { Shift, ShiftFormValues } from "./shifts.schema";
import { ShiftFormDialog } from "./ShiftFormDialog";

export function ShiftListPage() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const listState = useCatalogListState();
  const { data, isLoading } = shiftQueries.useList(listState.params);
  const createShift = shiftQueries.useCreate();
  const [isCreating, setIsCreating] = useState(false);

  async function handleCreate(values: ShiftFormValues) {
    await createShift.mutateAsync(values);
    setIsCreating(false);
  }

  return (
    <PageShell
      title={t("page.organization.shifts.listTitle")}
      actions={
        <Can scopes={["org:write"]}>
          <Button variant="primary" onClick={() => setIsCreating(true)}>
            <Plus {...iconProps("sm")} />
            {t("page.common.create")}
          </Button>
        </Can>
      }
    >
      <div className="flex flex-wrap items-center gap-3">
        <div className="min-w-64 flex-1">
          <SearchInput
            value={listState.search}
            onChange={listState.updateSearch}
            placeholder={t("page.common.searchPlaceholder")}
          />
        </div>
        <ActiveInactiveFilter
          value={listState.activeFilter}
          onChange={listState.updateActiveFilter}
          labels={{
            all: t("page.common.filterAll"),
            active: t("page.common.filterActive"),
            inactive: t("page.common.filterInactive"),
          }}
        />
      </div>

      {!isLoading && data && (
        <>
          <Table<Shift>
            rows={data.items}
            rowKey={(row) => row.id}
            emptyMessage={t("page.common.emptyList")}
            onRowClick={(row) => void navigate(`/organization/shifts/${row.id}`)}
            columns={[
              { key: "code", header: t("page.organization.shifts.code"), render: (row) => row.code },
              { key: "name", header: t("page.organization.shifts.name"), render: (row) => row.name },
              {
                key: "hours",
                header: `${t("page.organization.shifts.startTime")} – ${t("page.organization.shifts.endTime")}`,
                render: (row) => `${row.startTime.slice(0, 5)} – ${row.endTime.slice(0, 5)}`,
              },
            ]}
          />
          <Pagination
            pageIndex={listState.pageIndex}
            pageSize={50}
            totalCount={data.totalCount}
            onPageIndexChange={listState.setPageIndex}
            previousLabel={t("page.common.previousPage")}
            nextLabel={t("page.common.nextPage")}
            ofLabel={(page, pageCount) => `${page} / ${pageCount}`}
          />
        </>
      )}

      {isCreating && (
        <ShiftFormDialog
          title={t("page.organization.shifts.createTitle")}
          onSubmit={handleCreate}
          onClose={() => setIsCreating(false)}
        />
      )}
    </PageShell>
  );
}
