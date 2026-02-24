import { Navigate, Route, Routes } from "react-router-dom";
import { AppShell } from "./components/layout/AppShell";
import { ProtectedRoute } from "./components/layout/ProtectedRoute";
import { AlertsPage } from "./pages/AlertsPage";
import { ArticlesPage } from "./pages/ArticlesPage";
import { ArticleDetailsPage } from "./pages/ArticleDetailsPage";
import { CvesPage } from "./pages/CvesPage";
import { CveDetailsPage } from "./pages/CveDetailsPage";
import { DashboardPage } from "./pages/DashboardPage";
import { LandingPage } from "./pages/LandingPage";
import { LoginPage } from "./pages/LoginPage";
import { RegisterPage } from "./pages/RegisterPage";
import { SearchBookmarksPage } from "./pages/SearchBookmarksPage";
import { TechStackPage } from "./pages/TechStackPage";

function App() {
  return (
    <Routes>
      <Route path="/" element={<LandingPage />} />
      <Route path="/login" element={<LoginPage />} />
      <Route path="/register" element={<RegisterPage />} />
      <Route
        element={
          <ProtectedRoute>
            <AppShell />
          </ProtectedRoute>
        }
      >
        <Route path="/dashboard" element={<DashboardPage />} />
        <Route path="/articles" element={<ArticlesPage />} />
        <Route path="/articles/:id" element={<ArticleDetailsPage />} />
        <Route path="/cves" element={<CvesPage />} />
        <Route path="/cves/:id" element={<CveDetailsPage />} />
        <Route path="/tech-stack" element={<TechStackPage />} />
        <Route path="/alerts" element={<AlertsPage />} />
        <Route path="/search-bookmarks" element={<SearchBookmarksPage />} />
      </Route>
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}

export default App;
