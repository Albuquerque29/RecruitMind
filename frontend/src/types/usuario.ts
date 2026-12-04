export interface UsuarioEmpresa {
  usuarioId: string;
  nome: string;
  email: string;
  perfil: "recrutador" | "administrador";
  ativo: boolean;
  criadoEm: string;
}

export interface CriarUsuarioEmpresaPayload {
  nome: string;
  email: string;
  senha: string;
  perfil: "recrutador" | "administrador";
}
