export interface Company {
  id: string;
  phoneNumber: string;
  companyName: string;
  address: string;
  publishingRightsCount: number;
  aiCredits: number;
  createdAt: string;
  logoUrl?: string;
}

export interface Job {
  id: string;
  companyId: string;
  companyName?: string;
  companyLogoUrl?: string;
  positionTitle: string;
  description: string;
  status: number; // 0=Draft,1=Active,2=Passive,3=Expired
  qualityScore: number;
  benefits?: string;
  workType?: number;
  salary?: number;
  publishedAt?: string;
  expiresAt?: string;
  viewCount: number;
  provinceName?: string;
  districtName?: string;
  positionName?: string;
  imageUrl?: string;
  createdAt: string;
}

export interface JobSummary {
  id: string;
  positionTitle: string;
  status: number;
  qualityScore: number;
  viewCount: number;
  publishedAt?: string;
  expiresAt?: string;
}

export interface Lookup {
  id: number | string;
  name: string;
}

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
  company?: Company;
  admin?: AdminUser;
}

export interface AdminUser {
  id: string;
  email: string;
  fullName: string;
  lastLoginAt?: string;
}

export interface Dashboard {
  companyName: string;
  publishingRightsCount: number;
  aiCredits: number;
  draftCount: number;
  activeCount: number;
  passiveCount: number;
  expiredCount: number;
}

export interface AiCredit {
  id: string;
  amount: number;
  transactionType: string;
  featureType?: string;
  description?: string;
  createdAt: string;
}

export interface PagedResult<T> {
  data: T[];
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  totalRecords: number;
}

export const STATUS_MAP: Record<number, { label: string; color: string }> = {
  0: { label: 'Taslak', color: 'bg-gray-100 text-gray-800' },
  1: { label: 'Aktif', color: 'bg-green-100 text-green-800' },
  2: { label: 'Pasif', color: 'bg-yellow-100 text-yellow-800' },
  3: { label: 'Süresi Dolmuş', color: 'bg-red-100 text-red-800' },
};

export const WORK_TYPE_MAP: Record<number, string> = {
  0: 'Tam Zamanlı',
  1: 'Yarı Zamanlı',
  2: 'Uzaktan',
  3: 'Hibrit',
  4: 'Staj',
};
