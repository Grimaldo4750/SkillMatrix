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
import { skillCategoryQueries } from "./skillCategories.queries";
import type { SkillCategory, SkillCategoryFormValues } from "./skillCategories.schema";
import { SkillCategoryFormDialog } from "./SkillCategoryFormDialog";

export function SkillCategoryListPage() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const listState = useCatalogListState();
  const { data, isLoading } = skillCategoryQueries.useList(listState.params);
  const createSkillCategory = skillCategoryQueries.useCreate();
  const [isCreating, setIsCreating] = useState(false);

  async function handleCreate(values: SkillCategoryFormValues) {
    await createSkillCategory.mutateAsync(values);
    setIsCreating(false);
  }

  return (
    <PageShell
      title={t("page.competency.skillCategories.listTitle")}
      actions={
        <Can scopes={["competency:write"]}>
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
          <Table<SkillCategory>
            rows={data.items}
            rowKey={(row) => row.id}
            emptyMessage={t("page.common.emptyList")}
            onRowClick={(row) => void navigate(`/competency/skill-categories/${row.id}`)}
            columns={[
              { key: "code", header: t("page.competency.skillCategories.code"), render: (row) => row.code },
              { key: "name", header: t("page.competency.skillCategories.name"), render: (row) => row.name },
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
        <SkillCategoryFormDialog
          title={t("page.competency.skillCategories.createTitle")}
          onSubmit={handleCreate}
          onClose={() => setIsCreating(false)}
        />
      )}
    </PageShell>
  );
}
