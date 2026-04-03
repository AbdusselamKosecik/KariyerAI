import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import api from '../api/client';
import type { Company, Job, JobSummary, Dashboard, AiCredit, PagedResult } from '../types';

// ─── Companies ──────────────────────────────────────────────────

export function useAdminCompanies(params: { page?: number; pageSize?: number; filter?: string; orderBy?: string }) {
  return useQuery({
    queryKey: ['admin', 'companies', params],
    queryFn: () =>
      api
        .get<PagedResult<Company>>('/admin/companies', { params: { page: params.page ?? 1, pageSize: params.pageSize ?? 20, filter: params.filter || undefined, orderBy: params.orderBy || undefined } })
        .then((r) => r.data),
  });
}

export function useAdminCompany(id: string | undefined) {
  return useQuery({
    queryKey: ['admin', 'company', id],
    queryFn: () => api.get<Company>(`/admin/companies/${id}`).then((r) => r.data),
    enabled: !!id,
  });
}

export function useUpdateAdminCompany(id: string | undefined) {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (data: Partial<Company>) => api.put(`/admin/companies/${id}`, data).then((r) => r.data),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin', 'company', id] });
      qc.invalidateQueries({ queryKey: ['admin', 'companies'] });
    },
  });
}

export function useAdminCompanyDashboard(id: string | undefined) {
  return useQuery({
    queryKey: ['admin', 'company', id, 'dashboard'],
    queryFn: () => api.get<Dashboard>(`/admin/companies/${id}/dashboard`).then((r) => r.data),
    enabled: !!id,
  });
}

export function useAddListingCredits(id: string | undefined) {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (data: { amount: number }) => api.post(`/admin/companies/${id}/credits/listing`, data).then((r) => r.data),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin', 'company', id] });
      qc.invalidateQueries({ queryKey: ['admin', 'company', id, 'dashboard'] });
    },
  });
}

export function useAddAiCredits(id: string | undefined) {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (data: { amount: number }) => api.post(`/admin/companies/${id}/credits/ai`, data).then((r) => r.data),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin', 'company', id] });
      qc.invalidateQueries({ queryKey: ['admin', 'company', id, 'dashboard'] });
    },
  });
}

export function useAdminCompanyJobs(id: string | undefined, params: { page?: number }) {
  return useQuery({
    queryKey: ['admin', 'company', id, 'jobs', params],
    queryFn: () =>
      api.get<PagedResult<JobSummary>>(`/admin/companies/${id}/listings`, { params: { page: params.page ?? 1 } }).then((r) => r.data),
    enabled: !!id,
  });
}

export function useAdminCompanyAiHistory(id: string | undefined, params: { page?: number }) {
  return useQuery({
    queryKey: ['admin', 'company', id, 'ai-history', params],
    queryFn: () =>
      api.get<PagedResult<AiCredit>>(`/admin/companies/${id}/ai-history`, { params: { page: params.page ?? 1 } }).then((r) => r.data),
    enabled: !!id,
  });
}

export function useUploadCompanyLogo(id: string | undefined) {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (file: File) => {
      const fd = new FormData();
      fd.append('file', file);
      return api.post(`/admin/companies/${id}/logo`, fd, { headers: { 'Content-Type': 'multipart/form-data' } }).then((r) => r.data);
    },
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin', 'company', id] });
    },
  });
}

// ─── Jobs ───────────────────────────────────────────────────────

export function useAdminJobs(params: { page?: number; status?: number | null; pageSize?: number }) {
  return useQuery({
    queryKey: ['admin', 'jobs', params],
    queryFn: () =>
      api
        .get<PagedResult<JobSummary>>('/admin/jobs', {
          params: { page: params.page ?? 1, pageSize: params.pageSize ?? 20, status: params.status ?? undefined },
        })
        .then((r) => r.data),
  });
}

export function useAdminJob(id: string | undefined) {
  return useQuery({
    queryKey: ['admin', 'job', id],
    queryFn: () => api.get<Job>(`/admin/jobs/${id}`).then((r) => r.data),
    enabled: !!id,
  });
}

export function useUpdateAdminJob(id: string | undefined) {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (data: Partial<Job>) => api.put(`/admin/jobs/${id}`, data).then((r) => r.data),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin', 'job', id] });
      qc.invalidateQueries({ queryKey: ['admin', 'jobs'] });
    },
  });
}

export function usePublishAdminJob() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => api.post(`/admin/jobs/${id}/publish`).then((r) => r.data),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin', 'jobs'] });
      qc.invalidateQueries({ queryKey: ['admin', 'job'] });
    },
  });
}

export function useDeactivateAdminJob() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => api.post(`/admin/jobs/${id}/deactivate`).then((r) => r.data),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin', 'jobs'] });
      qc.invalidateQueries({ queryKey: ['admin', 'job'] });
    },
  });
}

export function useRepublishAdminJob() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => api.post(`/admin/jobs/${id}/republish`).then((r) => r.data),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin', 'jobs'] });
      qc.invalidateQueries({ queryKey: ['admin', 'job'] });
    },
  });
}

// ─── Settings ───────────────────────────────────────────────────

interface ProhibitedWord {
  id: string;
  word: string;
}

export function useProhibitedWords() {
  return useQuery({
    queryKey: ['admin', 'prohibited-words'],
    queryFn: () => api.get<ProhibitedWord[]>('/admin/prohibited-words').then((r) => r.data),
  });
}

export function useAddProhibitedWord() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (word: string) => api.post('/admin/prohibited-words', { word }).then((r) => r.data),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin', 'prohibited-words'] });
    },
  });
}

export function useRemoveProhibitedWord() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => api.delete(`/admin/prohibited-words/${id}`).then((r) => r.data),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin', 'prohibited-words'] });
    },
  });
}
