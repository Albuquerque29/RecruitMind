export interface Requisito {
  requisitoId: string;
  descricao: string;
  tipo: string;
  obrigatorio: boolean;
  peso: number;
}

export interface Vaga {
  vagaId: string;
  empresaId: string;
  titulo: string;
  descricao: string;
  localizacao: string | null;
  modalidade: string | null;
  status: "rascunho" | "aberta" | "pausada" | "encerrada";
  criadaEm: string;
  encerradaEm: string | null;
  requisitos: Requisito[];
}

export interface CriarRequisitoPayload {
  descricao: string;
  tipo: string;
  obrigatorio: boolean;
  peso: number;
}

export interface CriarVagaPayload {
  titulo: string;
  descricao: string;
  localizacao?: string;
  modalidade?: string;
  requisitos: CriarRequisitoPayload[];
}
