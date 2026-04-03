import { Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useDashboard } from '../../hooks/useCompanyApi';
import { Skeleton } from '../../components/common/Skeleton';

export default function DashboardPage() {
  const { t } = useTranslation();
  const { data, isLoading } = useDashboard();

  if (isLoading) {
    return (
      <div className="space-y-6">
        <Skeleton className="h-8 w-48" />
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <Skeleton className="h-28" />
          <Skeleton className="h-28" />
        </div>
        <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
          {Array.from({ length: 4 }).map((_, i) => (
            <Skeleton key={i} className="h-24" />
          ))}
        </div>
        <div className="flex gap-4">
          <Skeleton className="h-12 w-36" />
          <Skeleton className="h-12 w-36" />
        </div>
      </div>
    );
  }

  if (!data) return null;

  const statCards = [
    { label: t('status.draft'), value: data.draftCount, color: 'bg-gray-50 border-gray-200 text-gray-700' },
    { label: t('status.active'), value: data.activeCount, color: 'bg-green-50 border-green-200 text-green-700' },
    { label: t('status.passive'), value: data.passiveCount, color: 'bg-yellow-50 border-yellow-200 text-yellow-700' },
    { label: t('status.expired'), value: data.expiredCount, color: 'bg-red-50 border-red-200 text-red-700' },
  ];

  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-bold text-gray-900">{t('nav.dashboard')}</h1>

      {/* Credit Summary */}
      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        <div className="rounded-lg border bg-blue-50 border-blue-200 p-6">
          <p className="text-sm text-blue-600 font-medium">{t('company.listingCredits')}</p>
          <p className="text-3xl font-bold text-blue-800 mt-1">
            {data.publishingRightsCount}
          </p>
        </div>
        <div className="rounded-lg border bg-purple-50 border-purple-200 p-6">
          <p className="text-sm text-purple-600 font-medium">{t('company.aiCredits')}</p>
          <p className="text-3xl font-bold text-purple-800 mt-1">
            {data.aiCredits}
          </p>
        </div>
      </div>

      {/* Stat Cards */}
      <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
        {statCards.map((card) => (
          <div
            key={card.label}
            className={`rounded-lg border p-5 ${card.color}`}
          >
            <p className="text-sm font-medium">{card.label}</p>
            <p className="text-2xl font-bold mt-1">{card.value}</p>
          </div>
        ))}
      </div>

      {/* Quick Links */}
      <div className="flex flex-wrap gap-4">
        <Link
          to="/company/jobs/new"
          className="inline-flex items-center gap-2 rounded-lg bg-blue-600 px-5 py-3 text-sm font-semibold text-white hover:bg-blue-700 transition"
        >
          <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 4v16m8-8H4" />
          </svg>
          {t('nav.newJob')}
        </Link>
      </div>
    </div>
  );
}
