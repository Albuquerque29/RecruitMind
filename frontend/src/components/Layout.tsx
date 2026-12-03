import type { ReactNode } from "react";
import { NavLink } from "react-router-dom";
import { BriefcaseBusiness, LayoutDashboard, LogOut, Briefcase, Users, BarChart3 } from "lucide-react";
import { Button } from "@/components/ui/button";
import { useAuth } from "@/contexts/AuthContext";

export function Layout({ children }: { children: ReactNode }) {
  const { usuario, sair } = useAuth();

  const linkClass = ({ isActive }: { isActive: boolean }) =>
    `inline-flex items-center gap-1.5 rounded-md px-3 py-1.5 text-sm font-medium transition-colors ${
      isActive
        ? "bg-indigo-50 text-indigo-700"
        : "text-slate-600 hover:bg-slate-100 hover:text-slate-900"
    }`;

  return (
    <div className="min-h-screen bg-slate-50">
      <header className="border-b border-slate-200 bg-white">
        <div className="mx-auto flex max-w-6xl items-center justify-between px-6 py-3.5">
          <div className="flex items-center gap-6">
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

            <nav className="flex items-center gap-1">
              <NavLink to="/" end className={linkClass}>
                <LayoutDashboard className="h-4 w-4" />
                Painel
              </NavLink>
              <NavLink to="/vagas" className={linkClass}>
                <Briefcase className="h-4 w-4" />
                Vagas
              </NavLink>
              <NavLink to="/candidaturas" className={linkClass}>
                <Users className="h-4 w-4" />
                Candidaturas
              </NavLink>
              <NavLink to="/relatorios" className={linkClass}>
                <BarChart3 className="h-4 w-4" />
                Relatórios
              </NavLink>
            </nav>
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

      <main className="mx-auto max-w-6xl px-6 py-8">{children}</main>
    </div>
  );
}
