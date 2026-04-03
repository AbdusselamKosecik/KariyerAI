import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useCredits, useCreditHistory } from '../../hooks/useCompanyApi';
import { Skeleton, TableSkeleton } from '../../components/common/Skeleton';

export default function CreditsPage() {
  const { t } = useTranslation();
  const { data: credits, isLoading: creditsLoading } = useCredits();
  const [page, setPage] = useState(1);
  const { data: history, isLoading: historyLoading } = useCreditHistory({
    page,
  });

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
      <h1 className="text-2xl font-bold text-gray-900">{t('nav.credits')}</h1>

      {/* Credit Summary */}
      {creditsLoading ? (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <Skeleton className="h-28" />
          <Skeleton className="h-28" />
        </div>
      ) : credits ? (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div className="rounded-lg border bg-blue-50 border-blue-200 p-6">
            <p className="text-sm text-blue-600 font-medium">{t('company.listingCredits')}</p>
            <p className="text-3xl font-bold text-blue-800 mt-1">
              {credits.publishingRightsCount}
            </p>
            <p className="text-xs text-blue-500 mt-2">
              {t('company.listingCredits')}
            </p>
          </div>
          <div className="rounded-lg border bg-purple-50 border-purple-200 p-6">
            <p className="text-sm text-purple-600 font-medium">{t('company.aiCredits')}</p>
            <p className="text-3xl font-bold text-purple-800 mt-1">
              {credits.aiCredits}
            </p>
            <p className="text-xs text-purple-500 mt-2">
              {t('ai.remainingCredits')}
            </p>
          </div>
        </div>
      ) : null}

      {/* Credit History */}
      <div>
        <h2 className="text-lg font-semibold text-gray-800 mb-4">
          {t('company.creditHistory')}
        </h2>

        {historyLoading ? (
          <TableSkeleton rows={8} cols={4} />
        ) : !history || history.data.length === 0 ? (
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
                {history.data.map((item) => (
                  <tr
                    key={item.id}
                    className="border-b border-gray-100 hover:bg-gray-50"
                  >
                    <td className="py-3 px-4 text-gray-700">
                      {formatDate(item.createdAt)}
                    </td>
                    <td className="py-3 px-4">
                      <span className="inline-block rounded-full bg-gray-100 px-2.5 py-0.5 text-xs font-semibold text-gray-700">
                        {item.transactionType}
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
        {history && history.totalPages > 1 && (
          <div className="flex items-center justify-center gap-2 pt-4">
            <button
              onClick={() => setPage((p) => Math.max(1, p - 1))}
              disabled={page <= 1}
              className="rounded-lg border border-gray-300 px-3 py-1.5 text-sm font-medium text-gray-700 hover:bg-gray-50 disabled:opacity-40 transition"
            >
              {t('common.previous')}
            </button>
            <span className="text-sm text-gray-600">
              {page} / {history.totalPages}
            </span>
            <button
              onClick={() =>
                setPage((p) => Math.min(history.totalPages, p + 1))
              }
              disabled={page >= history.totalPages}
              className="rounded-lg border border-gray-300 px-3 py-1.5 text-sm font-medium text-gray-700 hover:bg-gray-50 disabled:opacity-40 transition"
            >
              {t('common.next')}
            </button>
          </div>
        )}
      </div>
    </div>
  );
}
