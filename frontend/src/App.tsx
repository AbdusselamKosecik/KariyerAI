import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { AuthProvider } from './context/AuthContext';

// Layouts
import PublicLayout from './components/layout/PublicLayout';
import CompanyLayout from './components/layout/CompanyLayout';
import AdminLayout from './components/layout/AdminLayout';

// Auth
import LoginPage from './pages/auth/LoginPage';
import RegisterPage from './pages/auth/RegisterPage';

// Public
import HomePage from './pages/public/HomePage';
import SearchPage from './pages/public/SearchPage';
import JobDetailPage from './pages/public/JobDetailPage';

// Company
import CompanyDashboardPage from './pages/company/DashboardPage';
import CompanyProfilePage from './pages/company/ProfilePage';
import CompanyJobsPage from './pages/company/JobsPage';
import CompanyCreateJobPage from './pages/company/CreateJobPage';
import CompanyEditJobPage from './pages/company/EditJobPage';
import CompanyJobDetailPage from './pages/company/JobDetailPage';
import CompanyAiHistoryPage from './pages/company/AiHistoryPage';
import CompanyCreditsPage from './pages/company/CreditsPage';

// Admin
import AdminDashboardPage from './pages/admin/DashboardPage';
import AdminCompaniesPage from './pages/admin/CompaniesPage';
import AdminCompanyDetailPage from './pages/admin/CompanyDetailPage';
import AdminJobsPage from './pages/admin/JobsPage';
import AdminJobDetailPage from './pages/admin/JobDetailPage';
import AdminSettingsPage from './pages/admin/SettingsPage';

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      staleTime: 30_000,
      retry: 1,
    },
  },
});

function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <AuthProvider>
        <BrowserRouter>
          <Routes>
            {/* Auth */}
            <Route path="/login" element={<LoginPage />} />
            <Route path="/register" element={<RegisterPage />} />

            {/* Public */}
            <Route element={<PublicLayout />}>
              <Route path="/" element={<HomePage />} />
              <Route path="/search" element={<SearchPage />} />
              <Route path="/jobs/:id" element={<JobDetailPage />} />
            </Route>

            {/* Company */}
            <Route path="/company" element={<CompanyLayout />}>
              <Route index element={<Navigate to="dashboard" replace />} />
              <Route path="dashboard" element={<CompanyDashboardPage />} />
              <Route path="profile" element={<CompanyProfilePage />} />
              <Route path="jobs" element={<CompanyJobsPage />} />
              <Route path="jobs/new" element={<CompanyCreateJobPage />} />
              <Route path="jobs/:id" element={<CompanyJobDetailPage />} />
              <Route path="jobs/:id/edit" element={<CompanyEditJobPage />} />
              <Route path="ai/history" element={<CompanyAiHistoryPage />} />
              <Route path="credits" element={<CompanyCreditsPage />} />
            </Route>

            {/* Admin */}
            <Route path="/admin" element={<AdminLayout />}>
              <Route index element={<Navigate to="dashboard" replace />} />
              <Route path="dashboard" element={<AdminDashboardPage />} />
              <Route path="companies" element={<AdminCompaniesPage />} />
              <Route path="companies/:id" element={<AdminCompanyDetailPage />} />
              <Route path="jobs" element={<AdminJobsPage />} />
              <Route path="jobs/:id" element={<AdminJobDetailPage />} />
              <Route path="settings" element={<AdminSettingsPage />} />
            </Route>

            <Route path="*" element={<Navigate to="/" replace />} />
          </Routes>
        </BrowserRouter>
      </AuthProvider>
    </QueryClientProvider>
  );
}

export default App;
