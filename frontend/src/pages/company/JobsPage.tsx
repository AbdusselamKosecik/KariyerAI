import { useState } from 'react';
import { Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import {
  useCompanyJobs,
  usePublishJob,
  useDeactivateJob,
  useRepublishJob,
} from '../../hooks/useCompanyApi';
import { STATUS_MAP } from '../../types';
import { TableSkeleton } from '../../components/common/Skeleton';

const STATUS_TAB_KEYS: { key: string; status: number | null }[] = [
  { key: 'status.all', status: null },
  { key: 'status.draft', status: 0 },
  { key: 'status.active', status: 1 },
  { key: 'status.passive', status: 2 },
  { key: 'status.expired', status: 3 },
];

export default function JobsPage() {
  const { t } = useTranslation();
  const [activeTab, setActiveTab] = useState<number | null>(null);
  const [page, setPage] = useState(1);

  const { data, isLoading } = useCompanyJobs({
    page,
    status: activeTab,
  });
  const publishJob = usePublishJob();
  const deactivateJob = useDeactivateJob();
  const republishJob = useRepublishJob();

  const handleTabChange = (status: number | null) => {
    setActiveTab(status);
    setPage(1);
  };

  const formatDate = (d?: string) =>
    d ? new Date(d).toLocaleDateString('tr-TR') : '-';

  const STATUS_LABEL_MAP: Record<number, string> = {
    0: t('status.draft'),
    1: t('status.active'),
    2: t('status.passive'),
    3: t('status.expired'),
  };

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-bold text-gray-900">{t('nav.jobs')}</h1>
        <Link
          to="/company/jobs/new"
          className="inline-flex items-center gap-2 rounded-lg bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700 transition"
        >
          <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 4v16m8-8H4" />
          </svg>
          {t('nav.newJob')}
        </Link>
      </div>

      {/* Tabs */}
      <div className="border-b border-gray-200">
        <nav className="flex gap-1 -mb-px">
          {STATUS_TAB_KEYS.map((tab) => (
            <button
              key={tab.key}
              onClick={() => handleTabChange(tab.status)}
              className={`px-4 py-2.5 text-sm font-medium border-b-2 transition ${activeTab === tab.status
                  ? 'border-blue-600 text-blue-600'
                  : 'border-transparent text-gray-500 hover:text-gray-700 hover:border-gray-300'
                }`}
            >
              {t(tab.key)}
            </button>
          ))}
        </nav>
      </div>

      {/* Table */}
      {isLoading ? (
        <TableSkeleton rows={6} cols={6} />
      ) : !data || data.data.length === 0 ? (
        <div className="text-center py-12 text-gray-500">
          {t('job.noJobs')}
        </div>
      ) : (
        <div className="overflow-x-auto">
          <table className="w-full text-sm">
            <thead>
              <tr className="border-b border-gray-200 text-left text-gray-500">
                <th className="py-3 px-4 font-medium">{t('job.position')}</th>
                <th className="py-3 px-4 font-medium">{t('status.active')}</th>
                <th className="py-3 px-4 font-medium">{t('job.qualityScore')}</th>
                <th className="py-3 px-4 font-medium">{t('job.viewCount')}</th>
                <th className="py-3 px-4 font-medium">{t('job.publishDate')}</th>
                <th className="py-3 px-4 font-medium">{t('common.actions')}</th>
              </tr>
            </thead>
            <tbody>
              {data.data.map((job) => {
                const st = STATUS_MAP[job.status] ?? STATUS_MAP[0];
                return (
                  <tr
                    key={job.id}
                    className="border-b border-gray-100 hover:bg-gray-50"
                  >
                    <td className="py-3 px-4">
                      <Link
                        to={`/company/jobs/${job.id}`}
                        className="text-blue-600 hover:underline font-medium"
                      >
                        {job.positionTitle}
                      </Link>
                    </td>
                    <td className="py-3 px-4">
                      <span
                        className={`inline-block rounded-full px-2.5 py-0.5 text-xs font-semibold ${st.color}`}
                      >
                        {STATUS_LABEL_MAP[job.status] ?? st.label}
                      </span>
                    </td>
                    <td className="py-3 px-4">
                      <span className="font-medium">{job.qualityScore}</span>
                      <span className="text-gray-400">/5</span>
                    </td>
                    <td className="py-3 px-4 text-gray-700">{job.viewCount}</td>
                    <td className="py-3 px-4 text-gray-700">
                      {formatDate(job.publishedAt)}
                    </td>
                    <td className="py-3 px-4">
                      <div className="flex gap-2 flex-wrap">
                        {/* Draft: Yayınla, Düzenle */}
                        {job.status === 0 && (
                          <>
                            <button
                              onClick={() => publishJob.mutate(job.id)}
                              disabled={publishJob.isPending}
                              className="rounded bg-green-600 px-3 py-1 text-xs font-medium text-white hover:bg-green-700 disabled:opacity-50 transition"
                            >
                              {t('job.publish')}
                            </button>
                            <Link
                              to={`/company/jobs/${job.id}/edit`}
                              className="rounded bg-gray-100 px-3 py-1 text-xs font-medium text-gray-700 hover:bg-gray-200 transition"
                            >
                              {t('common.edit')}
                            </Link>
                          </>
                        )}
                        {/* Active: Pasife Al */}
                        {job.status === 1 && (
                          <button
                            onClick={() => deactivateJob.mutate(job.id)}
                            disabled={deactivateJob.isPending}
                            className="rounded bg-yellow-500 px-3 py-1 text-xs font-medium text-white hover:bg-yellow-600 disabled:opacity-50 transition"
                          >
                            {t('job.deactivate')}
                          </button>
                        )}
                        {/* Passive: Düzenle, Tekrar Yayınla */}
                        {job.status === 2 && (
                          <>
                            <Link
                              to={`/company/jobs/${job.id}/edit`}
                              className="rounded bg-gray-100 px-3 py-1 text-xs font-medium text-gray-700 hover:bg-gray-200 transition"
                            >
                              {t('common.edit')}
                            </Link>
                            <button
                              onClick={() => republishJob.mutate(job.id)}
                              disabled={republishJob.isPending}
                              className="rounded bg-blue-600 px-3 py-1 text-xs font-medium text-white hover:bg-blue-700 disabled:opacity-50 transition"
                            >
                              {t('job.republish')}
                            </button>
                          </>
                        )}
                        {/* Expired: Tekrar Yayınla */}
                        {job.status === 3 && (
                          <button
                            onClick={() => republishJob.mutate(job.id)}
                            disabled={republishJob.isPending}
                            className="rounded bg-blue-600 px-3 py-1 text-xs font-medium text-white hover:bg-blue-700 disabled:opacity-50 transition"
                          >
                            {t('job.republish')}
                          </button>
                        )}
                      </div>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      )}

      {/* Pagination */}
      {data && data.totalPages > 1 && (
        <div className="flex items-center justify-center gap-2 pt-2">
          <button
            onClick={() => setPage((p) => Math.max(1, p - 1))}
            disabled={page <= 1}
            className="rounded-lg border border-gray-300 px-3 py-1.5 text-sm font-medium text-gray-700 hover:bg-gray-50 disabled:opacity-40 transition"
          >
            {t('common.previous')}
          </button>
          <span className="text-sm text-gray-600">
            {page} / {data.totalPages}
          </span>
          <button
            onClick={() => setPage((p) => Math.min(data.totalPages, p + 1))}
            disabled={page >= data.totalPages}
            className="rounded-lg border border-gray-300 px-3 py-1.5 text-sm font-medium text-gray-700 hover:bg-gray-50 disabled:opacity-40 transition"
          >
            {t('common.next')}
          </button>
        </div>
      )}
    </div>
  );
}
