import type { ReactNode } from "react";
import { BrowserRouter, Navigate, Route, Routes } from "react-router";
import { QueryClientProvider } from "@tanstack/react-query";
import { Factory, MapPin, Building2, Workflow, Clock, Briefcase, Users, UserCircle, Layers } from "lucide-react";
import { queryClient } from "@/api/queryClient";
import { SessionProvider } from "@/auth/SessionContext";
import { RequireSession, RequireScopes, RedirectIfSignedIn } from "@/auth/ScopeGuard";
import { SignInScreen } from "@/auth/SignInScreen";
import { AppLayout } from "@/components/layout/AppLayout";
import { HomePage } from "@/routes/HomePage";
import { useSidebarSections, type SidebarSectionConfig } from "@/routes/sidebarSections";
import { PlantListPage } from "@/features/organization/plants/PlantListPage";
import { PlantDetailPage } from "@/features/organization/plants/PlantDetailPage";
import { AreaListPage } from "@/features/organization/areas/AreaListPage";
import { AreaDetailPage } from "@/features/organization/areas/AreaDetailPage";
import { DepartmentListPage } from "@/features/organization/departments/DepartmentListPage";
import { DepartmentDetailPage } from "@/features/organization/departments/DepartmentDetailPage";
import { ProductionLineListPage } from "@/features/organization/production-lines/ProductionLineListPage";
import { ProductionLineDetailPage } from "@/features/organization/production-lines/ProductionLineDetailPage";
import { ShiftListPage } from "@/features/organization/shifts/ShiftListPage";
import { ShiftDetailPage } from "@/features/organization/shifts/ShiftDetailPage";
import { JobPositionListPage } from "@/features/organization/job-positions/JobPositionListPage";
import { JobPositionDetailPage } from "@/features/organization/job-positions/JobPositionDetailPage";
import { EmployeeListPage } from "@/features/people/employees/EmployeeListPage";
import { EmployeeDetailPage } from "@/features/people/employees/EmployeeDetailPage";
import { ProfilePage } from "@/features/people/profile/ProfilePage";
import { SkillCategoryListPage } from "@/features/competency/skill-categories/SkillCategoryListPage";
import { SkillCategoryDetailPage } from "@/features/competency/skill-categories/SkillCategoryDetailPage";

/**
 * Every sidebar section this application registers, appended to by each user story as its
 * screens land.
 */
const SIDEBAR_SECTIONS: SidebarSectionConfig[] = [
  {
    labelKey: "page.organization.sectionLabel",
    requiredScopes: ["org:read"],
    items: [
      { to: "/organization/plants", labelKey: "page.organization.plants.navLabel", icon: Factory },
      { to: "/organization/areas", labelKey: "page.organization.areas.navLabel", icon: MapPin },
      { to: "/organization/departments", labelKey: "page.organization.departments.navLabel", icon: Building2 },
      {
        to: "/organization/production-lines",
        labelKey: "page.organization.productionLines.navLabel",
        icon: Workflow,
      },
      { to: "/organization/shifts", labelKey: "page.organization.shifts.navLabel", icon: Clock },
      { to: "/organization/job-positions", labelKey: "page.organization.jobPositions.navLabel", icon: Briefcase },
    ],
  },
  {
    labelKey: "page.people.sectionLabel",
    requiredScopes: ["people:read"],
    items: [{ to: "/people/employees", labelKey: "page.people.employees.navLabel", icon: Users }],
  },
  {
    labelKey: "page.people.sectionLabel",
    requiredScopes: ["self:read"],
    items: [{ to: "/people/profile", labelKey: "page.people.profile.title", icon: UserCircle }],
  },
  {
    labelKey: "page.competency.sectionLabel",
    requiredScopes: ["competency:read"],
    items: [
      { to: "/competency/skill-categories", labelKey: "page.competency.skillCategories.navLabel", icon: Layers },
    ],
  },
];

function SignedInLayout() {
  const sections = useSidebarSections(SIDEBAR_SECTIONS);
  return <AppLayout sections={sections} />;
}

function OrgRoute({ children }: { children: ReactNode }) {
  return <RequireScopes scopes={["org:read"]}>{children}</RequireScopes>;
}

/** Root application component: providers, routing, and the signed-in shell. */
export function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <SessionProvider>
        <BrowserRouter>
          <Routes>
            <Route
              path="/sign-in"
              element={
                <RedirectIfSignedIn>
                  <SignInScreen />
                </RedirectIfSignedIn>
              }
            />
            <Route
              element={
                <RequireSession>
                  <SignedInLayout />
                </RequireSession>
              }
            >
              <Route path="/" element={<HomePage />} />

              <Route path="/organization/plants" element={<OrgRoute><PlantListPage /></OrgRoute>} />
              <Route path="/organization/plants/:id" element={<OrgRoute><PlantDetailPage /></OrgRoute>} />

              <Route path="/organization/areas" element={<OrgRoute><AreaListPage /></OrgRoute>} />
              <Route path="/organization/areas/:id" element={<OrgRoute><AreaDetailPage /></OrgRoute>} />

              <Route path="/organization/departments" element={<OrgRoute><DepartmentListPage /></OrgRoute>} />
              <Route path="/organization/departments/:id" element={<OrgRoute><DepartmentDetailPage /></OrgRoute>} />

              <Route
                path="/organization/production-lines"
                element={<OrgRoute><ProductionLineListPage /></OrgRoute>}
              />
              <Route
                path="/organization/production-lines/:id"
                element={<OrgRoute><ProductionLineDetailPage /></OrgRoute>}
              />

              <Route path="/organization/shifts" element={<OrgRoute><ShiftListPage /></OrgRoute>} />
              <Route path="/organization/shifts/:id" element={<OrgRoute><ShiftDetailPage /></OrgRoute>} />

              <Route path="/organization/job-positions" element={<OrgRoute><JobPositionListPage /></OrgRoute>} />
              <Route
                path="/organization/job-positions/:id"
                element={<OrgRoute><JobPositionDetailPage /></OrgRoute>}
              />

              <Route
                path="/people/employees"
                element={<RequireScopes scopes={["people:read"]}><EmployeeListPage /></RequireScopes>}
              />
              <Route
                path="/people/employees/:id"
                element={<RequireScopes scopes={["people:read"]}><EmployeeDetailPage /></RequireScopes>}
              />
              <Route
                path="/people/profile"
                element={<RequireScopes scopes={["self:read"]}><ProfilePage /></RequireScopes>}
              />

              <Route
                path="/competency/skill-categories"
                element={<RequireScopes scopes={["competency:read"]}><SkillCategoryListPage /></RequireScopes>}
              />
              <Route
                path="/competency/skill-categories/:id"
                element={<RequireScopes scopes={["competency:read"]}><SkillCategoryDetailPage /></RequireScopes>}
              />
            </Route>
            <Route path="*" element={<Navigate to="/" replace />} />
          </Routes>
        </BrowserRouter>
      </SessionProvider>
    </QueryClientProvider>
  );
}
