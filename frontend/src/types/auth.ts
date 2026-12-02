export interface UsuarioLogado {
  usuarioId: string;
  empresaId: string;
  nomeEmpresa: string;
  nome: string;
  email: string;
  perfil: string;
}

export interface AuthResponse {
  token: string;
  usuario: UsuarioLogado;
}

export interface LoginPayload {
  email: string;
  senha: string;
}

export interface RegistrarPayload {
  nomeEmpresa: string;
  cnpjEmpresa?: string;
  nomeUsuario: string;
  email: string;
  senha: string;
}
