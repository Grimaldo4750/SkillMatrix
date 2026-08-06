import { useTranslation } from "react-i18next";
import { PageShell } from "@/components/layout/PageShell";
import { HeroCard } from "@/components/layout/HeroCard";
import { Table } from "@/components/ui/Table";
import { useSession } from "@/auth/SessionContext";
import { productionLineQueries } from "@/features/organization/production-lines/productionLines.queries";
import { shiftQueries } from "@/features/organization/shifts/shifts.queries";
import { useEmployeeAssignments, useEmployeeById } from "@/features/people/employees/employees.queries";
import type { EmployeeAssignment } from "@/features/people/employees/employees.schema";

/**
 * The self-service view for a session holding only `self:read`: its own employee record and
 * assignment history, with no list and no write actions (FR-015).
 */
export function ProfilePage() {
  const { t } = useTranslation();
  const { session } = useSession();
  const employeeId = session?.employeeId ?? undefined;

  const { data: employee } = useEmployeeById(employeeId);
  const { data: assignments } = useEmployeeAssignments(employeeId);
  const { data: productionLines } = productionLineQueries.useList({ pageSize: 200 });
  const { data: shifts } = shiftQueries.useList({ pageSize: 200 });

  if (employeeId === undefined) {
    return (
      <PageShell title={t("page.people.profile.title")}>
        <p className="text-callout text-secondary">{t("page.common.emptyList")}</p>
      </PageShell>
    );
  }

  if (employee === undefined || employee === null) {
    return null;
  }

  const currentAssignment = assignments?.find((assignment) => assignment.effectiveTo === null);
  const currentProductionLine = productionLines?.items.find((line) => line.id === currentAssignment?.productionLineId);
  const currentShift = shifts?.items.find((shift) => shift.id === currentAssignment?.shiftId);

  return (
    <PageShell title={t("page.people.profile.title")}>
      <HeroCard
        initials={`${employee.firstName[0]}${employee.paternalSurname[0]}`}
        fullName={`${employee.firstName} ${employee.paternalSurname} ${employee.maternalSurname ?? ""}`.trim()}
        subtitle={employee.employeeNumber}
        status={{ label: employee.isActive ? t("page.common.filterActive") : t("page.common.filterInactive"), tone: employee.isActive ? "success" : "warning" }}
        roleContext={[
          ...(currentProductionLine !== undefined
            ? [{ label: t("page.people.employees.productionLine"), value: currentProductionLine.name }]
            : []),
          ...(currentShift !== undefined ? [{ label: t("page.people.employees.shift"), value: currentShift.name }] : []),
        ]}
        metrics={[{ label: t("page.people.employees.hireDate"), value: employee.hireDate }]}
      />

      <div className="rounded-2xl border border-subtle bg-surface p-6">
        <h2 className="mb-4 text-title-3 text-primary">{t("page.people.profile.assignmentHistoryTitle")}</h2>
        <Table<EmployeeAssignment>
          rows={assignments ?? []}
          rowKey={(row) => row.id}
          emptyMessage={t("page.common.emptyList")}
          columns={[
            { key: "from", header: t("page.people.employees.effectiveFrom"), render: (row) => row.effectiveFrom },
            {
              key: "to",
              header: t("page.people.employees.effectiveTo"),
              render: (row) => row.effectiveTo ?? t("page.people.employees.current"),
            },
            {
              key: "line",
              header: t("page.people.employees.productionLine"),
              render: (row) => productionLines?.items.find((line) => line.id === row.productionLineId)?.name ?? "—",
            },
            {
              key: "shift",
              header: t("page.people.employees.shift"),
              render: (row) => shifts?.items.find((shift) => shift.id === row.shiftId)?.name ?? "—",
            },
          ]}
        />
      </div>
    </PageShell>
  );
}
