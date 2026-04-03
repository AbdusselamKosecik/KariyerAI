import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import api from '../api/client';
import type {
  Company,
  Job,
  JobSummary,
  Dashboard,
  AiCredit,
  PagedResult,
  Lookup,
} from '../types';

// ── Dashboard ──────────────────────────────────────────────
export function useDashboard() {
  return useQuery<Dashboard>({
    queryKey: ['company', 'dashboard'],
    queryFn: () => api.get('/company/profile/dashboard').then((r) => r.data),
  });
}

// ── Profile ────────────────────────────────────────────────
export function useProfile() {
  return useQuery<Company>({
    queryKey: ['company', 'profile'],
    queryFn: () => api.get('/company/profile').then((r) => r.data),
  });
}

export function useUpdateProfile() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (data: Partial<Company>) =>
      api.put('/company/profile', data).then((r) => r.data),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['company', 'profile'] });
    },
  });
}

export function useUploadLogo() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (file: File) => {
      const fd = new FormData();
      fd.append('file', file);
      return api
        .post('/company/profile/logo', fd, {
          headers: { 'Content-Type': 'multipart/form-data' },
        })
        .then((r) => r.data);
    },
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['company', 'profile'] });
    },
  });
}

// ── Jobs ───────────────────────────────────────────────────
interface JobsParams {
  page?: number;
  pageSize?: number;
  status?: number | null;
}

export function useCompanyJobs(params: JobsParams = {}) {
  const { page = 1, pageSize = 20, status } = params;
  return useQuery<PagedResult<JobSummary>>({
    queryKey: ['company', 'jobs', { page, pageSize, status }],
    queryFn: () => {
      const qs: Record<string, string | number> = { page, pageSize };
      if (status !== null && status !== undefined) qs.status = status;
      return api.get('/company/jobs', { params: qs }).then((r) => r.data);
    },
  });
}

export function useJobDetail(id: string) {
  return useQuery<Job>({
    queryKey: ['company', 'jobs', id],
    queryFn: () => api.get(`/company/jobs/${id}`).then((r) => r.data),
    enabled: !!id,
  });
}

export function useCreateJob() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (data: Partial<Job>) =>
      api.post('/company/jobs', data).then((r) => r.data),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['company', 'jobs'] });
    },
  });
}

export function useUpdateJob() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ id, data }: { id: string; data: Partial<Job> }) =>
      api.put(`/company/jobs/${id}`, data).then((r) => r.data),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['company', 'jobs'] });
    },
  });
}

export function usePublishJob() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) =>
      api.post(`/company/jobs/${id}/publish`).then((r) => r.data),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['company', 'jobs'] });
      qc.invalidateQueries({ queryKey: ['company', 'dashboard'] });
    },
  });
}

export function useRepublishJob() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) =>
      api.post(`/company/jobs/${id}/republish`).then((r) => r.data),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['company', 'jobs'] });
      qc.invalidateQueries({ queryKey: ['company', 'dashboard'] });
    },
  });
}

export function useDeactivateJob() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) =>
      api.post(`/company/jobs/${id}/deactivate`).then((r) => r.data),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['company', 'jobs'] });
      qc.invalidateQueries({ queryKey: ['company', 'dashboard'] });
    },
  });
}

export function useUploadJobImage() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ id, file }: { id: string; file: File }) => {
      const fd = new FormData();
      fd.append('file', file);
      return api
        .post(`/company/jobs/${id}/image`, fd, {
          headers: { 'Content-Type': 'multipart/form-data' },
        })
        .then((r) => r.data);
    },
    onSuccess: (_data, vars) => {
      qc.invalidateQueries({ queryKey: ['company', 'jobs', vars.id] });
    },
  });
}

// ── AI ─────────────────────────────────────────────────────
export function useAiEditJob() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (jobId: string) =>
      api.post(`/company/ai/edit/${jobId}`).then((r) => r.data),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['company', 'jobs'] });
      qc.invalidateQueries({ queryKey: ['company', 'dashboard'] });
    },
  });
}

export function useAiWizard() {
  return useMutation({
    mutationFn: (payload: { message: string; sessionId?: string }) =>
      api.post('/company/ai/wizard', payload).then((r) => r.data),
  });
}

export function useAiHistory(params: { page?: number } = {}) {
  const { page = 1 } = params;
  return useQuery<PagedResult<AiCredit>>({
    queryKey: ['company', 'ai', 'history', page],
    queryFn: () =>
      api.get('/company/ai/history', { params: { page } }).then((r) => r.data),
  });
}

// ── Credits ────────────────────────────────────────────────
export function useCredits() {
  return useQuery<Dashboard>({
    queryKey: ['company', 'credits'],
    queryFn: () => api.get('/company/credits').then((r) => r.data),
  });
}

export function useCreditHistory(params: { page?: number } = {}) {
  const { page = 1 } = params;
  return useQuery<PagedResult<AiCredit>>({
    queryKey: ['company', 'credits', 'history', page],
    queryFn: () =>
      api
        .get('/company/credits/history', { params: { page } })
        .then((r) => r.data),
  });
}

// ── Lookups ────────────────────────────────────────────────
export function useProvinces() {
  return useQuery<Lookup[]>({
    queryKey: ['lookups', 'provinces'],
    queryFn: () => api.get('/public/lookups/provinces').then((r) => r.data),
    staleTime: Infinity,
  });
}

export function useDistricts(provinceId: number | string | null) {
  return useQuery<Lookup[]>({
    queryKey: ['lookups', 'districts', provinceId],
    queryFn: () =>
      api
        .get(`/public/lookups/provinces/${provinceId}/districts`)
        .then((r) => r.data),
    enabled: !!provinceId,
    staleTime: Infinity,
  });
}

export function usePositions() {
  return useQuery<Lookup[]>({
    queryKey: ['lookups', 'positions'],
    queryFn: () => api.get('/public/lookups/positions').then((r) => r.data),
    staleTime: Infinity,
  });
}

export function useBenefits() {
  return useQuery<Lookup[]>({
    queryKey: ['lookups', 'benefits'],
    queryFn: () => api.get('/public/lookups/benefits').then((r) => r.data),
    staleTime: Infinity,
  });
}

export function useWorkTypes() {
  return useQuery<Lookup[]>({
    queryKey: ['lookups', 'worktypes'],
    queryFn: () => api.get('/public/lookups/worktypes').then((r) => r.data),
    staleTime: Infinity,
  });
}

export function useLookups() {
  const provinces = useProvinces();
  const positions = usePositions();
  const benefits = useBenefits();
  const workTypes = useWorkTypes();
  return {
    provinces: provinces.data ?? [],
    positions: positions.data ?? [],
    benefits: benefits.data ?? [],
    workTypes: workTypes.data ?? [],
    isLoading:
      provinces.isLoading ||
      positions.isLoading ||
      benefits.isLoading ||
      workTypes.isLoading,
  };
}
