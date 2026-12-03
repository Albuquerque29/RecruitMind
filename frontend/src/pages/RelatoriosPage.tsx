import { useEffect, useState } from "react";
import { BarChart3, Briefcase, Calendar, Sparkles, Users } from "lucide-react";
import { Layout } from "@/components/Layout";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { obterRelatorios } from "@/services/pipelineService";
import type { RelatorioResumo } from "@/types/pipeline";

export function RelatoriosPage() {
  const [relatorio, setRelatorio] = useState<RelatorioResumo | null>(null);
  const [carregando, setCarregando] = useState(true);

  useEffect(() => {
    async function carregar() {
      try {
        const dados = await obterRelatorios();
        setRelatorio(dados);
      } finally {
        setCarregando(false);
      }
    }
    void carregar();
  }, []);

  return (
    <Layout>
      <div className="space-y-6">
        <div>
          <h1 className="text-2xl font-bold tracking-tight text-slate-900">
            Relatórios
          </h1>
          <p className="text-sm text-slate-600">
            Visão geral das vagas, candidaturas e compatibilidade média.
          </p>
        </div>

        {carregando || !relatorio ? (
          <p className="text-sm text-slate-500">Carregando indicadores...</p>
        ) : (
          <>
            <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
              <Card>
                <CardHeader className="pb-2">
                  <CardDescription className="flex items-center gap-1.5">
                    <Briefcase className="h-4 w-4 text-indigo-600" />
                    Vagas abertas
                  </CardDescription>
                  <CardTitle className="text-3xl">
                    {relatorio.vagasAbertas}
                  </CardTitle>
                </CardHeader>
                <CardContent className="text-xs text-slate-500">
                  Total cadastradas: {relatorio.totalVagas}
                </CardContent>
              </Card>

              <Card>
                <CardHeader className="pb-2">
                  <CardDescription className="flex items-center gap-1.5">
                    <Users className="h-4 w-4 text-indigo-600" />
                    Candidaturas
                  </CardDescription>
                  <CardTitle className="text-3xl">
                    {relatorio.totalCandidaturas}
                  </CardTitle>
                </CardHeader>
                <CardContent className="text-xs text-slate-500">
                  Currículos recebidos
                </CardContent>
              </Card>

              <Card>
                <CardHeader className="pb-2">
                  <CardDescription className="flex items-center gap-1.5">
                    <Sparkles className="h-4 w-4 text-indigo-600" />
                    Média de compatibilidade
                  </CardDescription>
                  <CardTitle className="text-3xl">
                    {relatorio.mediaCompatibilidade}%
                  </CardTitle>
                </CardHeader>
                <CardContent className="text-xs text-slate-500">
                  Pontuação média das análises
                </CardContent>
              </Card>

              <Card>
                <CardHeader className="pb-2">
                  <CardDescription className="flex items-center gap-1.5">
                    <Calendar className="h-4 w-4 text-indigo-600" />
                    Entrevistas agendadas
                  </CardDescription>
                  <CardTitle className="text-3xl">
                    {relatorio.entrevistasAgendadas}
                  </CardTitle>
                </CardHeader>
                <CardContent className="text-xs text-slate-500">
                  Próximas entrevistas
                </CardContent>
              </Card>
            </div>

            <Card>
              <CardHeader>
                <CardTitle className="flex items-center gap-2 text-base">
                  <BarChart3 className="h-4 w-4 text-indigo-600" />
                  Funil por etapa
                </CardTitle>
              </CardHeader>
              <CardContent>
                {relatorio.funilPorEtapa.length === 0 ? (
                  <p className="text-sm text-slate-500">
                    Sem movimentações registradas ainda.
                  </p>
                ) : (
                  <div className="space-y-3">
                    {relatorio.funilPorEtapa.map((etapa) => (
                      <div
                        key={etapa.status}
                        className="flex items-center justify-between rounded-md border border-slate-200 px-4 py-2.5 text-sm"
                      >
                        <span className="font-medium capitalize text-slate-800">
                          {etapa.status.replace("_", " ")}
                        </span>
                        <span className="font-semibold text-indigo-700">
                          {etapa.quantidade}
                        </span>
                      </div>
                    ))}
                  </div>
                )}
              </CardContent>
            </Card>
          </>
        )}
      </div>
    </Layout>
  );
}
