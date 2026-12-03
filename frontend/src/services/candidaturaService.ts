import { apiGet, apiPatch, apiPost, apiPostFormData } from "@/services/api";
import type { Candidatura, StatusCandidatura } from "@/types/candidatura";

export function listarCandidaturas(vagaId?: string): Promise<Candidatura[]> {
  const query = vagaId ? `?vagaId=${encodeURIComponent(vagaId)}` : "";
  return apiGet<Candidatura[]>(`/candidaturas${query}`);
}

export function enviarCandidatura(formData: FormData): Promise<Candidatura> {
  return apiPostFormData<Candidatura>("/candidaturas", formData);
}

export function atualizarStatusCandidatura(
  candidaturaId: string,
  status: StatusCandidatura,
  observacao?: string
): Promise<Candidatura> {
  return apiPatch<Candidatura>(`/candidaturas/${candidaturaId}/status`, {
    status,
    observacao,
  });
}

export function reprocessarCandidatura(candidaturaId: string): Promise<void> {
  return apiPost<void>(`/candidaturas/${candidaturaId}/reprocessar`, {});
}
