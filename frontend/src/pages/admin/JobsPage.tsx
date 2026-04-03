import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import {
  useAdminJobs,
  usePublishAdminJob,
  useDeactivateAdminJob,
  useRepublishAdminJob,
} from '../../hooks/useAdminApi';
import { TableSkeleton } from '../../components/common/Skeleton';
import StatusBadge from '../../components/common/StatusBadge';
import Pagination from '../../components/common/Pagination';
import ErrorAlert from '../../components/common/ErrorAlert';

const STATUS_TAB_KEYS: { key: string; value: number | null }[] = [
  { key: 'status.all', value: null },
  { key: 'status.draft', value: 0 },
  { key: 'status.active', value: 1 },
  { key: 'status.passive', value: 2 },
  { key: 'status.expired', value: 3 },
];

export default function AdminJobsPage() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const [page, setPage] = useState(1);
  const [statusFilter, setStatusFilter] = useState<number | null>(null);

  const { data, isLoading, error } = useAdminJobs({ page, status: statusFilter });
  const publishJob = usePublishAdminJob();
  const deactivateJob = useDeactivateAdminJob();
  const republishJob = useRepublishAdminJob();

  const handleTabChange = (status: number | null) => {
    setStatusFilter(status);
    setPage(1);
  };

  const handleAction = async (
    action: 'publish' | 'deactivate' | 'republish',
    jobId: string,
    e: React.MouseEvent
  ) => {
    e.stopPropagation();
    if (action === 'publish') await publishJob.mutateAsync(jobId);
    else if (action === 'deactivate') await deactivateJob.mutateAsync(jobId);
    else await republishJob.mutateAsync(jobId);
  };

  return (
    <div>
      <h1 className="text-2xl font-bold text-gray-900 mb-6">{t('nav.jobs')}</h1>

      {/* Status Tabs */}
      <div className="flex gap-1 mb-4 border-b border-gray-200">
        {STATUS_TAB_KEYS.map((tab) => (
          <button
            key={tab.key}
            onClick={() => handleTabChange(tab.value)}
            className={`px-4 py-2 text-sm font-medium border-b-2 transition-colors -mb-px ${
              statusFilter === tab.value
                ? 'border-blue-600 text-blue-600'
                : 'border-transparent text-gray-500 hover:text-gray-700'
            }`}
          >
            {t(tab.key)}
          </button>
        ))}
      </div>

      {error && <ErrorAlert message={t('common.error')} />}

      <div className="bg-white rounded-lg border border-gray-200 overflow-hidden">
        {isLoading ? (
          <div className="p-6">
            <TableSkeleton rows={8} cols={7} />
          </div>
        ) : (
          <div className="overflow-x-auto">
            <table className="min-w-full divide-y divide-gray-200">
              <thead className="bg-gray-50">
                <tr>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    {t('job.position')}
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    {t('company.name')}
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    {t('status.active')}
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    {t('job.qualityScore')}
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    {t('job.viewCount')}
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    {t('job.publishDate')}
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    {t('common.actions')}
                  </th>
                </tr>
              </thead>
              <tbody className="bg-white divide-y divide-gray-200">
                {data?.data.length === 0 && (
                  <tr>
                    <td colSpan={7} className="px-6 py-12 text-center text-sm text-gray-500">
                      {t('common.noData')}
                    </td>
                  </tr>
                )}
                {data?.data.map((j) => (
                  <tr
                    key={j.id}
                    className="hover:bg-gray-50 cursor-pointer"
                    onClick={() => navigate(`/admin/jobs/${j.id}`)}
                  >
                    <td className="px-6 py-4 whitespace-nowrap text-sm font-medium text-gray-900">
                      {j.positionTitle}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                      {(j as any).companyName || '-'}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap">
                      <StatusBadge status={j.status} />
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{j.qualityScore}</td>
                    <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{j.viewCount}</td>
                    <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                      {j.publishedAt ? new Date(j.publishedAt).toLocaleDateString('tr-TR') : '-'}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap">
                      <div className="flex gap-2">
                        {/* Show relevant action based on status */}
                        {j.status === 0 && (
                          <button
                            onClick={(e) => handleAction('publish', j.id, e)}
                            className="text-xs px-2 py-1 rounded bg-green-50 text-green-700 hover:bg-green-100 font-medium"
                          >
                            {t('job.publish')}
                          </button>
                        )}
                        {j.status === 1 && (
                          <button
                            onClick={(e) => handleAction('deactivate', j.id, e)}
                            className="text-xs px-2 py-1 rounded bg-yellow-50 text-yellow-700 hover:bg-yellow-100 font-medium"
                          >
                            {t('job.deactivate')}
                          </button>
                        )}
                        {(j.status === 2 || j.status === 3) && (
                          <button
                            onClick={(e) => handleAction('republish', j.id, e)}
                            className="text-xs px-2 py-1 rounded bg-blue-50 text-blue-700 hover:bg-blue-100 font-medium"
                          >
                            {t('job.republish')}
                          </button>
                        )}
                        <button
                          onClick={(e) => {
                            e.stopPropagation();
                            navigate(`/admin/jobs/${j.id}`);
                          }}
                          className="text-xs px-2 py-1 rounded bg-gray-50 text-gray-700 hover:bg-gray-100 font-medium"
                        >
                          {t('common.edit')}
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>

      {data && (
        <Pagination pageNumber={data.pageNumber} totalPages={data.totalPages} onPageChange={setPage} />
      )}
    </div>
  );
}
