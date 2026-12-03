import type { ReactNode } from "react";
import { NavLink } from "react-router-dom";
import {
  LayoutDashboard,
  LogOut,
  Briefcase,
  Users,
  BarChart3,
  ShieldCheck,
} from "lucide-react";
import { Logo } from "@/components/Logo";
import { Button } from "@/components/ui/button";
import { useAuth } from "@/contexts/AuthContext";

export function Layout({ children }: { children: ReactNode }) {
  const { usuario, sair } = useAuth();

  const linkClass = ({ isActive }: { isActive: boolean }) =>
    `inline-flex items-center gap-1.5 rounded-lg px-3 py-1.5 text-sm font-medium transition-all ${
      isActive
        ? "bg-indigo-600 text-white shadow-xs"
        : "text-slate-600 hover:bg-slate-100 hover:text-slate-900"
    }`;

  const iniciais =
    usuario?.nome
      .split(" ")
      .slice(0, 2)
      .map((n) => n[0]?.toUpperCase())
      .join("") ?? "RM";

  return (
    <div className="min-h-screen bg-gradient-to-b from-slate-50 to-slate-100/70">
      <header className="sticky top-0 z-20 border-b border-slate-200/80 bg-white/90 backdrop-blur-md">
        <div className="mx-auto flex max-w-6xl items-center justify-between gap-4 px-6 py-3">
          <div className="flex items-center gap-6">
            <div className="flex flex-col">
              <Logo size="sm" />
              <span className="pl-10 text-[11px] font-medium text-slate-500">
                {usuario?.nomeEmpresa}
              </span>
            </div>

            <nav className="hidden items-center gap-1 md:flex">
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
              {usuario?.perfil === "administrador" && (
                <NavLink to="/equipe" className={linkClass}>
                  <ShieldCheck className="h-4 w-4" />
                  Equipe
                </NavLink>
              )}
            </nav>
          </div>

          <div className="flex items-center gap-3">
            <div className="flex items-center gap-2.5">
              <div className="flex h-8 w-8 items-center justify-center rounded-full bg-indigo-100 text-xs font-semibold text-indigo-700">
                {iniciais}
              </div>
              <div className="hidden text-right sm:block">
                <p className="text-sm font-medium leading-none text-slate-900">
                  {usuario?.nome}
                </p>
                <p className="mt-0.5 text-xs capitalize text-slate-500">
                  {usuario?.perfil}
                </p>
              </div>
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
