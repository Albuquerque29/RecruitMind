import type { AnaliseCompatibilidade, StatusCandidatura } from "@/types/candidatura";

export interface Entrevista {
  entrevistaId: string;
  dataHora: string;
  modalidade: string | null;
  observacoes: string | null;
  status: string;
  responsavelNome: string | null;
}

export interface HistoricoStatus {
  historicoId: string;
  statusAnterior: string | null;
  statusNovo: string;
  observacao: string | null;
  alteradoEm: string;
  usuarioNome: string | null;
}

export interface Observacao {
  observacaoId: string;
  texto: string;
  criadaEm: string;
  usuarioNome: string | null;
}

export interface CandidaturaDetalhe {
  candidaturaId: string;
  vagaId: string;
  tituloVaga: string;
  nomeCandidato: string;
  emailCandidato: string | null;
  telefoneCandidato: string | null;
  status: StatusCandidatura;
  nomeArquivo: string | null;
  criadaEm: string;
  analise: AnaliseCompatibilidade | null;
  entrevistas: Entrevista[];
  historicoStatus: HistoricoStatus[];
  observacoes: Observacao[];
}

export interface RelatorioResumo {
  totalVagas: number;
  vagasAbertas: number;
  totalCandidaturas: number;
  entrevistasAgendadas: number;
  mediaCompatibilidade: number;
  funilPorEtapa: { status: string; quantidade: number }[];
}
