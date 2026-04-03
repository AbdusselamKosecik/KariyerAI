import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useAiHistory } from '../../hooks/useCompanyApi';
import { TableSkeleton } from '../../components/common/Skeleton';

export default function AiHistoryPage() {
  const { t } = useTranslation();
  const [page, setPage] = useState(1);
  const { data, isLoading } = useAiHistory({ page });

  const formatDate = (d: string) =>
    new Date(d).toLocaleDateString('tr-TR', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
    });

  return (
    <div className="space-y-6 max-w-4xl">
      <h1 className="text-2xl font-bold text-gray-900">{t('ai.history')}</h1>

      {isLoading ? (
        <TableSkeleton rows={8} cols={4} />
      ) : !data || data.data.length === 0 ? (
        <div className="text-center py-12 text-gray-500">
          {t('common.noData')}
        </div>
      ) : (
        <div className="overflow-x-auto">
          <table className="w-full text-sm">
            <thead>
              <tr className="border-b border-gray-200 text-left text-gray-500">
                <th className="py-3 px-4 font-medium">{t('job.createdAt')}</th>
                <th className="py-3 px-4 font-medium">{t('ai.type')}</th>
                <th className="py-3 px-4 font-medium">{t('ai.credits')}</th>
                <th className="py-3 px-4 font-medium">{t('job.description')}</th>
              </tr>
            </thead>
            <tbody>
              {data.data.map((item) => (
                <tr
                  key={item.id}
                  className="border-b border-gray-100 hover:bg-gray-50"
                >
                  <td className="py-3 px-4 text-gray-700">
                    {formatDate(item.createdAt)}
                  </td>
                  <td className="py-3 px-4">
                    <span className="inline-block rounded-full bg-purple-100 px-2.5 py-0.5 text-xs font-semibold text-purple-800">
                      {item.featureType ?? item.transactionType}
                    </span>
                  </td>
                  <td className="py-3 px-4">
                    <span
                      className={`font-medium ${
                        item.amount < 0 ? 'text-red-600' : 'text-green-600'
                      }`}
                    >
                      {item.amount > 0 ? '+' : ''}
                      {item.amount}
                    </span>
                  </td>
                  <td className="py-3 px-4 text-gray-600">
                    {item.description ?? '-'}
                  </td>
                </tr>
              ))}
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
