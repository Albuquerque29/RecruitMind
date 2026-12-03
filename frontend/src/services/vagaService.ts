import { apiDelete, apiGet, apiPatch, apiPost } from "@/services/api";
import type { CriarVagaPayload, Vaga } from "@/types/vaga";

export function listarVagas(): Promise<Vaga[]> {
  return apiGet<Vaga[]>("/vagas");
}

export function criarVaga(payload: CriarVagaPayload): Promise<Vaga> {
  return apiPost<Vaga>("/vagas", payload);
}

export function atualizarStatusVaga(
  vagaId: string,
  status: Vaga["status"]
): Promise<Vaga> {
  return apiPatch<Vaga>(`/vagas/${vagaId}/status`, { status });
}

export function excluirVaga(vagaId: string): Promise<void> {
  return apiDelete(`/vagas/${vagaId}`);
}
