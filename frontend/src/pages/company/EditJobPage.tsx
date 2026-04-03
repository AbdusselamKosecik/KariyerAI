import { useState, useEffect } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import {
  useJobDetail,
  useUpdateJob,
  useAiEditJob,
  useLookups,
  useDistricts,
} from '../../hooks/useCompanyApi';
import { DetailSkeleton } from '../../components/common/Skeleton';

export default function EditJobPage() {
  const { t } = useTranslation();
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const { data: job, isLoading } = useJobDetail(id!);
  const updateJob = useUpdateJob();
  const aiEdit = useAiEditJob();
  const { provinces, positions, workTypes, isLoading: lookupsLoading } = useLookups();

  const [form, setForm] = useState({
    positionTitle: '',
    description: '',
    benefits: '',
    workType: '' as string | number,
    salary: '' as string | number,
    provinceId: '' as string | number,
    districtId: '' as string | number,
  });

  const [aiResult, setAiResult] = useState<string | null>(null);

  const { data: districts } = useDistricts(form.provinceId || null);

  useEffect(() => {
    if (job) {
      setForm({
        positionTitle: job.positionTitle,
        description: job.description,
        benefits: job.benefits ?? '',
        workType: job.workType ?? '',
        salary: job.salary ?? '',
        provinceId: '',
        districtId: '',
      });
    }
  }, [job]);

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
    await updateJob.mutateAsync({
      id: id!,
      data: {
        positionTitle: form.positionTitle,
        description: form.description,
        benefits: form.benefits || undefined,
        workType: form.workType ? Number(form.workType) : undefined,
        salary: form.salary ? Number(form.salary) : undefined,
      } as any,
    });
    navigate('/company/jobs');
  };

  const handleAiEdit = async () => {
    const result = await aiEdit.mutateAsync(id!);
    setAiResult(result?.description ?? JSON.stringify(result));
  };

  if (isLoading || lookupsLoading) {
    return (
      <div className="max-w-4xl">
        <DetailSkeleton />
      </div>
    );
  }

  if (!job) {
    return (
      <div className="text-center py-12 text-gray-500">{t('common.noData')}</div>
    );
  }

  // Only Draft (0) or Passive (2) can be edited
  if (job.status !== 0 && job.status !== 2) {
    return (
      <div className="text-center py-12 text-gray-500">
        Bu ilan düzenlenemez. Sadece taslak veya pasif ilanlar düzenlenebilir.
      </div>
    );
  }

  return (
    <div className="flex gap-6 max-w-5xl">
      {/* Form */}
      <div className="flex-1 space-y-5">
        <h1 className="text-2xl font-bold text-gray-900">{t('common.edit')}</h1>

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
            className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          />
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
            disabled={updateJob.isPending || !form.positionTitle}
            className="rounded-lg bg-blue-600 px-5 py-2.5 text-sm font-semibold text-white hover:bg-blue-700 disabled:opacity-50 transition"
          >
            {updateJob.isPending ? t('common.loading') : t('common.save')}
          </button>
          <button
            onClick={() => navigate('/company/jobs')}
            className="rounded-lg border border-gray-300 px-5 py-2.5 text-sm font-semibold text-gray-700 hover:bg-gray-50 transition"
          >
            {t('common.cancel')}
          </button>
        </div>
      </div>

      {/* AI Edit Panel */}
      <div className="w-80 shrink-0">
        <div className="rounded-lg border bg-purple-50 p-5 space-y-4 sticky top-6">
          <h3 className="text-sm font-semibold text-purple-800 flex items-center gap-2">
            <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M13 10V3L4 14h7v7l9-11h-7z" />
            </svg>
            {t('ai.editWithAi')}
          </h3>
          <p className="text-xs text-purple-600">
            {t('ai.wizardDesc')}
          </p>
          <button
            onClick={handleAiEdit}
            disabled={aiEdit.isPending}
            className="w-full rounded-lg bg-purple-600 px-4 py-2 text-sm font-semibold text-white hover:bg-purple-700 disabled:opacity-50 transition"
          >
            {aiEdit.isPending ? t('ai.editingWithAi') : t('ai.editWithAi')}
          </button>
          {aiResult && (
            <div className="rounded-lg bg-white p-3 text-xs text-gray-700 border max-h-64 overflow-y-auto whitespace-pre-wrap">
              {aiResult}
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
