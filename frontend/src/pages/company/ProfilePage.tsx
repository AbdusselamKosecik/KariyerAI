import { fileUrl } from '../../utils/fileUrl';
import { useState, useEffect, useRef } from 'react';
import { useTranslation } from 'react-i18next';
import { useProfile, useUpdateProfile, useUploadLogo } from '../../hooks/useCompanyApi';
import { Skeleton } from '../../components/common/Skeleton';

export default function ProfilePage() {
  const { t } = useTranslation();
  const { data: profile, isLoading } = useProfile();
  const updateProfile = useUpdateProfile();
  const uploadLogo = useUploadLogo();
  const fileRef = useRef<HTMLInputElement>(null);

  const [form, setForm] = useState({ companyName: '', address: '' });
  const [editing, setEditing] = useState(false);

  useEffect(() => {
    if (profile) {
      setForm({ companyName: profile.companyName, address: profile.address });
    }
  }, [profile]);

  const handleSave = async () => {
    await updateProfile.mutateAsync(form);
    setEditing(false);
  };

  const handleLogoChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (file) uploadLogo.mutate(file);
  };

  if (isLoading) {
    return (
      <div className="space-y-6">
        <Skeleton className="h-8 w-48" />
        <div className="flex items-center gap-6">
          <Skeleton className="h-24 w-24 rounded-full" />
          <div className="space-y-2 flex-1">
            <Skeleton className="h-6 w-1/3" />
            <Skeleton className="h-4 w-1/2" />
          </div>
        </div>
        <div className="space-y-4">
          <Skeleton className="h-10 w-full" />
          <Skeleton className="h-10 w-full" />
          <Skeleton className="h-10 w-full" />
        </div>
      </div>
    );
  }

  if (!profile) return null;

  return (
    <div className="space-y-6 max-w-2xl">
      <h1 className="text-2xl font-bold text-gray-900">{t('nav.profile')}</h1>

      {/* Logo */}
      <div className="flex items-center gap-6">
        <div className="relative group">
          {profile.logoUrl ? (
            <img
              src={fileUrl(profile.logoUrl)}
              alt={t('company.logo')}
              className="w-24 h-24 rounded-full object-cover border-2 border-gray-200"
            />
          ) : (
            <div className="w-24 h-24 rounded-full bg-gray-200 flex items-center justify-center text-gray-400 text-2xl font-bold border-2 border-gray-200">
              {profile.companyName.charAt(0)}
            </div>
          )}
          <button
            type="button"
            onClick={() => fileRef.current?.click()}
            className="absolute inset-0 rounded-full bg-black/40 opacity-0 group-hover:opacity-100 transition flex items-center justify-center text-white text-xs font-medium"
          >
            {uploadLogo.isPending ? t('common.loading') : t('company.uploadLogo')}
          </button>
          <input
            ref={fileRef}
            type="file"
            accept="image/*"
            className="hidden"
            onChange={handleLogoChange}
          />
        </div>
        <div>
          <h2 className="text-xl font-semibold text-gray-900">
            {profile.companyName}
          </h2>
          <p className="text-sm text-gray-500">{profile.phoneNumber}</p>
        </div>
      </div>

      {/* Profile Info / Edit */}
      <div className="rounded-lg border bg-white p-6 space-y-4">
        <div className="flex items-center justify-between">
          <h3 className="text-lg font-semibold text-gray-800">{t('company.info')}</h3>
          {!editing && (
            <button
              onClick={() => setEditing(true)}
              className="text-sm text-blue-600 hover:underline font-medium"
            >
              {t('common.edit')}
            </button>
          )}
        </div>

        {editing ? (
          <>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">
                {t('company.name')}
              </label>
              <input
                type="text"
                value={form.companyName}
                onChange={(e) =>
                  setForm((p) => ({ ...p, companyName: e.target.value }))
                }
                className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">
                {t('company.address')}
              </label>
              <textarea
                rows={3}
                value={form.address}
                onChange={(e) =>
                  setForm((p) => ({ ...p, address: e.target.value }))
                }
                className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              />
            </div>
            <div className="flex gap-3">
              <button
                onClick={handleSave}
                disabled={updateProfile.isPending}
                className="rounded-lg bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700 disabled:opacity-50 transition"
              >
                {updateProfile.isPending ? t('common.loading') : t('common.save')}
              </button>
              <button
                onClick={() => {
                  setEditing(false);
                  setForm({
                    companyName: profile.companyName,
                    address: profile.address,
                  });
                }}
                className="rounded-lg border border-gray-300 px-4 py-2 text-sm font-semibold text-gray-700 hover:bg-gray-50 transition"
              >
                {t('common.cancel')}
              </button>
            </div>
          </>
        ) : (
          <div className="space-y-3 text-sm">
            <div>
              <span className="text-gray-500">{t('company.name')}:</span>{' '}
              <span className="text-gray-900 font-medium">
                {profile.companyName}
              </span>
            </div>
            <div>
              <span className="text-gray-500">{t('company.phone')}:</span>{' '}
              <span className="text-gray-900 font-medium">
                {profile.phoneNumber}
              </span>
            </div>
            <div>
              <span className="text-gray-500">{t('company.address')}:</span>{' '}
              <span className="text-gray-900 font-medium">
                {profile.address || '-'}
              </span>
            </div>
            <div>
              <span className="text-gray-500">{t('company.listingCredits')}:</span>{' '}
              <span className="text-gray-900 font-medium">
                {profile.publishingRightsCount}
              </span>
            </div>
            <div>
              <span className="text-gray-500">{t('company.aiCredits')}:</span>{' '}
              <span className="text-gray-900 font-medium">
                {profile.aiCredits}
              </span>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}
