import { useParams, Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useQuery } from '@tanstack/react-query';
import { fileUrl } from '../../utils/fileUrl';
import api from '../../api/client';
import { Job, WORK_TYPE_MAP } from '../../types';
import { DetailSkeleton } from '../../components/common/Skeleton';
import StatusBadge from '../../components/common/StatusBadge';
import ErrorAlert from '../../components/common/ErrorAlert';

export default function JobDetailPage() {
  const { t } = useTranslation();
  const { id } = useParams<{ id: string }>();

  const { data: job, isLoading, error } = useQuery({
    queryKey: ['jobDetail', id],
    queryFn: async () => {
      const res = await api.get(`/public/jobs/${id}`);
      return res.data as Job;
    },
    enabled: !!id,
  });

  if (isLoading) {
    return (
      <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        <DetailSkeleton />
        <div className="mt-8 space-y-4">
          <div className="animate-pulse bg-gray-200 rounded h-4 w-full" />
          <div className="animate-pulse bg-gray-200 rounded h-4 w-full" />
          <div className="animate-pulse bg-gray-200 rounded h-4 w-5/6" />
          <div className="animate-pulse bg-gray-200 rounded h-4 w-4/6" />
          <div className="animate-pulse bg-gray-200 rounded h-32 w-full mt-6" />
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        <ErrorAlert message={t('job.detailError')} />
        <Link to="/search" className="inline-block mt-4 text-sm text-blue-600 hover:text-blue-700">
          {t('job.backToSearch')}
        </Link>
      </div>
    );
  }

  if (!job) return null;

  return (
    <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      {/* Breadcrumb */}
      <nav className="flex items-center gap-2 text-sm text-gray-500 mb-6">
        <Link to="/" className="hover:text-gray-700">{t('common.home')}</Link>
        <span>/</span>
        <Link to="/search" className="hover:text-gray-700">{t('nav.jobs')}</Link>
        <span>/</span>
        <span className="text-gray-900 truncate max-w-xs">{job.positionTitle}</span>
      </nav>

      {/* Job Image */}
      {job.imageUrl && (
        <div className="mb-6 rounded-lg overflow-hidden border border-gray-200">
          <img src={fileUrl(job.imageUrl)} alt={job.positionTitle} className="w-full max-h-72 object-cover" />
        </div>
      )}

      {/* Header */}
      <div className="bg-white border border-gray-200 rounded-lg p-6 mb-6">
        <div className="flex flex-col md:flex-row md:items-start md:justify-between gap-4">
          <div className="flex items-center gap-4 flex-1">
            {/* Company Logo */}
            {job.companyLogoUrl ? (
              <img src={fileUrl(job.companyLogoUrl)} alt={job.companyName || ''} className="w-14 h-14 rounded-lg object-cover border border-gray-200 flex-shrink-0" />
            ) : (
              <div className="w-14 h-14 rounded-lg bg-blue-100 flex items-center justify-center flex-shrink-0">
                <span className="text-xl font-bold text-blue-600">{job.companyName?.charAt(0) || '?'}</span>
              </div>
            )}
            <div>
              <div className="flex items-center gap-3 mb-1">
                <h1 className="text-2xl font-bold text-gray-900">{job.positionTitle}</h1>
                <StatusBadge status={job.status} />
              </div>
              {job.companyName && (
                <p className="text-lg text-gray-600">{job.companyName}</p>
              )}
              {(job.provinceName || job.districtName) && (
                <p className="text-sm text-gray-500">
                  {[job.districtName, job.provinceName].filter(Boolean).join(', ')}
                </p>
              )}
            </div>
          </div>

          {/* Quality Score */}
          <div className="flex items-center gap-2">
            <div className={`w-12 h-12 rounded-full flex items-center justify-center text-lg font-bold ${
              job.qualityScore >= 80
                ? 'bg-green-100 text-green-700'
                : job.qualityScore >= 50
                ? 'bg-yellow-100 text-yellow-700'
                : 'bg-red-100 text-red-700'
            }`}>
              {job.qualityScore}
            </div>
            <span className="text-xs text-gray-500">{t('job.qualityLabel')}<br />{t('job.qualityScoreLabel')}</span>
          </div>
        </div>

        {/* Meta tags */}
        <div className="mt-4 flex flex-wrap gap-3">
          {job.workType !== undefined && (
            <span className="inline-flex items-center gap-1.5 px-3 py-1.5 bg-blue-50 text-blue-700 text-sm rounded-lg">
              <svg className="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={1.5}>
                <path strokeLinecap="round" strokeLinejoin="round" d="M21 13.255A23.193 23.193 0 0112 15c-3.183 0-6.22-.62-9-1.745M16 6V4a2 2 0 00-2-2h-4a2 2 0 00-2 2v2m4 6h.01M5 20h14a2 2 0 002-2V8a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z" />
              </svg>
              {WORK_TYPE_MAP[job.workType] || t('job.notSpecified')}
            </span>
          )}
          {job.salary && (
            <span className="inline-flex items-center gap-1.5 px-3 py-1.5 bg-green-50 text-green-700 text-sm rounded-lg">
              <svg className="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={1.5}>
                <path strokeLinecap="round" strokeLinejoin="round" d="M12 8c-1.657 0-3 .895-3 2s1.343 2 3 2 3 .895 3 2-1.343 2-3 2m0-8c1.11 0 2.08.402 2.599 1M12 8V7m0 1v8m0 0v1m0-1c-1.11 0-2.08-.402-2.599-1M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
              {job.salary.toLocaleString('tr-TR')} TL
            </span>
          )}
          <span className="inline-flex items-center gap-1.5 px-3 py-1.5 bg-gray-100 text-gray-600 text-sm rounded-lg">
            <svg className="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={1.5}>
              <path strokeLinecap="round" strokeLinejoin="round" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" />
              <path strokeLinecap="round" strokeLinejoin="round" d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z" />
            </svg>
            {job.viewCount} {t('job.views')}
          </span>
        </div>

        {/* Dates */}
        <div className="mt-4 flex flex-wrap gap-4 text-sm text-gray-500">
          {job.publishedAt && (
            <span>
              {t('job.publishLabel')}: {new Date(job.publishedAt).toLocaleDateString('tr-TR')}
            </span>
          )}
          {job.expiresAt && (
            <span>
              {t('job.expiryLabel')}: {new Date(job.expiresAt).toLocaleDateString('tr-TR')}
            </span>
          )}
          <span>
            {t('job.createdLabel')}: {new Date(job.createdAt).toLocaleDateString('tr-TR')}
          </span>
        </div>
      </div>

      {/* Description */}
      <div className="bg-white border border-gray-200 rounded-lg p-6 mb-6">
        <h2 className="text-lg font-semibold text-gray-900 mb-4">{t('job.descriptionTitle')}</h2>
        <div className="prose prose-sm max-w-none text-gray-700 whitespace-pre-wrap">
          {job.description}
        </div>
      </div>

      {/* Benefits */}
      {job.benefits && (
        <div className="bg-white border border-gray-200 rounded-lg p-6 mb-6">
          <h2 className="text-lg font-semibold text-gray-900 mb-4">{t('job.benefitsTitle')}</h2>
          <div className="prose prose-sm max-w-none text-gray-700 whitespace-pre-wrap">
            {job.benefits}
          </div>
        </div>
      )}

      {/* Back */}
      <div className="flex gap-3">
        <Link
          to="/search"
          className="px-4 py-2 border border-gray-300 text-gray-700 text-sm font-medium rounded-lg hover:bg-gray-50 transition-colors"
        >
          {t('job.backToSearch')}
        </Link>
      </div>
    </div>
  );
}
