import { useState } from "react";
import { NavLink } from "react-router";
import { Menu, X, type LucideIcon } from "lucide-react";
import { iconProps } from "@/design-tokens/icons";

export interface SidebarItem {
  to: string;
  label: string;
  icon: LucideIcon;
}

export interface SidebarSection {
  label: string;
  items: SidebarItem[];
}

/**
 * The application's sole navigation chrome (Principle XI): a persistent drawer on desktop,
 * collapsed to icons, and an overlay drawer on mobile toggled by a floating button. There is
 * no top bar at any viewport width.
 */
export function SidebarDrawer({ sections }: { sections: SidebarSection[] }) {
  const [isCollapsed, setIsCollapsed] = useState(false);
  const [isMobileOpen, setIsMobileOpen] = useState(false);

  return (
    <>
      <button
        type="button"
        className="fixed bottom-6 left-6 z-40 flex h-12 w-12 items-center justify-center rounded-full bg-accent text-accent-contrast shadow-lg md:hidden"
        onClick={() => setIsMobileOpen(true)}
        aria-label="Open navigation"
      >
        <Menu {...iconProps("md")} />
      </button>

      {isMobileOpen && (
        <div className="fixed inset-0 z-50 bg-primary/40 md:hidden" onClick={() => setIsMobileOpen(false)}>
          <nav
            className="h-full w-64 bg-surface p-4"
            onClick={(event) => event.stopPropagation()}
          >
            <button
              type="button"
              className="mb-4 flex h-10 w-10 items-center justify-center rounded-full text-primary"
              onClick={() => setIsMobileOpen(false)}
              aria-label="Close navigation"
            >
              <X {...iconProps("md")} />
            </button>
            <SidebarNav sections={sections} collapsed={false} />
          </nav>
        </div>
      )}

      <nav
        className={`hidden shrink-0 flex-col border-r border-subtle bg-surface p-4 md:flex ${isCollapsed ? "w-20" : "w-64"}`}
      >
        <button
          type="button"
          className="mb-4 self-end rounded-md p-2 text-tertiary hover:text-primary"
          onClick={() => setIsCollapsed((value) => !value)}
          aria-label={isCollapsed ? "Expand navigation" : "Collapse navigation"}
        >
          <Menu {...iconProps("sm")} />
        </button>
        <SidebarNav sections={sections} collapsed={isCollapsed} />
      </nav>
    </>
  );
}

function SidebarNav({ sections, collapsed }: { sections: SidebarSection[]; collapsed: boolean }) {
  return (
    <div className="flex flex-col gap-6 overflow-y-auto">
      {sections.map((section, index) => (
        <div key={`${section.label}-${index}`} className="flex flex-col gap-1">
          {!collapsed && (
            <span className="px-3 text-caption font-medium uppercase tracking-wide text-tertiary">
              {section.label}
            </span>
          )}
          {section.items.map((item) => (
            <NavLink
              key={item.to}
              to={item.to}
              className={({ isActive }) =>
                `flex items-center gap-3 rounded-md px-3 py-2 text-subhead ${
                  isActive ? "bg-canvas text-primary" : "text-secondary hover:bg-canvas hover:text-primary"
                }`
              }
            >
              <item.icon {...iconProps("sm")} />
              {!collapsed && <span>{item.label}</span>}
            </NavLink>
          ))}
        </div>
      ))}
    </div>
  );
}
