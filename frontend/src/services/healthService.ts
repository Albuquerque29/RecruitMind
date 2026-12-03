import { apiGet } from "@/services/api";
import type { HealthStatus } from "@/types/health";

export function verificarSaudeApi(): Promise<HealthStatus> {
    return apiGet<HealthStatus>("/health");
}