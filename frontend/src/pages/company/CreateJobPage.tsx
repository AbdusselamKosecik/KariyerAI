import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useMutation } from '@tanstack/react-query';
import api from '../../api/client';
import {
  useCreateJob,
  useLookups,
  useDistricts,
} from '../../hooks/useCompanyApi';
import { Skeleton } from '../../components/common/Skeleton';

export default function CreateJobPage() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const createJob = useCreateJob();
  const aiEdit = useMutation({
    mutationFn: async (data: { positionTitle: string; description: string; benefits?: string; workType?: string; salary?: number }) => {
      const res = await api.post('/company/ai/edit-content', data);
      return res.data;
    },
  });
  const { provinces, positions, benefits, workTypes, isLoading: lookupsLoading } = useLookups();

  const [form, setForm] = useState({
    positionTitle: '',
    description: '',
    benefits: '',
    workType: '' as string | number,
    salary: '' as string | number,
    provinceId: '' as string | number,
    districtId: '' as string | number,
  });

  const { data: districts } = useDistricts(form.provinceId || null);

  const handleChange = (
    e: React.ChangeEvent<
      HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement
    >,
  ) => {
    const { name, value } = e.target;
    setForm((p) => ({
      ...p,
      [name]: value,
      ...(name === 'provinceId' ? { districtId: '' } : {}),
    }));
  };

  const handleSave = async () => {
    await createJob.mutateAsync({
      positionTitle: form.positionTitle,
      description: form.description,
      benefits: form.benefits || undefined,
      workType: form.workType ? Number(form.workType) : undefined,
      salary: form.salary ? Number(form.salary) : undefined,
    } as any);
    navigate('/company/jobs');
  };

  if (lookupsLoading) {
    return (
      <div className="space-y-4 max-w-4xl">
        <Skeleton className="h-8 w-48" />
        {Array.from({ length: 6 }).map((_, i) => (
          <Skeleton key={i} className="h-10 w-full" />
        ))}
      </div>
    );
  }

  return (
    <div className="flex gap-6 max-w-5xl">
      {/* Form */}
      <div className="flex-1 space-y-5">
        <h1 className="text-2xl font-bold text-gray-900">{t('nav.newJob')}</h1>

        <div>
          <label className="block text-sm font-medium text-gray-700 mb-1">
            {t('job.position')}
          </label>
          <select
            name="positionTitle"
            value={form.positionTitle}
            onChange={handleChange}
            className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          >
            <option value="">{t('job.selectPosition')}</option>
            {positions.map((p) => (
              <option key={p.id} value={p.name}>
                {p.name}
              </option>
            ))}
          </select>
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700 mb-1">
            {t('job.description')}
          </label>
          <textarea
            name="description"
            rows={6}
            value={form.description}
            onChange={handleChange}
            className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          />
          {form.description.length >= 10 && form.positionTitle && (
            <button
              type="button"
              disabled={aiEdit.isPending}
              onClick={async () => {
                const result = await aiEdit.mutateAsync({
                  positionTitle: form.positionTitle,
                  description: form.description,
                  benefits: form.benefits || undefined,
                  workType: workTypes.find(w => String(w.id) === String(form.workType))?.name,
                  salary: form.salary ? Number(form.salary) : undefined,
                });
                if (result?.content) {
                  setForm(p => ({ ...p, description: result.content }));
                }
              }}
              className="mt-2 inline-flex items-center gap-2 px-3 py-1.5 bg-purple-600 text-white text-xs font-medium rounded-lg hover:bg-purple-700 disabled:opacity-50"
            >
              {aiEdit.isPending ? (
                <>
                  <svg className="w-3.5 h-3.5 animate-spin" fill="none" viewBox="0 0 24 24"><circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4"/><path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v4a4 4 0 00-4 4H4z"/></svg>
                  {t('ai.editingWithAi')}
                </>
              ) : (
                <>
                  <svg className="w-3.5 h-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor" strokeWidth={2}><path strokeLinecap="round" strokeLinejoin="round" d="M13 10V3L4 14h7v7l9-11h-7z"/></svg>
                  {t('ai.editWithAi')}
                </>
              )}
            </button>
          )}
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700 mb-1">
            {t('job.benefits')}
          </label>
          <input
            name="benefits"
            type="text"
            value={form.benefits}
            onChange={handleChange}
            placeholder={t('job.benefitsPlaceholder')}
            className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          />
          {benefits.length > 0 && (
            <div className="flex flex-wrap gap-1.5 mt-2">
              {benefits.map((b) => (
                <button
                  key={b.id}
                  type="button"
                  onClick={() =>
                    setForm((p) => ({
                      ...p,
                      benefits: p.benefits
                        ? `${p.benefits}, ${b.name}`
                        : b.name,
                    }))
                  }
                  className="rounded-full bg-gray-100 px-2.5 py-1 text-xs text-gray-600 hover:bg-gray-200 transition"
                >
                  + {b.name}
                </button>
              ))}
            </div>
          )}
        </div>

        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              {t('job.workType')}
            </label>
            <select
              name="workType"
              value={form.workType}
              onChange={handleChange}
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
            >
              <option value="">{t('job.selectWorkType')}</option>
              {workTypes.map((wt, index) => (
                <option key={wt.id} value={index + 1}>
                  {wt.name}
                </option>
              ))}
            </select>
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              {t('job.salary')}
            </label>
            <input
              name="salary"
              type="number"
              value={form.salary}
              onChange={handleChange}
              placeholder={t('job.salaryPlaceholder')}
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              {t('job.province')}
            </label>
            <select
              name="provinceId"
              value={form.provinceId}
              onChange={handleChange}
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
            >
              <option value="">{t('job.selectProvince')}</option>
              {provinces.map((p) => (
                <option key={p.id} value={p.id}>
                  {p.name}
                </option>
              ))}
            </select>
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              {t('job.district')}
            </label>
            <select
              name="districtId"
              value={form.districtId}
              onChange={handleChange}
              disabled={!form.provinceId}
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 disabled:bg-gray-100"
            >
              <option value="">{t('job.selectDistrict')}</option>
              {(districts ?? []).map((d) => (
                <option key={d.id} value={d.id}>
                  {d.name}
                </option>
              ))}
            </select>
          </div>
        </div>

        <div className="flex gap-3 pt-2">
          <button
            onClick={handleSave}
            disabled={createJob.isPending || !form.positionTitle}
            className="rounded-lg bg-blue-600 px-5 py-2.5 text-sm font-semibold text-white hover:bg-blue-700 disabled:opacity-50 transition"
          >
            {createJob.isPending ? t('common.loading') : t('job.saveDraft')}
          </button>
        </div>
      </div>
    </div>
  );
}
