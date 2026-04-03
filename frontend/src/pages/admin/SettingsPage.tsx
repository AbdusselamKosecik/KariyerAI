import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import {
  useProhibitedWords,
  useAddProhibitedWord,
  useRemoveProhibitedWord,
} from '../../hooks/useAdminApi';
import { Skeleton } from '../../components/common/Skeleton';
import ErrorAlert from '../../components/common/ErrorAlert';

export default function AdminSettingsPage() {
  const { t } = useTranslation();
  const { data: words, isLoading, error } = useProhibitedWords();
  const addWord = useAddProhibitedWord();
  const removeWord = useRemoveProhibitedWord();

  const [newWord, setNewWord] = useState('');

  const handleAdd = async (e: React.FormEvent) => {
    e.preventDefault();
    const trimmed = newWord.trim();
    if (!trimmed) return;
    await addWord.mutateAsync(trimmed);
    setNewWord('');
  };

  const handleRemove = async (id: string) => {
    await removeWord.mutateAsync(id);
  };

  return (
    <div>
      <h1 className="text-2xl font-bold text-gray-900 mb-6">{t('admin.prohibitedWords')}</h1>

      <div className="bg-white rounded-lg border border-gray-200 p-6">
        <h2 className="text-lg font-semibold text-gray-900 mb-4">{t('admin.prohibitedWords')}</h2>
        <p className="text-sm text-gray-500 mb-4">
          {t('admin.prohibitedWords')}
        </p>

        {/* Add Form */}
        <form onSubmit={handleAdd} className="flex gap-2 mb-6">
          <input
            type="text"
            value={newWord}
            onChange={(e) => setNewWord(e.target.value)}
            placeholder={t('admin.wordPlaceholder')}
            className="flex-1 max-w-sm px-3 py-2 border border-gray-300 rounded-lg text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none"
          />
          <button
            type="submit"
            disabled={addWord.isPending || !newWord.trim()}
            className="px-4 py-2 bg-blue-600 text-white rounded-lg text-sm font-medium hover:bg-blue-700 disabled:opacity-50 transition-colors"
          >
            {addWord.isPending ? t('common.loading') : t('common.add')}
          </button>
        </form>

        {addWord.isError && <ErrorAlert message={t('common.error')} />}
        {error && <ErrorAlert message={t('common.error')} />}

        {/* Words List */}
        {isLoading ? (
          <div className="space-y-2">
            {[1, 2, 3, 4, 5].map((i) => (
              <Skeleton key={i} className="h-10 w-full" />
            ))}
          </div>
        ) : (
          <div>
            {!words || words.length === 0 ? (
              <p className="text-sm text-gray-500 py-4">{t('common.noData')}</p>
            ) : (
              <div className="space-y-2">
                {words.map((w: any) => (
                  <div
                    key={w.id || w}
                    className="flex items-center justify-between px-4 py-2.5 bg-gray-50 rounded-lg group"
                  >
                    <span className="text-sm text-gray-900 font-medium">
                      {typeof w === 'string' ? w : w.word}
                    </span>
                    <button
                      onClick={() => handleRemove(typeof w === 'string' ? w : w.id)}
                      disabled={removeWord.isPending}
                      className="text-sm text-red-500 hover:text-red-700 opacity-0 group-hover:opacity-100 transition-opacity font-medium"
                    >
                      {t('common.delete')}
                    </button>
                  </div>
                ))}
              </div>
            )}
          </div>
        )}
      </div>
    </div>
  );
}
