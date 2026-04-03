import { fileUrl } from '../../utils/fileUrl';
import { useRef } from 'react';
import { useParams, Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import {
  useJobDetail,
  usePublishJob,
  useDeactivateJob,
  useRepublishJob,
  useUploadJobImage,
} from '../../hooks/useCompanyApi';
import { STATUS_MAP, WORK_TYPE_MAP } from '../../types';
import { DetailSkeleton } from '../../components/common/Skeleton';

export default function JobDetailPage() {
  const { t } = useTranslation();
  const { id } = useParams<{ id: string }>();
  const { data: job, isLoading } = useJobDetail(id!);
  const publishJob = usePublishJob();
  const deactivateJob = useDeactivateJob();
  const republishJob = useRepublishJob();
  const uploadImage = useUploadJobImage();
  const fileRef = useRef<HTMLInputElement>(null);

  const formatDate = (d?: string) =>
    d ? new Date(d).toLocaleDateString('tr-TR') : '-';

  const STATUS_LABEL_MAP: Record<number, string> = {
    0: t('status.draft'),
    1: t('status.active'),
    2: t('status.passive'),
    3: t('status.expired'),
  };

  if (isLoading) {
    return (
      <div className="max-w-3xl">
        <DetailSkeleton />
      </div>
    );
  }

  if (!job) {
    return (
      <div className="text-center py-12 text-gray-500">{t('common.noData')}</div>
    );
  }

  const st = STATUS_MAP[job.status] ?? STATUS_MAP[0];

  const handleImageUpload = (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (file) uploadImage.mutate({ id: id!, file });
  };

  return (
    <div className="max-w-3xl space-y-6">
      {/* Header */}
      <div className="flex items-start justify-between">
        <div>
          <Link
            to="/company/jobs"
            className="text-sm text-blue-600 hover:underline mb-2 inline-block"
          >
            &larr; {t('common.back')}
          </Link>
          <h1 className="text-2xl font-bold text-gray-900">
            {job.positionTitle}
          </h1>
          {job.companyName && (
            <p className="text-gray-500 text-sm mt-1">{job.companyName}</p>
          )}
        </div>
        <span
          className={`inline-block rounded-full px-3 py-1 text-xs font-semibold ${st.color}`}
        >
          {STATUS_LABEL_MAP[job.status] ?? st.label}
        </span>
      </div>

      {/* Image */}
      {job.imageUrl && (
        <img
          src={fileUrl(job.imageUrl)}
          alt={t('job.uploadImage')}
          className="w-full rounded-lg object-cover max-h-64 border"
        />
      )}

      {/* Stats Row */}
      <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
        <div className="rounded-lg border p-4">
          <p className="text-xs text-gray-500">{t('job.qualityScore')}</p>
          <p className="text-xl font-bold text-gray-900">
            {job.qualityScore}
            <span className="text-sm text-gray-400 font-normal">/5</span>
          </p>
        </div>
        <div className="rounded-lg border p-4">
          <p className="text-xs text-gray-500">{t('job.viewCount')}</p>
          <p className="text-xl font-bold text-gray-900">{job.viewCount}</p>
        </div>
        <div className="rounded-lg border p-4">
          <p className="text-xs text-gray-500">{t('job.publishDate')}</p>
          <p className="text-sm font-medium text-gray-900">
            {formatDate(job.publishedAt)}
          </p>
        </div>
        <div className="rounded-lg border p-4">
          <p className="text-xs text-gray-500">{t('job.expiryDate')}</p>
          <p className="text-sm font-medium text-gray-900">
            {formatDate(job.expiresAt)}
          </p>
        </div>
      </div>

      {/* Detail Info */}
      <div className="rounded-lg border bg-white p-6 space-y-4">
        <h2 className="text-lg font-semibold text-gray-800">{t('job.description')}</h2>

        <div className="grid grid-cols-2 gap-4 text-sm">
          {job.workType !== undefined && (
            <div>
              <span className="text-gray-500">{t('job.workType')}:</span>{' '}
              <span className="font-medium text-gray-900">
                {WORK_TYPE_MAP[job.workType] ?? '-'}
              </span>
            </div>
          )}
          {job.salary !== undefined && job.salary > 0 && (
            <div>
              <span className="text-gray-500">{t('job.salary')}:</span>{' '}
              <span className="font-medium text-gray-900">
                {job.salary.toLocaleString('tr-TR')} TL
              </span>
            </div>
          )}
          {job.provinceName && (
            <div>
              <span className="text-gray-500">{t('job.province')}:</span>{' '}
              <span className="font-medium text-gray-900">
                {job.provinceName}
              </span>
            </div>
          )}
          {job.districtName && (
            <div>
              <span className="text-gray-500">{t('job.district')}:</span>{' '}
              <span className="font-medium text-gray-900">
                {job.districtName}
              </span>
            </div>
          )}
        </div>

        {job.benefits && (
          <div>
            <p className="text-sm text-gray-500 mb-1">{t('job.benefits')}</p>
            <p className="text-sm text-gray-900">{job.benefits}</p>
          </div>
        )}

        <div>
          <p className="text-sm text-gray-500 mb-1">{t('job.description')}</p>
          <div className="text-sm text-gray-900 whitespace-pre-wrap leading-relaxed">
            {job.description}
          </div>
        </div>
      </div>

      {/* Image Upload */}
      <div className="rounded-lg border bg-white p-6 space-y-3">
        <h3 className="text-sm font-semibold text-gray-800">{t('job.uploadImage')}</h3>
        <div className="flex items-center gap-3">
          <button
            onClick={() => fileRef.current?.click()}
            disabled={uploadImage.isPending}
            className="rounded-lg border border-gray-300 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-50 disabled:opacity-50 transition"
          >
            {uploadImage.isPending ? t('common.loading') : t('common.upload')}
          </button>
          <input
            ref={fileRef}
            type="file"
            accept="image/*"
            className="hidden"
            onChange={handleImageUpload}
          />
          {job.imageUrl && (
            <span className="text-xs text-green-600">{t('common.success')}</span>
          )}
        </div>
      </div>

      {/* Action Buttons */}
      <div className="flex flex-wrap gap-3">
        {job.status === 0 && (
          <>
            <button
              onClick={() => publishJob.mutate(id!)}
              disabled={publishJob.isPending}
              className="rounded-lg bg-green-600 px-5 py-2.5 text-sm font-semibold text-white hover:bg-green-700 disabled:opacity-50 transition"
            >
              {publishJob.isPending ? t('common.loading') : t('job.publish')}
            </button>
            <Link
              to={`/company/jobs/${id}/edit`}
              className="rounded-lg border border-gray-300 px-5 py-2.5 text-sm font-semibold text-gray-700 hover:bg-gray-50 transition"
            >
              {t('common.edit')}
            </Link>
          </>
        )}
        {job.status === 1 && (
          <button
            onClick={() => deactivateJob.mutate(id!)}
            disabled={deactivateJob.isPending}
            className="rounded-lg bg-yellow-500 px-5 py-2.5 text-sm font-semibold text-white hover:bg-yellow-600 disabled:opacity-50 transition"
          >
            {deactivateJob.isPending ? t('common.loading') : t('job.deactivate')}
          </button>
        )}
        {(job.status === 2 || job.status === 3) && (
          <>
            <button
              onClick={() => republishJob.mutate(id!)}
              disabled={republishJob.isPending}
              className="rounded-lg bg-blue-600 px-5 py-2.5 text-sm font-semibold text-white hover:bg-blue-700 disabled:opacity-50 transition"
            >
              {republishJob.isPending ? t('common.loading') : t('job.republish')}
            </button>
            {job.status === 2 && (
              <Link
                to={`/company/jobs/${id}/edit`}
                className="rounded-lg border border-gray-300 px-5 py-2.5 text-sm font-semibold text-gray-700 hover:bg-gray-50 transition"
              >
                {t('common.edit')}
              </Link>
            )}
          </>
        )}
      </div>
    </div>
  );
}
