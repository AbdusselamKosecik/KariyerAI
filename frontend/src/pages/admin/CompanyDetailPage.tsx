import { fileUrl } from '../../utils/fileUrl';
import { useState, useRef } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import {
  useAdminCompany,
  useUpdateAdminCompany,
  useAdminCompanyDashboard,
  useAddListingCredits,
  useAddAiCredits,
  useAdminCompanyJobs,
  useAdminCompanyAiHistory,
  useUploadCompanyLogo,
} from '../../hooks/useAdminApi';
import { Skeleton, TableSkeleton, DetailSkeleton } from '../../components/common/Skeleton';
import StatusBadge from '../../components/common/StatusBadge';
import Pagination from '../../components/common/Pagination';
import ErrorAlert from '../../components/common/ErrorAlert';

export default function AdminCompanyDetailPage() {
  const { t } = useTranslation();
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const fileRef = useRef<HTMLInputElement>(null);

  const { data: company, isLoading: loadingCompany, error: companyError } = useAdminCompany(id);
  const { data: dashboard, isLoading: loadingDash } = useAdminCompanyDashboard(id);
  const updateCompany = useUpdateAdminCompany(id);
  const addListing = useAddListingCredits(id);
  const addAi = useAddAiCredits(id);
  const uploadLogo = useUploadCompanyLogo(id);

  const [jobsPage, setJobsPage] = useState(1);
  const [aiPage, setAiPage] = useState(1);
  const { data: jobs, isLoading: loadingJobs } = useAdminCompanyJobs(id, { page: jobsPage });
  const { data: aiHistory, isLoading: loadingAi } = useAdminCompanyAiHistory(id, { page: aiPage });

  // Edit form
  const [editing, setEditing] = useState(false);
  const [editForm, setEditForm] = useState({ companyName: '', phoneNumber: '', address: '' });

  // Credit inputs
  const [listingAmount, setListingAmount] = useState('');
  const [aiAmount, setAiAmount] = useState('');

  const startEdit = () => {
    if (company) {
      setEditForm({ companyName: company.companyName, phoneNumber: company.phoneNumber, address: company.address });
      setEditing(true);
    }
  };

  const saveEdit = async () => {
    await updateCompany.mutateAsync(editForm);
    setEditing(false);
  };

  const handleAddListing = async () => {
    const amt = parseInt(listingAmount);
    if (!amt || amt <= 0) return;
    await addListing.mutateAsync({ amount: amt });
    setListingAmount('');
  };

  const handleAddAi = async () => {
    const amt = parseInt(aiAmount);
    if (!amt || amt <= 0) return;
    await addAi.mutateAsync({ amount: amt });
    setAiAmount('');
  };

  const handleLogoUpload = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (file) await uploadLogo.mutateAsync(file);
  };

  if (loadingCompany) {
    return (
      <div className="space-y-6">
        <Skeleton className="h-8 w-48" />
        <DetailSkeleton />
      </div>
    );
  }

  if (companyError || !company) {
    return <ErrorAlert message={t('common.error')} />;
  }

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center gap-4">
        <button onClick={() => navigate('/admin/companies')} className="text-sm text-gray-500 hover:text-gray-700">
          ← {t('nav.companies')}
        </button>
        <h1 className="text-2xl font-bold text-gray-900">{company.companyName}</h1>
      </div>

      {/* Company Info Card */}
      <div className="bg-white rounded-lg border border-gray-200 p-6">
        <div className="flex items-start justify-between mb-4">
          <h2 className="text-lg font-semibold text-gray-900">{t('company.info')}</h2>
          {!editing && (
            <button onClick={startEdit} className="text-sm text-blue-600 hover:text-blue-800 font-medium">
              {t('common.edit')}
            </button>
          )}
        </div>

        {editing ? (
          <div className="space-y-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">{t('company.name')}</label>
              <input
                type="text"
                value={editForm.companyName}
                onChange={(e) => setEditForm((p) => ({ ...p, companyName: e.target.value }))}
                className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">{t('company.phone')}</label>
              <input
                type="text"
                value={editForm.phoneNumber}
                onChange={(e) => setEditForm((p) => ({ ...p, phoneNumber: e.target.value }))}
                className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">{t('company.address')}</label>
              <input
                type="text"
                value={editForm.address}
                onChange={(e) => setEditForm((p) => ({ ...p, address: e.target.value }))}
                className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none"
              />
            </div>
            <div className="flex gap-2">
              <button
                onClick={saveEdit}
                disabled={updateCompany.isPending}
                className="px-4 py-2 bg-blue-600 text-white rounded-lg text-sm font-medium hover:bg-blue-700 disabled:opacity-50"
              >
                {updateCompany.isPending ? t('common.loading') : t('common.save')}
              </button>
              <button
                onClick={() => setEditing(false)}
                className="px-4 py-2 border border-gray-300 rounded-lg text-sm font-medium text-gray-700 hover:bg-gray-50"
              >
                {t('common.cancel')}
              </button>
            </div>
            {updateCompany.isError && <ErrorAlert message={t('common.error')} />}
          </div>
        ) : (
          <div className="flex items-start gap-6">
            {/* Logo */}
            <div className="flex-shrink-0">
              {company.logoUrl ? (
                <img src={fileUrl(company.logoUrl)} alt="" className="w-20 h-20 rounded-lg object-cover" />
              ) : (
                <div className="w-20 h-20 rounded-lg bg-gray-200 flex items-center justify-center text-gray-500 text-2xl font-bold">
                  {company.companyName.charAt(0)}
                </div>
              )}
              <input type="file" ref={fileRef} className="hidden" accept="image/*" onChange={handleLogoUpload} />
              <button
                onClick={() => fileRef.current?.click()}
                disabled={uploadLogo.isPending}
                className="mt-2 text-xs text-blue-600 hover:text-blue-800"
              >
                {uploadLogo.isPending ? t('common.loading') : t('company.uploadLogo')}
              </button>
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4 flex-1">
              <div>
                <p className="text-xs text-gray-500">{t('company.name')}</p>
                <p className="text-sm font-medium text-gray-900">{company.companyName}</p>
              </div>
              <div>
                <p className="text-xs text-gray-500">{t('company.phone')}</p>
                <p className="text-sm font-medium text-gray-900">{company.phoneNumber}</p>
              </div>
              <div>
                <p className="text-xs text-gray-500">{t('company.address')}</p>
                <p className="text-sm font-medium text-gray-900">{company.address || '-'}</p>
              </div>
              <div>
                <p className="text-xs text-gray-500">{t('job.createdAt')}</p>
                <p className="text-sm font-medium text-gray-900">
                  {new Date(company.createdAt).toLocaleDateString('tr-TR')}
                </p>
              </div>
            </div>
          </div>
        )}
      </div>

      {/* Dashboard Stats */}
      <div className="bg-white rounded-lg border border-gray-200 p-6">
        <h2 className="text-lg font-semibold text-gray-900 mb-4">{t('admin.jobManagement')}</h2>
        {loadingDash ? (
          <div className="grid grid-cols-2 sm:grid-cols-4 gap-4">
            {[1, 2, 3, 4].map((i) => (
              <div key={i}>
                <Skeleton className="h-4 w-16 mb-2" />
                <Skeleton className="h-8 w-12" />
              </div>
            ))}
          </div>
        ) : dashboard ? (
          <div className="grid grid-cols-2 sm:grid-cols-4 gap-4">
            <div>
              <p className="text-xs text-gray-500">{t('status.draft')}</p>
              <p className="text-2xl font-bold text-gray-600">{dashboard.draftCount}</p>
            </div>
            <div>
              <p className="text-xs text-gray-500">{t('status.active')}</p>
              <p className="text-2xl font-bold text-green-600">{dashboard.activeCount}</p>
            </div>
            <div>
              <p className="text-xs text-gray-500">{t('status.passive')}</p>
              <p className="text-2xl font-bold text-yellow-600">{dashboard.passiveCount}</p>
            </div>
            <div>
              <p className="text-xs text-gray-500">{t('status.expired')}</p>
              <p className="text-2xl font-bold text-red-600">{dashboard.expiredCount}</p>
            </div>
          </div>
        ) : null}
      </div>

      {/* Credit Management */}
      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        {/* Listing Credits */}
        <div className="bg-white rounded-lg border border-gray-200 p-6">
          <h3 className="text-sm font-semibold text-gray-900 mb-1">{t('company.listingCredits')}</h3>
          <p className="text-2xl font-bold text-blue-600 mb-4">{company.publishingRightsCount}</p>
          <div className="flex gap-2">
            <input
              type="number"
              min="1"
              value={listingAmount}
              onChange={(e) => setListingAmount(e.target.value)}
              placeholder={t('company.amount')}
              className="flex-1 px-3 py-2 border border-gray-300 rounded-lg text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none"
            />
            <button
              onClick={handleAddListing}
              disabled={addListing.isPending}
              className="px-4 py-2 bg-blue-600 text-white rounded-lg text-sm font-medium hover:bg-blue-700 disabled:opacity-50"
            >
              {addListing.isPending ? '...' : t('common.add')}
            </button>
          </div>
          {addListing.isError && <p className="text-xs text-red-600 mt-2">{t('common.error')}</p>}
        </div>

        {/* AI Credits */}
        <div className="bg-white rounded-lg border border-gray-200 p-6">
          <h3 className="text-sm font-semibold text-gray-900 mb-1">{t('company.aiCredits')}</h3>
          <p className="text-2xl font-bold text-purple-600 mb-4">{company.aiCredits}</p>
          <div className="flex gap-2">
            <input
              type="number"
              min="1"
              value={aiAmount}
              onChange={(e) => setAiAmount(e.target.value)}
              placeholder={t('company.amount')}
              className="flex-1 px-3 py-2 border border-gray-300 rounded-lg text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none"
            />
            <button
              onClick={handleAddAi}
              disabled={addAi.isPending}
              className="px-4 py-2 bg-purple-600 text-white rounded-lg text-sm font-medium hover:bg-purple-700 disabled:opacity-50"
            >
              {addAi.isPending ? '...' : t('common.add')}
            </button>
          </div>
          {addAi.isError && <p className="text-xs text-red-600 mt-2">{t('common.error')}</p>}
        </div>
      </div>

      {/* Company Jobs */}
      <div className="bg-white rounded-lg border border-gray-200 p-6">
        <h2 className="text-lg font-semibold text-gray-900 mb-4">{t('nav.jobs')}</h2>
        {loadingJobs ? (
          <TableSkeleton rows={5} cols={5} />
        ) : (
          <>
            <div className="overflow-x-auto">
              <table className="min-w-full divide-y divide-gray-200">
                <thead className="bg-gray-50">
                  <tr>
                    <th className="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">{t('job.position')}</th>
                    <th className="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">{t('status.active')}</th>
                    <th className="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">{t('job.qualityScore')}</th>
                    <th className="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">{t('job.viewCount')}</th>
                    <th className="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">{t('common.actions')}</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-gray-200">
                  {jobs?.data.length === 0 && (
                    <tr>
                      <td colSpan={5} className="px-4 py-8 text-center text-sm text-gray-500">
                        {t('common.noData')}
                      </td>
                    </tr>
                  )}
                  {jobs?.data.map((j) => (
                    <tr key={j.id} className="hover:bg-gray-50">
                      <td className="px-4 py-3 text-sm font-medium text-gray-900">{j.positionTitle}</td>
                      <td className="px-4 py-3"><StatusBadge status={j.status} /></td>
                      <td className="px-4 py-3 text-sm text-gray-500">{j.qualityScore}</td>
                      <td className="px-4 py-3 text-sm text-gray-500">{j.viewCount}</td>
                      <td className="px-4 py-3">
                        <button
                          onClick={() => navigate(`/admin/jobs/${j.id}`)}
                          className="text-sm text-blue-600 hover:text-blue-800"
                        >
                          {t('common.edit')}
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            {jobs && <Pagination pageNumber={jobs.pageNumber} totalPages={jobs.totalPages} onPageChange={setJobsPage} />}
          </>
        )}
      </div>

      {/* AI History */}
      <div className="bg-white rounded-lg border border-gray-200 p-6">
        <h2 className="text-lg font-semibold text-gray-900 mb-4">{t('ai.history')}</h2>
        {loadingAi ? (
          <TableSkeleton rows={5} cols={4} />
        ) : (
          <>
            <div className="overflow-x-auto">
              <table className="min-w-full divide-y divide-gray-200">
                <thead className="bg-gray-50">
                  <tr>
                    <th className="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">{t('job.createdAt')}</th>
                    <th className="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">{t('ai.type')}</th>
                    <th className="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">{t('company.amount')}</th>
                    <th className="px-4 py-3 text-left text-xs font-medium text-gray-500 uppercase">{t('job.description')}</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-gray-200">
                  {aiHistory?.data.length === 0 && (
                    <tr>
                      <td colSpan={4} className="px-4 py-8 text-center text-sm text-gray-500">
                        {t('common.noData')}
                      </td>
                    </tr>
                  )}
                  {aiHistory?.data.map((a) => (
                    <tr key={a.id} className="hover:bg-gray-50">
                      <td className="px-4 py-3 text-sm text-gray-500">
                        {new Date(a.createdAt).toLocaleDateString('tr-TR')}
                      </td>
                      <td className="px-4 py-3 text-sm text-gray-900">{a.transactionType}</td>
                      <td className="px-4 py-3 text-sm font-medium text-gray-900">{a.amount}</td>
                      <td className="px-4 py-3 text-sm text-gray-500">{a.description || '-'}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            {aiHistory && (
              <Pagination pageNumber={aiHistory.pageNumber} totalPages={aiHistory.totalPages} onPageChange={setAiPage} />
            )}
          </>
        )}
      </div>
    </div>
  );
}
