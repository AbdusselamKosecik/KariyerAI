import { useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import {
  useAdminJob,
  useUpdateAdminJob,
  usePublishAdminJob,
  useDeactivateAdminJob,
  useRepublishAdminJob,
} from '../../hooks/useAdminApi';
import { DetailSkeleton, Skeleton } from '../../components/common/Skeleton';
import StatusBadge from '../../components/common/StatusBadge';
import ErrorAlert from '../../components/common/ErrorAlert';
import { WORK_TYPE_MAP } from '../../types';

export default function AdminJobDetailPage() {
  const { t } = useTranslation();
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();

  const { data: job, isLoading, error } = useAdminJob(id);
  const updateJob = useUpdateAdminJob(id);
  const publishJob = usePublishAdminJob();
  const deactivateJob = useDeactivateAdminJob();
  const republishJob = useRepublishAdminJob();

  const [editing, setEditing] = useState(false);
  const [form, setForm] = useState({
    positionTitle: '',
    description: '',
    benefits: '',
    salary: 0,
    workType: 0,
  });

  const startEdit = () => {
    if (job) {
      setForm({
        positionTitle: job.positionTitle,
        description: job.description,
        benefits: job.benefits || '',
        salary: job.salary || 0,
        workType: job.workType || 0,
      });
      setEditing(true);
    }
  };

  const saveEdit = async () => {
    await updateJob.mutateAsync(form);
    setEditing(false);
  };

  if (isLoading) {
    return (
      <div className="space-y-6">
        <Skeleton className="h-8 w-64" />
        <DetailSkeleton />
      </div>
    );
  }

  if (error || !job) {
    return <ErrorAlert message={t('common.error')} />;
  }

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center gap-4">
        <button onClick={() => navigate('/admin/jobs')} className="text-sm text-gray-500 hover:text-gray-700">
          ← {t('nav.jobs')}
        </button>
      </div>

      <div className="flex items-start justify-between">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">{job.positionTitle}</h1>
          <p className="text-sm text-gray-500 mt-1">{job.companyName || '-'}</p>
        </div>
        <StatusBadge status={job.status} />
      </div>

      {/* Action Buttons */}
      <div className="flex gap-2">
        {job.status === 0 && (
          <button
            onClick={() => publishJob.mutateAsync(job.id)}
            disabled={publishJob.isPending}
            className="px-4 py-2 bg-green-600 text-white rounded-lg text-sm font-medium hover:bg-green-700 disabled:opacity-50"
          >
            {publishJob.isPending ? t('common.loading') : t('job.publish')}
          </button>
        )}
        {job.status === 1 && (
          <button
            onClick={() => deactivateJob.mutateAsync(job.id)}
            disabled={deactivateJob.isPending}
            className="px-4 py-2 bg-yellow-600 text-white rounded-lg text-sm font-medium hover:bg-yellow-700 disabled:opacity-50"
          >
            {deactivateJob.isPending ? t('common.loading') : t('job.deactivate')}
          </button>
        )}
        {(job.status === 2 || job.status === 3) && (
          <button
            onClick={() => republishJob.mutateAsync(job.id)}
            disabled={republishJob.isPending}
            className="px-4 py-2 bg-blue-600 text-white rounded-lg text-sm font-medium hover:bg-blue-700 disabled:opacity-50"
          >
            {republishJob.isPending ? t('common.loading') : t('job.republish')}
          </button>
        )}
        {!editing && (
          <button
            onClick={startEdit}
            className="px-4 py-2 border border-gray-300 rounded-lg text-sm font-medium text-gray-700 hover:bg-gray-50"
          >
            {t('common.edit')}
          </button>
        )}
      </div>

      {/* Edit Form or Detail View */}
      {editing ? (
        <div className="bg-white rounded-lg border border-gray-200 p-6 space-y-4">
          <h2 className="text-lg font-semibold text-gray-900">{t('common.edit')}</h2>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">{t('job.position')}</label>
            <input
              type="text"
              value={form.positionTitle}
              onChange={(e) => setForm((p) => ({ ...p, positionTitle: e.target.value }))}
              className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none"
            />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">{t('job.description')}</label>
            <textarea
              rows={6}
              value={form.description}
              onChange={(e) => setForm((p) => ({ ...p, description: e.target.value }))}
              className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none"
            />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">{t('job.benefits')}</label>
            <textarea
              rows={3}
              value={form.benefits}
              onChange={(e) => setForm((p) => ({ ...p, benefits: e.target.value }))}
              className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none"
            />
          </div>
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">{t('job.salary')}</label>
              <input
                type="number"
                value={form.salary}
                onChange={(e) => setForm((p) => ({ ...p, salary: parseInt(e.target.value) || 0 }))}
                className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">{t('job.workType')}</label>
              <select
                value={form.workType}
                onChange={(e) => setForm((p) => ({ ...p, workType: parseInt(e.target.value) }))}
                className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none"
              >
                {Object.entries(WORK_TYPE_MAP).map(([k, v]) => (
                  <option key={k} value={k}>{v}</option>
                ))}
              </select>
            </div>
          </div>
          <div className="flex gap-2">
            <button
              onClick={saveEdit}
              disabled={updateJob.isPending}
              className="px-4 py-2 bg-blue-600 text-white rounded-lg text-sm font-medium hover:bg-blue-700 disabled:opacity-50"
            >
              {updateJob.isPending ? t('common.loading') : t('common.save')}
            </button>
            <button
              onClick={() => setEditing(false)}
              className="px-4 py-2 border border-gray-300 rounded-lg text-sm font-medium text-gray-700 hover:bg-gray-50"
            >
              {t('common.cancel')}
            </button>
          </div>
          {updateJob.isError && <ErrorAlert message={t('common.error')} />}
        </div>
      ) : (
        <div className="bg-white rounded-lg border border-gray-200 p-6">
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6 mb-6">
            <div>
              <p className="text-xs text-gray-500">{t('job.position')}</p>
              <p className="text-sm font-medium text-gray-900">{job.positionTitle}</p>
            </div>
            <div>
              <p className="text-xs text-gray-500">{t('company.name')}</p>
              <p className="text-sm font-medium text-gray-900">{job.companyName || '-'}</p>
            </div>
            <div>
              <p className="text-xs text-gray-500">{t('job.workType')}</p>
              <p className="text-sm font-medium text-gray-900">
                {job.workType !== undefined ? WORK_TYPE_MAP[job.workType] || '-' : '-'}
              </p>
            </div>
            <div>
              <p className="text-xs text-gray-500">{t('job.salary')}</p>
              <p className="text-sm font-medium text-gray-900">
                {job.salary ? `${job.salary.toLocaleString('tr-TR')} TL` : '-'}
              </p>
            </div>
            <div>
              <p className="text-xs text-gray-500">{t('job.qualityScore')}</p>
              <p className="text-sm font-medium text-gray-900">{job.qualityScore}</p>
            </div>
            <div>
              <p className="text-xs text-gray-500">{t('job.viewCount')}</p>
              <p className="text-sm font-medium text-gray-900">{job.viewCount}</p>
            </div>
            <div>
              <p className="text-xs text-gray-500">{t('job.province')}</p>
              <p className="text-sm font-medium text-gray-900">{job.provinceName || '-'}</p>
            </div>
            <div>
              <p className="text-xs text-gray-500">{t('job.district')}</p>
              <p className="text-sm font-medium text-gray-900">{job.districtName || '-'}</p>
            </div>
            <div>
              <p className="text-xs text-gray-500">{t('job.publishDate')}</p>
              <p className="text-sm font-medium text-gray-900">
                {job.publishedAt ? new Date(job.publishedAt).toLocaleDateString('tr-TR') : '-'}
              </p>
            </div>
            <div>
              <p className="text-xs text-gray-500">{t('job.expiryDate')}</p>
              <p className="text-sm font-medium text-gray-900">
                {job.expiresAt ? new Date(job.expiresAt).toLocaleDateString('tr-TR') : '-'}
              </p>
            </div>
            <div>
              <p className="text-xs text-gray-500">{t('job.createdAt')}</p>
              <p className="text-sm font-medium text-gray-900">
                {new Date(job.createdAt).toLocaleDateString('tr-TR')}
              </p>
            </div>
          </div>

          {/* Description */}
          <div className="border-t border-gray-200 pt-4 mb-4">
            <h3 className="text-sm font-semibold text-gray-900 mb-2">{t('job.description')}</h3>
            <div className="text-sm text-gray-700 whitespace-pre-wrap">{job.description}</div>
          </div>

          {/* Benefits */}
          {job.benefits && (
            <div className="border-t border-gray-200 pt-4">
              <h3 className="text-sm font-semibold text-gray-900 mb-2">{t('job.benefits')}</h3>
              <div className="text-sm text-gray-700 whitespace-pre-wrap">{job.benefits}</div>
            </div>
          )}
        </div>
      )}
    </div>
  );
}
