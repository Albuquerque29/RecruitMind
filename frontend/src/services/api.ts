const API_BASE_URL =
  import.meta.env.VITE_API_URL ?? "http://localhost:5052/api";
const TOKEN_KEY = "recruitmind_token";

export function obterTokenSalvo(): string | null {
  return localStorage.getItem(TOKEN_KEY);
}

export function salvarToken(token: string): void {
  localStorage.setItem(TOKEN_KEY, token);
}

export function removerToken(): void {
  localStorage.removeItem(TOKEN_KEY);
}

async function tratarResposta<T>(response: Response): Promise<T> {
  if (!response.ok) {
    let mensagem = `Erro na API (${response.status})`;
    try {
      const erroJson = (await response.json()) as { mensagem?: string };
      if (erroJson.mensagem) {
        mensagem = erroJson.mensagem;
      }
    } catch {
      // mantém mensagem padrão
    }
    throw new Error(mensagem);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return response.json() as Promise<T>;
}

function montarHeaders(incluirJson = false): HeadersInit {
  const headers: Record<string, string> = {};
  if (incluirJson) {
    headers["Content-Type"] = "application/json";
  }

  const token = obterTokenSalvo();
  if (token) {
    headers["Authorization"] = `Bearer ${token}`;
  }

  return headers;
}

export async function apiGet<T>(endpoint: string): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${endpoint}`, {
    headers: montarHeaders(false),
  });
  return tratarResposta<T>(response);
}

export async function apiPost<T>(endpoint: string, body: unknown): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${endpoint}`, {
    method: "POST",
    headers: montarHeaders(true),
    body: JSON.stringify(body),
  });
  return tratarResposta<T>(response);
}

export async function apiPatch<T>(endpoint: string, body: unknown): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${endpoint}`, {
    method: "PATCH",
    headers: montarHeaders(true),
    body: JSON.stringify(body),
  });
  return tratarResposta<T>(response);
}

export async function apiDelete(endpoint: string): Promise<void> {
  const response = await fetch(`${API_BASE_URL}${endpoint}`, {
    method: "DELETE",
    headers: montarHeaders(false),
  });
  await tratarResposta<void>(response);
}

export async function apiPostFormData<T>(
  endpoint: string,
  formData: FormData
): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${endpoint}`, {
    method: "POST",
    headers: montarHeaders(false),
    body: formData,
  });
  return tratarResposta<T>(response);
}
