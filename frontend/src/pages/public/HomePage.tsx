import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useQuery } from '@tanstack/react-query';
import api from '../../api/client';
import { Job, WORK_TYPE_MAP } from '../../types';
import { CardSkeleton } from '../../components/common/Skeleton';
import StatusBadge from '../../components/common/StatusBadge';

export default function HomePage() {
  const { t } = useTranslation();
  const [keyword, setKeyword] = useState('');
  const navigate = useNavigate();

  const { data: latestJobs, isLoading } = useQuery({
    queryKey: ['latestJobs'],
    queryFn: async () => {
      const res = await api.get('/public/jobs/latest', { params: { count: 6 } });
      return res.data as Job[];
    },
  });

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    navigate(`/search?keyword=${encodeURIComponent(keyword)}`);
  };

  return (
    <div>
      {/* Hero */}
      <section className="bg-gradient-to-br from-blue-600 to-blue-800 text-white">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-20 lg:py-28">
          <div className="max-w-3xl mx-auto text-center">
            <h1 className="text-4xl lg:text-5xl font-bold mb-4">
              {t('home.heroTitleMain')}
              <span className="text-blue-200">{t('home.heroTitleHighlight')}</span>
            </h1>
            <p className="text-lg text-blue-100 mb-8">
              {t('home.heroSubtitleFull')}
            </p>

            <form onSubmit={handleSearch} className="flex gap-2 max-w-xl mx-auto">
              <input
                type="text"
                value={keyword}
                onChange={(e) => setKeyword(e.target.value)}
                placeholder={t('home.searchPlaceholder')}
                className="flex-1 px-4 py-3 rounded-lg text-gray-900 placeholder-gray-400 focus:ring-2 focus:ring-blue-300 outline-none text-sm"
              />
              <button
                type="submit"
                className="px-6 py-3 bg-white text-blue-600 font-medium rounded-lg hover:bg-blue-50 transition-colors text-sm"
              >
                {t('home.searchButton')}
              </button>
            </form>
          </div>
        </div>
      </section>

      {/* Stats */}
      <section className="bg-white border-b border-gray-200">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          <div className="grid grid-cols-3 gap-8 text-center">
            <div>
              <p className="text-2xl font-bold text-blue-600">{t('home.statAiSupported')}</p>
              <p className="text-sm text-gray-500 mt-1">{t('home.statAiDesc')}</p>
            </div>
            <div>
              <p className="text-2xl font-bold text-blue-600">{t('home.statQuality')}</p>
              <p className="text-sm text-gray-500 mt-1">{t('home.statQualityDesc')}</p>
            </div>
            <div>
              <p className="text-2xl font-bold text-blue-600">{t('home.statEasySearch')}</p>
              <p className="text-sm text-gray-500 mt-1">{t('home.statEasySearchDesc')}</p>
            </div>
          </div>
        </div>
      </section>

      {/* Latest Jobs */}
      <section className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
        <div className="flex items-center justify-between mb-6">
          <h2 className="text-2xl font-bold text-gray-900">{t('home.latestJobs')}</h2>
          <Link
            to="/search"
            className="text-sm font-medium text-blue-600 hover:text-blue-700"
          >
            {t('home.viewAll')}
          </Link>
        </div>

        {isLoading ? (
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            {Array.from({ length: 6 }).map((_, i) => (
              <CardSkeleton key={i} />
            ))}
          </div>
        ) : latestJobs && latestJobs.length > 0 ? (
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            {latestJobs.map((job) => (
              <Link
                key={job.id}
                to={`/jobs/${job.id}`}
                className="block bg-white border border-gray-200 rounded-lg p-5 hover:shadow-md hover:border-blue-200 transition-all"
              >
                <div className="flex items-start justify-between mb-3">
                  <h3 className="font-semibold text-gray-900 text-sm line-clamp-2">
                    {job.positionTitle}
                  </h3>
                  <StatusBadge status={job.status} />
                </div>
                {job.companyName && (
                  <p className="text-sm text-gray-600 mb-2">{job.companyName}</p>
                )}
                <div className="flex flex-wrap gap-2 text-xs text-gray-500">
                  {job.provinceName && (
                    <span className="bg-gray-100 px-2 py-0.5 rounded">{job.provinceName}</span>
                  )}
                  {job.workType !== undefined && (
                    <span className="bg-gray-100 px-2 py-0.5 rounded">
                      {WORK_TYPE_MAP[job.workType] || t('job.notSpecified')}
                    </span>
                  )}
                  {job.salary && (
                    <span className="bg-green-50 text-green-700 px-2 py-0.5 rounded">
                      {job.salary.toLocaleString('tr-TR')} TL
                    </span>
                  )}
                </div>
                <div className="mt-3 flex items-center justify-between text-xs text-gray-400">
                  <span>{job.viewCount} {t('job.views')}</span>
                  {job.publishedAt && (
                    <span>{new Date(job.publishedAt).toLocaleDateString('tr-TR')}</span>
                  )}
                </div>
              </Link>
            ))}
          </div>
        ) : (
          <div className="text-center py-12 text-gray-500">
            <p>{t('home.noJobs')}</p>
          </div>
        )}
      </section>

      {/* CTA */}
      <section className="bg-gray-900 text-white">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-16 text-center">
          <h2 className="text-3xl font-bold mb-4">{t('home.ctaTitle')}</h2>
          <p className="text-gray-300 mb-8 max-w-2xl mx-auto">
            {t('home.ctaSubtitle')}
          </p>
          <Link
            to="/register"
            className="inline-block px-8 py-3 bg-blue-600 text-white font-medium rounded-lg hover:bg-blue-700 transition-colors"
          >
            {t('home.ctaButton')}
          </Link>
        </div>
      </section>
    </div>
  );
}
