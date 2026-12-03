import { Link } from "react-router-dom";
import {
  ArrowRight,
  BarChart3,
  Briefcase,
  Building2,
  ShieldCheck,
  Users,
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

export function HomePage() {
  const { usuario } = useAuth();

  return (
    <Layout>
      <div className="space-y-8">
        <div className="rounded-2xl bg-gradient-to-r from-indigo-600 to-violet-600 p-8 text-white shadow-sm">
          <p className="text-xs font-medium uppercase tracking-wider text-indigo-100">
            Bem-vindo de volta
          </p>
          <h1 className="mt-1 text-3xl font-bold tracking-tight">
            Olá, {usuario?.nome}
          </h1>
          <p className="mt-2 max-w-xl text-sm text-indigo-100">
            Gerencie suas vagas, acompanhe a análise automática de currículos e
            organize entrevistas da {usuario?.nomeEmpresa} em um só lugar.
          </p>
          <div className="mt-6 flex flex-wrap gap-3">
            <Button variant="secondary" asChild>
              <Link to="/vagas">
                <Briefcase className="mr-2 h-4 w-4" />
                Gerenciar Vagas
              </Link>
            </Button>
            <Button
              variant="outline"
              className="border-white/30 bg-white/10 text-white hover:bg-white/20 hover:text-white"
              asChild
            >
              <Link to="/candidaturas">
                <Users className="mr-2 h-4 w-4" />
                Ver Candidaturas
              </Link>
            </Button>
          </div>
        </div>

        <div className="grid gap-4 md:grid-cols-3">
          <Card className="transition-shadow hover:shadow-md">
            <CardHeader>
              <CardTitle className="flex items-center gap-2 text-base">
                <Briefcase className="h-4 w-4 text-indigo-600" />
                Vagas e Requisitos
              </CardTitle>
              <CardDescription>
                Crie vagas e defina pesos para cada critério.
              </CardDescription>
            </CardHeader>
            <CardContent>
              <Button variant="ghost" size="sm" className="px-0" asChild>
                <Link to="/vagas">
                  Acessar vagas <ArrowRight className="ml-1.5 h-4 w-4" />
                </Link>
              </Button>
            </CardContent>
          </Card>

          <Card className="transition-shadow hover:shadow-md">
            <CardHeader>
              <CardTitle className="flex items-center gap-2 text-base">
                <Users className="h-4 w-4 text-indigo-600" />
                Triagem com IA
              </CardTitle>
              <CardDescription>
                Envie currículos em PDF/DOCX e veja o ranking.
              </CardDescription>
            </CardHeader>
            <CardContent>
              <Button variant="ghost" size="sm" className="px-0" asChild>
                <Link to="/candidaturas">
                  Abrir candidaturas <ArrowRight className="ml-1.5 h-4 w-4" />
                </Link>
              </Button>
            </CardContent>
          </Card>

          <Card className="transition-shadow hover:shadow-md">
            <CardHeader>
              <CardTitle className="flex items-center gap-2 text-base">
                <BarChart3 className="h-4 w-4 text-indigo-600" />
                Relatórios e Funil
              </CardTitle>
              <CardDescription>
                Acompanhe indicadores e etapas do processo.
              </CardDescription>
            </CardHeader>
            <CardContent>
              <Button variant="ghost" size="sm" className="px-0" asChild>
                <Link to="/relatorios">
                  Ver relatórios <ArrowRight className="ml-1.5 h-4 w-4" />
                </Link>
              </Button>
            </CardContent>
          </Card>
        </div>

        <Card>
          <CardContent className="flex flex-wrap items-center justify-between gap-4 py-4 text-sm text-slate-600">
            <div className="flex items-center gap-2">
              <Building2 className="h-4 w-4 text-slate-400" />
              <span>
                Empresa: <strong className="text-slate-900">{usuario?.nomeEmpresa}</strong>
              </span>
            </div>
            <div className="flex items-center gap-2">
              <ShieldCheck className="h-4 w-4 text-indigo-600" />
              <span>
                Perfil: <strong className="capitalize text-slate-900">{usuario?.perfil}</strong>
              </span>
            </div>
          </CardContent>
        </Card>
      </div>
    </Layout>
  );
}
