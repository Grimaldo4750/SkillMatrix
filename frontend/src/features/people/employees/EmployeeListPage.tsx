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
import { useCreateEmployee, useEmployees } from "./employees.queries";
import type { Employee, EmployeeFormValues } from "./employees.schema";
import { EmployeeFormDialog } from "./EmployeeFormDialog";

export function EmployeeListPage() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const listState = useCatalogListState();
  const { data, isLoading } = useEmployees(listState.params);
  const createEmployee = useCreateEmployee();
  const [isCreating, setIsCreating] = useState(false);

  async function handleCreate(values: EmployeeFormValues) {
    await createEmployee.mutateAsync(values);
    setIsCreating(false);
  }

  return (
    <PageShell
      title={t("page.people.employees.listTitle")}
      actions={
        <Can scopes={["people:write"]}>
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
          <Table<Employee>
            rows={data.items}
            rowKey={(row) => row.id}
            emptyMessage={t("page.common.emptyList")}
            onRowClick={(row) => void navigate(`/people/employees/${row.id}`)}
            columns={[
              {
                key: "employeeNumber",
                header: t("page.people.employees.employeeNumber"),
                render: (row) => row.employeeNumber,
              },
              {
                key: "name",
                header: t("page.people.employees.firstName"),
                render: (row) => `${row.firstName} ${row.paternalSurname}`,
              },
              { key: "curp", header: t("page.people.employees.curp"), render: (row) => row.curp },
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
        <EmployeeFormDialog
          title={t("page.people.employees.createTitle")}
          requireAssignmentChangeReason={false}
          onSubmit={handleCreate}
          onClose={() => setIsCreating(false)}
        />
      )}
    </PageShell>
  );
}
