import { apiGet, apiPost } from "@/services/api";
import type {
  AuthResponse,
  LoginPayload,
  RegistrarPayload,
  UsuarioLogado,
} from "@/types/auth";

export function login(payload: LoginPayload): Promise<AuthResponse> {
  return apiPost<AuthResponse>("/auth/login", payload);
}

export function registrar(payload: RegistrarPayload): Promise<AuthResponse> {
  return apiPost<AuthResponse>("/auth/registrar", payload);
}

export function obterPerfilAtual(): Promise<UsuarioLogado> {
  return apiGet<UsuarioLogado>("/auth/me");
}
