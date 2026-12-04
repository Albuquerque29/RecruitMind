import { apiGet, apiPatch, apiPost } from "@/services/api";
import type {
  CriarUsuarioEmpresaPayload,
  UsuarioEmpresa,
} from "@/types/usuario";

export function listarUsuariosEmpresa(): Promise<UsuarioEmpresa[]> {
  return apiGet<UsuarioEmpresa[]>("/usuarios");
}

export function criarUsuarioEmpresa(
  payload: CriarUsuarioEmpresaPayload
): Promise<UsuarioEmpresa> {
  return apiPost<UsuarioEmpresa>("/usuarios", payload);
}

export function atualizarAtivoUsuario(
  usuarioId: string,
  ativo: boolean
): Promise<UsuarioEmpresa> {
  return apiPatch<UsuarioEmpresa>(`/usuarios/${usuarioId}/ativo`, { ativo });
}
