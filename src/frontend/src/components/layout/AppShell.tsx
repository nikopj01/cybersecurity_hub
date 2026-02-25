import { useState } from "react";
import { NavLink, Outlet, useNavigate } from "react-router-dom";
import { useAuth } from "../../hooks/useAuth";

const links = [
  { to: "/dashboard", label: "Overview", icon: IconOverview },
  { to: "/articles", label: "Articles", icon: IconArticles },
  { to: "/cves", label: "CVE Feed", icon: IconCves },
  { to: "/tech-stack", label: "Tech Stack", icon: IconStack },
  { to: "/alerts", label: "Alerts", icon: IconAlerts },
  { to: "/search-bookmarks", label: "Search", icon: IconSearch },
];

export function AppShell() {
  const { logout } = useAuth();
  const navigate = useNavigate();
  const [isMobileSidebarOpen, setIsMobileSidebarOpen] = useState(false);

  return (
    <div className="min-h-screen bg-slate-950 text-slate-100">
      <aside
        className={`fixed left-0 top-0 z-40 flex h-screen w-72 flex-col border-r border-slate-800 bg-slate-950/95 px-4 py-5 transition-transform sm:translate-x-0 ${
          isMobileSidebarOpen ? "translate-x-0" : "-translate-x-full"
        }`}
      >
        <div className="mb-8">
          <div className="mb-3 flex items-center gap-2">
            <span className="rounded-md border border-lime-400/30 bg-lime-400/10 p-1.5 text-lime-300">
              <IconShield />
            </span>
            <p className="text-sm font-semibold uppercase tracking-[0.24em] text-lime-300">Cyber Portal</p>
          </div>
          <p className="text-xs uppercase tracking-[0.2em] text-slate-500">Threat Intelligence</p>
        </div>

        <nav className="flex-1">
          <ul className="space-y-2">
            {links.map((link) => {
              const Icon = link.icon;
              return (
                <li key={link.to}>
                  <NavLink
                    to={link.to}
                    end={link.to === "/dashboard"}
                    onClick={() => setIsMobileSidebarOpen(false)}
                    className={({ isActive }) =>
                      `group flex items-center gap-3 rounded-lg border-l-2 px-3 py-2.5 text-sm font-medium transition ${
                        isActive
                          ? "border-lime-400 bg-lime-400/10 text-lime-300"
                          : "border-transparent text-slate-300 hover:bg-slate-900 hover:text-slate-100"
                      }`
                    }
                  >
                    <Icon />
                    <span>{link.label}</span>
                  </NavLink>
                </li>
              );
            })}
          </ul>
        </nav>

        <div className="mt-4 space-y-3 border-t border-slate-800 pt-4">
          <div className="flex items-center justify-between rounded-lg border border-slate-800 bg-slate-900/70 px-3 py-2">
            <div className="flex items-center gap-2">
              <span className="inline-flex h-8 w-8 items-center justify-center rounded-full border border-slate-700 bg-slate-800 text-xs font-semibold text-slate-300">
                CP
              </span>
              <div>
                <p className="text-xs font-medium text-slate-200">Analyst</p>
                <p className="text-[11px] text-slate-500">Profile</p>
              </div>
            </div>
            <button
              type="button"
              title="Settings"
              className="rounded-md border border-slate-700 p-1.5 text-slate-400 transition hover:border-lime-400/40 hover:text-lime-300"
            >
              <IconSettings />
            </button>
          </div>

          <button
            type="button"
            title="Sign out"
            className="flex w-full items-center justify-center gap-2 rounded-lg border border-slate-700 bg-slate-900/70 px-3 py-2 text-sm text-slate-300 transition hover:border-rose-400/60 hover:text-rose-200"
            onClick={async () => {
              await logout();
              setIsMobileSidebarOpen(false);
              navigate("/login");
            }}
          >
            <IconLogout />
            <span>Sign out</span>
          </button>
        </div>
      </aside>

      {isMobileSidebarOpen ? (
        <button
          type="button"
          aria-label="Close sidebar overlay"
          className="fixed inset-0 z-30 bg-slate-950/70 sm:hidden"
          onClick={() => setIsMobileSidebarOpen(false)}
        />
      ) : null}

      <div className="sm:pl-72">
        <div className="mx-auto w-full max-w-7xl px-5 py-6">
          <button
            type="button"
            className="mb-4 inline-flex items-center gap-2 rounded-lg border border-slate-700 bg-slate-900 px-3 py-2 text-sm text-slate-200 sm:hidden"
            onClick={() => setIsMobileSidebarOpen(true)}
          >
            <IconMenu />
            Menu
          </button>
          <main className="space-y-6">
            <Outlet />
          </main>
        </div>
      </div>
    </div>
  );
}

