import { useState } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useQuery } from '@tanstack/react-query';
import api from '../../api/client';
import { Job, Lookup, PagedResult, WORK_TYPE_MAP } from '../../types';
import { CardSkeleton } from '../../components/common/Skeleton';
import StatusBadge from '../../components/common/StatusBadge';
import Pagination from '../../components/common/Pagination';
import ErrorAlert from '../../components/common/ErrorAlert';

export default function SearchPage() {
  const { t } = useTranslation();
  const [searchParams, setSearchParams] = useSearchParams();

  const [keyword, setKeyword] = useState(searchParams.get('keyword') || '');
  const [provinceId, setProvinceId] = useState(searchParams.get('provinceId') || '');
  const [workType, setWorkType] = useState(searchParams.get('workType') || '');
  const [page, setPage] = useState(Number(searchParams.get('page')) || 1);

  // Fetch provinces
  const { data: provinces } = useQuery({
    queryKey: ['provinces'],
    queryFn: async () => {
      const res = await api.get('/public/lookups/provinces');
      return res.data as Lookup[];
    },
    staleTime: 5 * 60 * 1000,
  });

  // Search jobs
  const {
    data: result,
    isLoading,
    error,
  } = useQuery({
    queryKey: ['searchJobs', keyword, provinceId, workType, page],
    queryFn: async () => {
      const params: Record<string, any> = { pageNumber: page, pageSize: 12 };
      if (keyword) params.keyword = keyword;
      if (provinceId) params.provinceId = provinceId;
      if (workType) params.workType = workType;
      const res = await api.get('/public/search', { params });
      const d = res.data;
      return {
        data: d.items || d.data || [],
        pageNumber: d.pageNumber ?? d.page ?? 1,
        pageSize: d.pageSize ?? 12,
        totalPages: d.totalPages ?? 1,
        totalRecords: d.totalCount ?? d.totalRecords ?? 0,
      } as PagedResult<Job>;
    },
  });

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    setPage(1);
    const params: Record<string, string> = {};
    if (keyword) params.keyword = keyword;
    if (provinceId) params.provinceId = provinceId;
    if (workType) params.workType = workType;
    setSearchParams(params);
  };

  const handlePageChange = (newPage: number) => {
    setPage(newPage);
    const params: Record<string, string> = {};
    if (keyword) params.keyword = keyword;
    if (provinceId) params.provinceId = provinceId;
    if (workType) params.workType = workType;
    params.page = String(newPage);
    setSearchParams(params);
    window.scrollTo({ top: 0, behavior: 'smooth' });
  };

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <h1 className="text-2xl font-bold text-gray-900 mb-6">{t('search.title')}</h1>

      {/* Search & Filters */}
      <form onSubmit={handleSearch} className="bg-white border border-gray-200 rounded-lg p-4 mb-8">
        <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
          <div className="md:col-span-2">
            <label className="block text-sm font-medium text-gray-700 mb-1">
              {t('search.keyword')}
            </label>
            <input
              type="text"
              value={keyword}
              onChange={(e) => setKeyword(e.target.value)}
              placeholder={t('search.keywordPlaceholder')}
              className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none"
            />
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              {t('job.province')}
            </label>
            <select
              value={provinceId}
              onChange={(e) => setProvinceId(e.target.value)}
              className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none bg-white"
            >
              <option value="">{t('search.allProvinces')}</option>
              {provinces?.map((p) => (
                <option key={p.id} value={p.id}>
                  {p.name}
                </option>
              ))}
            </select>
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              {t('search.workTypeLabel')}
            </label>
            <select
              value={workType}
              onChange={(e) => setWorkType(e.target.value)}
              className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none bg-white"
            >
              <option value="">{t('search.allWorkTypes')}</option>
              {Object.entries(WORK_TYPE_MAP).map(([key, label]) => (
                <option key={key} value={key}>
                  {label}
                </option>
              ))}
            </select>
          </div>
        </div>

        <div className="mt-4 flex items-center justify-between">
          <button
            type="submit"
            className="px-6 py-2 bg-blue-600 text-white text-sm font-medium rounded-lg hover:bg-blue-700 transition-colors"
          >
            {t('common.search')}
          </button>
          {result && (
            <p className="text-sm text-gray-500">
              {result.totalRecords} {t('search.results')}
            </p>
          )}
        </div>
      </form>

      {/* Error */}
      {error && (
        <div className="mb-6">
          <ErrorAlert message={t('search.searchError')} />
        </div>
      )}

      {/* Results */}
      {isLoading ? (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {Array.from({ length: 12 }).map((_, i) => (
            <CardSkeleton key={i} />
          ))}
        </div>
      ) : result && result.data && result.data.length > 0 ? (
        <>
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            {result.data.map((job) => (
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
                <p className="text-xs text-gray-500 mb-3 line-clamp-2">{job.description}</p>
                <div className="flex flex-wrap gap-2 text-xs text-gray-500">
                  {job.provinceName && (
                    <span className="bg-gray-100 px-2 py-0.5 rounded">{job.provinceName}</span>
                  )}
                  {job.districtName && (
                    <span className="bg-gray-100 px-2 py-0.5 rounded">{job.districtName}</span>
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

          <Pagination
            pageNumber={result.pageNumber}
            totalPages={result.totalPages}
            onPageChange={handlePageChange}
          />
        </>
      ) : (
        <div className="text-center py-16">
          <svg
            className="mx-auto h-12 w-12 text-gray-400"
            fill="none"
            viewBox="0 0 24 24"
            stroke="currentColor"
          >
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              strokeWidth={1.5}
              d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"
            />
          </svg>
          <h3 className="mt-4 text-lg font-medium text-gray-900">{t('search.noResultsTitle')}</h3>
          <p className="mt-2 text-sm text-gray-500">
            {t('search.noResultsHint')}
          </p>
        </div>
      )}
    </div>
  );
}
