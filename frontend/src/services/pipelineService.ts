import { apiGet, apiPost } from "@/services/api";
import type {
  CandidaturaDetalhe,
  Entrevista,
  Observacao,
  RelatorioResumo,
} from "@/types/pipeline";

export function obterDetalheCandidatura(
  candidaturaId: string
): Promise<CandidaturaDetalhe> {
  return apiGet<CandidaturaDetalhe>(`/pipeline/candidaturas/${candidaturaId}`);
}

export function agendarEntrevista(
  candidaturaId: string,
  payload: { dataHora: string; modalidade?: string; observacoes?: string }
): Promise<Entrevista> {
  return apiPost<Entrevista>(
    `/pipeline/candidaturas/${candidaturaId}/entrevistas`,
    payload
  );
}

export function adicionarObservacao(
  candidaturaId: string,
  texto: string
): Promise<Observacao> {
  return apiPost<Observacao>(
    `/pipeline/candidaturas/${candidaturaId}/observacoes`,
    { texto }
  );
}

export function obterRelatorios(): Promise<RelatorioResumo> {
  return apiGet<RelatorioResumo>("/pipeline/relatorios");
}