function iconClassName() {
  return "h-[18px] w-[18px] shrink-0";
}

function IconShield() {
  return (
    <svg className={iconClassName()} viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <path d="M12 3 5 6v6c0 4.5 3 7.8 7 9 4-1.2 7-4.5 7-9V6l-7-3Z" stroke="currentColor" strokeWidth="1.6" />
    </svg>
  );
}

function IconOverview() {
  return (
    <svg className={iconClassName()} viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <path d="M4 4h7v7H4V4Zm9 0h7v4h-7V4ZM4 13h4v7H4v-7Zm6 3h10v4H10v-4Z" stroke="currentColor" strokeWidth="1.5" />
    </svg>
  );
}

function IconArticles() {
  return (
    <svg className={iconClassName()} viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <path d="M5 5h14v14H5V5Zm3 4h8M8 12h8M8 15h5" stroke="currentColor" strokeWidth="1.5" />
    </svg>
  );
}

function IconCves() {
  return (
    <svg className={iconClassName()} viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <path d="M4 12h6l2-5 4 10 2-5h2" stroke="currentColor" strokeWidth="1.6" />
    </svg>
  );
}

function IconStack() {
  return (
    <svg className={iconClassName()} viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <path d="m12 4 8 4-8 4-8-4 8-4Zm-8 8 8 4 8-4M4 16l8 4 8-4" stroke="currentColor" strokeWidth="1.5" />
    </svg>
  );
}

function IconAlerts() {
  return (
    <svg className={iconClassName()} viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <path d="M12 4a5 5 0 0 0-5 5v4l-2 3h14l-2-3V9a5 5 0 0 0-5-5Zm0 16a2 2 0 0 0 2-2h-4a2 2 0 0 0 2 2Z" stroke="currentColor" strokeWidth="1.5" />
    </svg>
  );
}

function IconSearch() {
  return (
    <svg className={iconClassName()} viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <circle cx="11" cy="11" r="6" stroke="currentColor" strokeWidth="1.6" />
      <path d="m16 16 4 4" stroke="currentColor" strokeWidth="1.6" />
    </svg>
  );
}

function IconSettings() {
  return (
    <svg className={iconClassName()} viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <path d="M12 8.5a3.5 3.5 0 1 0 0 7 3.5 3.5 0 0 0 0-7Z" stroke="currentColor" strokeWidth="1.5" />
      <path d="m19 12-1.8.9-.2 1.9 1.2 1.5-2 2-1.5-1.2-1.9.2L12 20l-1.8-.7-1.9-.2-1.5 1.2-2-2 1.2-1.5-.2-1.9L5 12l.9-1.8.2-1.9-1.2-1.5 2-2 1.5 1.2 1.9-.2L12 4l1.8.7 1.9.2 1.5-1.2 2 2-1.2 1.5.2 1.9L19 12Z" stroke="currentColor" strokeWidth="1.2" />
    </svg>
  );
}

function IconLogout() {
  return (
    <svg className={iconClassName()} viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <path d="M10 17v2H4V5h6v2" stroke="currentColor" strokeWidth="1.6" />
      <path d="m14 8 4 4-4 4M7 12h11" stroke="currentColor" strokeWidth="1.6" />
    </svg>
  );
}

function IconMenu() {
  return (
    <svg className={iconClassName()} viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <path d="M4 7h16M4 12h16M4 17h16" stroke="currentColor" strokeWidth="1.6" />
    </svg>
  );
}
