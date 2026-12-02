import { useState } from "react";
import { Link } from "react-router-dom";
import {
  Activity,
  ArrowRight,
  Briefcase,
  Building2,
  CheckCircle2,
  UserCheck,
} from "lucide-react";
import { Layout } from "@/components/Layout";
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
  const { usuario } = useAuth();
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
    <Layout>
      <div className="space-y-6">
        <div className="flex flex-wrap items-center justify-between gap-4">
          <div>
            <h1 className="text-2xl font-bold tracking-tight text-slate-900">
              Painel Inicial
            </h1>
            <p className="text-sm text-slate-600">
              Gerencie suas vagas, requisitos e processos seletivos.
            </p>
          </div>
          <Button asChild>
            <Link to="/vagas">
              <Briefcase className="mr-2 h-4 w-4" />
              Ir para Vagas
              <ArrowRight className="ml-2 h-4 w-4" />
            </Link>
          </Button>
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
      </div>
    </Layout>
  );
}
