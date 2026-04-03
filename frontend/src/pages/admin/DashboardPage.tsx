import { Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useAdminCompanies, useAdminJobs } from '../../hooks/useAdminApi';
import { Skeleton } from '../../components/common/Skeleton';

export default function AdminDashboardPage() {
  const { t } = useTranslation();
  const { data: companies, isLoading: loadingCompanies } = useAdminCompanies({ page: 1, pageSize: 1 });
  const { data: allJobs, isLoading: loadingAll } = useAdminJobs({ page: 1, pageSize: 1, status: null });
  const { data: activeJobs, isLoading: loadingActive } = useAdminJobs({ page: 1, pageSize: 1, status: 1 });
  const { data: expiredJobs, isLoading: loadingExpired } = useAdminJobs({ page: 1, pageSize: 1, status: 3 });

  const loading = loadingCompanies || loadingAll || loadingActive || loadingExpired;

  const stats = [
    { label: t('admin.totalCompanies'), value: companies?.totalRecords ?? 0, color: 'bg-blue-50 text-blue-700', link: '/admin/companies' },
    { label: t('admin.totalJobs'), value: allJobs?.totalRecords ?? 0, color: 'bg-purple-50 text-purple-700', link: '/admin/jobs' },
    { label: t('admin.activeJobs'), value: activeJobs?.totalRecords ?? 0, color: 'bg-green-50 text-green-700', link: '/admin/jobs' },
    { label: t('admin.expiredJobs'), value: expiredJobs?.totalRecords ?? 0, color: 'bg-red-50 text-red-700', link: '/admin/jobs' },
  ];

  return (
    <div>
      <h1 className="text-2xl font-bold text-gray-900 mb-6">{t('nav.dashboard')}</h1>

      {/* Stats */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4 mb-8">
        {stats.map((stat) =>
          loading ? (
            <div key={stat.label} className="bg-white rounded-lg border border-gray-200 p-6">
              <Skeleton className="h-4 w-24 mb-3" />
              <Skeleton className="h-8 w-16" />
            </div>
          ) : (
            <Link
              key={stat.label}
              to={stat.link}
              className="bg-white rounded-lg border border-gray-200 p-6 hover:shadow-md transition-shadow"
            >
              <p className="text-sm font-medium text-gray-500 mb-1">{stat.label}</p>
              <p className={`text-3xl font-bold ${stat.color} inline-block px-2 py-1 rounded`}>
                {stat.value}
              </p>
            </Link>
          )
        )}
      </div>

      {/* Quick Links */}
      <div className="bg-white rounded-lg border border-gray-200 p-6">
        <h2 className="text-lg font-semibold text-gray-900 mb-4">{t('common.actions')}</h2>
        <div className="flex flex-wrap gap-3">
          <Link
            to="/admin/companies"
            className="px-4 py-2 bg-blue-600 text-white rounded-lg text-sm font-medium hover:bg-blue-700 transition-colors"
          >
            {t('nav.companies')}
          </Link>
          <Link
            to="/admin/jobs"
            className="px-4 py-2 bg-blue-600 text-white rounded-lg text-sm font-medium hover:bg-blue-700 transition-colors"
          >
            {t('nav.jobs')}
          </Link>
          <Link
            to="/admin/settings"
            className="px-4 py-2 bg-gray-600 text-white rounded-lg text-sm font-medium hover:bg-gray-700 transition-colors"
          >
            {t('nav.settings')}
          </Link>
        </div>
      </div>
    </div>
  );
}
