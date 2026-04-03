import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useMutation } from '@tanstack/react-query';
import api from '../../api/client';
import { useCredits } from '../../hooks/useCompanyApi';
import { Skeleton } from '../../components/common/Skeleton';
import ErrorAlert from '../../components/common/ErrorAlert';
import type { ApiError } from '../../api/client';

export default function AiWizardPage() {
  const { t } = useTranslation();
  const { data: credits, isLoading: creditsLoading } = useCredits();

  const [input, setInput] = useState('');
  const [result, setResult] = useState('');
  const [error, setError] = useState<ApiError | null>(null);

  const editMutation = useMutation({
    mutationFn: async (content: string) => {
      const res = await api.post('/company/ai/edit-content', { content });
      return res.data;
    },
    onSuccess: (data: any) => {
      setResult(data.content || data.Content || '');
      setError(null);
    },
    onError: (err: any) => {
      setError(err as ApiError);
    },
  });

  const handleSubmit = () => {
    if (!input.trim()) return;
    setError(null);
    setResult('');
    editMutation.mutate(input.trim());
  };

  const handleUseResult = () => {
    setInput(result);
    setResult('');
  };

  return (
    <div className="max-w-3xl mx-auto">
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold text-gray-900">{t('ai.editWithAi')}</h1>
        {creditsLoading ? (
          <Skeleton className="h-8 w-32" />
        ) : (
          <div className="flex items-center gap-2 px-3 py-1.5 bg-blue-50 text-blue-700 rounded-lg text-sm font-medium">
            <svg className="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={2}>
              <path strokeLinecap="round" strokeLinejoin="round" d="M13 10V3L4 14h7v7l9-11h-7z" />
            </svg>
            {t('ai.remainingCredits')}: {credits?.aiCredits ?? 0}
          </div>
        )}
      </div>

      {error && (
        <div className="mb-4">
          <ErrorAlert error={error} onClose={() => setError(null)} />
        </div>
      )}

      {/* Input */}
      <div className="bg-white border border-gray-200 rounded-lg p-6 mb-4">
        <label className="block text-sm font-medium text-gray-700 mb-2">
          {t('job.description')}
        </label>
        <textarea
          value={input}
          onChange={(e) => setInput(e.target.value)}
          rows={8}
          placeholder={t('job.descriptionPlaceholder')}
          className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none text-sm resize-none"
        />
        <div className="mt-3 flex justify-end">
          <button
            onClick={handleSubmit}
            disabled={!input.trim() || editMutation.isPending}
            className="px-4 py-2 bg-blue-600 text-white text-sm font-medium rounded-lg hover:bg-blue-700 disabled:opacity-50 disabled:cursor-not-allowed flex items-center gap-2"
          >
            {editMutation.isPending ? (
              <>
                <svg className="w-4 h-4 animate-spin" fill="none" viewBox="0 0 24 24">
                  <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" />
                  <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v4a4 4 0 00-4 4H4z" />
                </svg>
                {t('ai.editingWithAi')}
              </>
            ) : (
              <>
                <svg className="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={2}>
                  <path strokeLinecap="round" strokeLinejoin="round" d="M13 10V3L4 14h7v7l9-11h-7z" />
                </svg>
                {t('ai.editWithAi')}
              </>
            )}
          </button>
        </div>
      </div>

      {/* Result */}
      {result && (
        <div className="bg-green-50 border border-green-200 rounded-lg p-6">
          <div className="flex items-center justify-between mb-3">
            <h3 className="text-sm font-medium text-green-800">{t('ai.editWithAi')} — {t('common.success')}</h3>
            <button
              onClick={handleUseResult}
              className="px-3 py-1.5 bg-green-600 text-white text-xs font-medium rounded-lg hover:bg-green-700"
            >
              {t('common.save')}
            </button>
          </div>
          <div className="text-sm text-green-900 whitespace-pre-wrap bg-white rounded-lg p-4 border border-green-100">
            {result}
          </div>
        </div>
      )}
    </div>
  );
}
