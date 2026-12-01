const API_BASE_URL = "http://localhost:5052/api";

export async function apiGet<T>(endpoint: string): Promise<T> {
    const response = await fetch(`${API_BASE_URL}${endpoint}`);

    if (!response.ok) {
        throw new Error(`Erro na API (${response.status})`);
    }

    return response.json() as Promise<T>;
}