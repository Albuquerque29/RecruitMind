import { useState } from "react";
import {
  Activity,
  BriefcaseBusiness,
  Building2,
  CheckCircle2,
  LogOut,
  UserCheck,
} from "lucide-react";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { useAuth } from "@/contexts/AuthContext";
import { verificarSaudeApi } from "@/services/healthService";
import type { HealthStatus } from "@/types/health";

export function HomePage() {
  const { usuario, sair } = useAuth();
  const [saude, setSaude] = useState<HealthStatus | null>(null);
  const [carregando, setCarregando] = useState(false);

  async function testarConexao() {
    setCarregando(true);
    try {
      const dados = await verificarSaudeApi();
      setSaude(dados);
    } finally {
      setCarregando(false);
    }
  }

  return (
    <div className="min-h-screen bg-slate-50">
      <header className="border-b border-slate-200 bg-white">
        <div className="mx-auto flex max-w-5xl items-center justify-between px-6 py-4">
          <div className="flex items-center gap-2.5">
            <div className="flex h-9 w-9 items-center justify-center rounded-lg bg-indigo-600 text-white">
              <BriefcaseBusiness className="h-5 w-5" />
            </div>
            <div>
              <span className="text-base font-semibold text-slate-900">
                RecruitMind
              </span>
              <p className="text-xs text-slate-500">{usuario?.nomeEmpresa}</p>
            </div>
          </div>

          <div className="flex items-center gap-4">
            <div className="hidden text-right sm:block">
              <p className="text-sm font-medium text-slate-900">
                {usuario?.nome}
              </p>
              <p className="text-xs text-slate-500">{usuario?.perfil}</p>
            </div>
            <Button variant="outline" size="sm" onClick={sair}>
              <LogOut className="mr-1.5 h-4 w-4" />
              Sair
            </Button>
          </div>
        </div>
      </header>

      <main className="mx-auto max-w-5xl space-y-6 px-6 py-8">
        <div>
          <h1 className="text-2xl font-bold tracking-tight text-slate-900">
            Painel Inicial
          </h1>
          <p className="text-sm text-slate-600">
            Sessão autenticada via JWT e conectada ao PostgreSQL.
          </p>
        </div>

        <div className="grid gap-4 md:grid-cols-2">
          <Card>
            <CardHeader>
              <CardTitle className="flex items-center gap-2 text-base">
                <UserCheck className="h-4 w-4 text-indigo-600" />
                Usuário autenticado
              </CardTitle>
              <CardDescription>Dados retornados pelo token JWT</CardDescription>
            </CardHeader>
            <CardContent className="space-y-2 text-sm text-slate-700">
              <p>
                <span className="font-medium text-slate-900">Nome:</span>{" "}
                {usuario?.nome}
              </p>
              <p>
                <span className="font-medium text-slate-900">E-mail:</span>{" "}
                {usuario?.email}
              </p>
              <p className="flex items-center gap-1.5">
                <Building2 className="h-4 w-4 text-slate-400" />
                <span className="font-medium text-slate-900">Empresa:</span>{" "}
                {usuario?.nomeEmpresa}
              </p>
            </CardContent>
          </Card>

          <Card>
            <CardHeader>
              <CardTitle className="flex items-center gap-2 text-base">
                <Activity className="h-4 w-4 text-indigo-600" />
                Status da API
              </CardTitle>
              <CardDescription>Comunicação com o backend .NET 8</CardDescription>
            </CardHeader>
            <CardContent className="space-y-3">
              {saude && (
                <div className="flex items-center gap-2 rounded-md border border-emerald-200 bg-emerald-50 p-2.5 text-sm text-emerald-800">
                  <CheckCircle2 className="h-4 w-4 shrink-0" />
                  <span>
                    {saude.sistema} ({saude.status})
                  </span>
                </div>
              )}
              <Button
                variant="secondary"
                size="sm"
                onClick={testarConexao}
                disabled={carregando}
              >
                {carregando ? "Verificando..." : "Verificar API"}
              </Button>
            </CardContent>
          </Card>
        </div>
      </main>
    </div>
  );
}
