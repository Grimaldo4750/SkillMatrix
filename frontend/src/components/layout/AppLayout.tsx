import { Outlet } from "react-router";
import { SidebarDrawer, type SidebarSection } from "./SidebarDrawer";

/** The signed-in application shell: the sidebar drawer plus the routed page content. */
export function AppLayout({ sections }: { sections: SidebarSection[] }) {
  return (
    <div className="flex min-h-screen bg-canvas">
      <SidebarDrawer sections={sections} />
      <main className="flex-1 overflow-y-auto">
        <Outlet />
      </main>
    </div>
  );
}
