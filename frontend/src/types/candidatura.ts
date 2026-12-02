export interface AnaliseCompatibilidade {
  analiseId: string;
  pontuacao: number;
  justificativa: string;
  criteriosJson: string | null;
  versaoModelo: string | null;
  analisadaEm: string;
}

export type StatusCandidatura =
  | "recebido"
  | "em_analise"
  | "selecionado"
  | "entrevista"
  | "aprovado"
  | "rejeitado";

export interface Candidatura {
  candidaturaId: string;
  vagaId: string;
  tituloVaga: string;
  candidatoId: string;
  nomeCandidato: string;
  emailCandidato: string | null;
  telefoneCandidato: string | null;
  status: StatusCandidatura;
  statusProcessamentoCurriculo: "pendente" | "processando" | "concluido" | "erro";
  nomeArquivo: string | null;
  criadaEm: string;
  analise: AnaliseCompatibilidade | null;
}
