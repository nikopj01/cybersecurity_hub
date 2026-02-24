import { useState } from "react";
import type { FormEvent } from "react";
import { NavLink, Outlet, useNavigate } from "react-router-dom";
import { useAuth } from "../../hooks/useAuth";

const links = [
  { to: "/dashboard", label: "Overview" },
  { to: "/articles", label: "Articles" },
  { to: "/cves", label: "CVE Feed" },
  { to: "/tech-stack", label: "Tech Stack" },
  { to: "/alerts", label: "Alerts" },
  { to: "/search-bookmarks", label: "Search" },
];

export function AppShell() {
  const { logout } = useAuth();
  const navigate = useNavigate();
  const [isMobileSidebarOpen, setIsMobileSidebarOpen] = useState(false);
  const [searchQuery, setSearchQuery] = useState("");

  function onSearchSubmit(event: FormEvent) {
    event.preventDefault();
    const value = searchQuery.trim();
    if (!value) {
      return;
    }

    navigate(`/search-bookmarks?query=${encodeURIComponent(value)}`);
  }

  return (
    <div className="min-h-screen bg-slate-900 text-slate-100">
      <aside
        className={`fixed left-0 top-0 z-40 flex h-screen w-64 flex-col border-r border-white/10 bg-slate-950 px-3 py-5 transition-transform sm:translate-x-0 ${
          isMobileSidebarOpen ? "translate-x-0" : "-translate-x-full"
        }`}
      >
        <div className="mb-6 px-2">
          <div className="mb-2 flex items-center gap-2">
            <img src="/vite.svg" alt="Cyber Portal" className="h-7 w-7 rounded-md" />
            <p className="text-xs uppercase tracking-[0.22em] text-lime-300">Cyber Portal</p>
          </div>
          <p className="mt-1 text-sm text-slate-400">Threat Intelligence</p>
        </div>
        <nav className="flex-1">
          <ul className="space-y-2">
              {links.map((link) => (
                <li key={link.to}>
                  <NavLink
                    to={link.to}
                    end={link.to === "/"}
                    onClick={() => setIsMobileSidebarOpen(false)}
                    className={({ isActive }) =>
                      `flex items-center justify-start rounded-xl border px-3 py-2 text-sm font-medium transition ${
                        isActive
                          ? "border-lime-300/70 bg-lime-300 text-slate-950"
                          : "border-white/10 bg-slate-900 text-slate-200 hover:border-lime-300/40 hover:bg-slate-800"
                      }`
                    }
                  >
                    <span>{link.label}</span>
                  </NavLink>
                </li>
              ))}
            </ul>
        </nav>
        <div className="mt-4 space-y-2 border-t border-white/10 pt-4">
          <div className="flex items-center justify-center gap-2 sm:justify-start">
            <NavLink
              to="/alerts"
              title="Inbox"
              className="rounded-lg border border-white/10 bg-slate-900 p-2 text-slate-300 transition hover:border-lime-300/40 hover:text-lime-200"
            >
              <IconInbox />
            </NavLink>
            <NavLink
              to="/tech-stack"
              title="Settings"
              className="rounded-lg border border-white/10 bg-slate-900 p-2 text-slate-300 transition hover:border-lime-300/40 hover:text-lime-200"
            >
              <IconSettings />
            </NavLink>
            <NavLink
              to="/search-bookmarks"
              title="Profile"
              className="rounded-lg border border-white/10 bg-slate-900 p-2 text-slate-300 transition hover:border-lime-300/40 hover:text-lime-200"
            >
              <IconUser />
            </NavLink>
          </div>
          <button
            type="button"
            title="Sign out"
            className="flex w-full items-center justify-center rounded-lg border border-white/10 bg-slate-900 p-2 text-slate-300 transition hover:border-rose-300/50 hover:text-rose-200 sm:justify-start sm:px-3"
            onClick={async () => {
              await logout();
              setIsMobileSidebarOpen(false);
              navigate("/login");
            }}
          >
            <IconLogout />
            <span className="ml-2 hidden text-sm sm:inline">Sign out</span>
          </button>
        </div>
      </aside>
      {isMobileSidebarOpen ? (
        <button
          type="button"
          aria-label="Close sidebar overlay"
          className="fixed inset-0 z-30 bg-slate-950/65 sm:hidden"
          onClick={() => setIsMobileSidebarOpen(false)}
        />
      ) : null}
      <div className="sm:pl-64">
        <div className="mx-auto w-full max-w-7xl px-5 py-6">
          <button
            type="button"
            className="mb-4 inline-flex items-center gap-2 rounded-lg border border-white/10 bg-slate-950 px-3 py-2 text-sm text-slate-200 sm:hidden"
            onClick={() => setIsMobileSidebarOpen(true)}
          >
            <IconMenu />
            Menu
          </button>
          <form className="mb-6 rounded-xl border border-white/10 bg-slate-950 p-3" onSubmit={onSearchSubmit}>
            <div className="flex items-center gap-2">
            <input
              value={searchQuery}
              onChange={(event) => setSearchQuery(event.target.value)}
              placeholder="Search threat intel, CVE ID, source..."
              className="w-full rounded-lg border border-white/10 bg-slate-900 px-4 py-2 text-sm text-slate-100 outline-none ring-lime-300/30 transition focus:ring-2"
            />
              <button
                type="submit"
                className="rounded-lg border border-lime-300/40 bg-lime-300/10 px-3 py-2 text-sm text-lime-200 transition hover:bg-lime-300/20"
              >
                Go
              </button>
            </div>
          </form>
        <main className="space-y-6">
          <Outlet />
        </main>
        </div>
      </div>
    </div>
  );
}

function IconInbox() {
  return (
    <svg width="18" height="18" viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <path d="M4 5h16v10h-5l-2 3h-2l-2-3H4V5Z" stroke="currentColor" strokeWidth="1.6" />
    </svg>
  );
}

function IconSettings() {
  return (
    <svg width="18" height="18" viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <path d="M12 9.5a2.5 2.5 0 1 0 0 5 2.5 2.5 0 0 0 0-5Z" stroke="currentColor" strokeWidth="1.6" />
      <path
        d="m19 12-1.6.7-.2 1.9 1.1 1.6-1.9 1.9-1.6-1.1-1.9.2L12 19l-1.5-.7-1.9-.2-1.6 1.1-1.9-1.9 1.1-1.6-.2-1.9L5 12l.7-1.5.2-1.9-1.1-1.6 1.9-1.9 1.6 1.1 1.9-.2L12 5l1.5.7 1.9.2 1.6-1.1 1.9 1.9-1.1 1.6.2 1.9L19 12Z"
        stroke="currentColor"
        strokeWidth="1.2"
      />
    </svg>
  );
}

function IconUser() {
  return (
    <svg width="18" height="18" viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <circle cx="12" cy="8" r="3" stroke="currentColor" strokeWidth="1.6" />
      <path d="M6 19c1.5-2.7 3.4-4 6-4s4.5 1.3 6 4" stroke="currentColor" strokeWidth="1.6" />
    </svg>
  );
}

function IconLogout() {
  return (
    <svg width="18" height="18" viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <path d="M10 17v2H4V5h6v2" stroke="currentColor" strokeWidth="1.6" />
      <path d="m14 8 4 4-4 4M7 12h11" stroke="currentColor" strokeWidth="1.6" />
    </svg>
  );
}

function IconMenu() {
  return (
    <svg width="18" height="18" viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <path d="M4 7h16M4 12h16M4 17h16" stroke="currentColor" strokeWidth="1.6" />
    </svg>
  );
}
