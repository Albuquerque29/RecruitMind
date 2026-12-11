import { useState, type FormEvent } from "react";
import { useNavigate } from "react-router-dom";
import {
  AlertCircle,
  Building2,
  CheckCircle2,
  Lock,
  Mail,
  Sparkles,
  User,
} from "lucide-react";
import { Logo } from "@/components/Logo";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { useAuth } from "@/contexts/AuthContext";

export function LoginPage() {
  const navigate = useNavigate();
  const { entrar, criarConta } = useAuth();

  const [modo, setModo] = useState<"login" | "registrar">("login");
  const [nomeEmpresa, setNomeEmpresa] = useState("");
  const [cnpjEmpresa, setCnpjEmpresa] = useState("");
  const [nomeUsuario, setNomeUsuario] = useState("");
  const [email, setEmail] = useState("");
  const [senha, setSenha] = useState("");
  const [erro, setErro] = useState<string | null>(null);
  const [enviando, setEnviando] = useState(false);

  async function aoEnviar(e: FormEvent) {
    e.preventDefault();
    setErro(null);
    setEnviando(true);

    try {
      if (modo === "login") {
        await entrar({ email, senha });
      } else {
        await criarConta({
          nomeEmpresa,
          cnpjEmpresa: cnpjEmpresa || undefined,
          nomeUsuario,
          email,
          senha,
        });
      }
      navigate("/", { replace: true });
    } catch (err) {
      setErro(
        err instanceof Error ? err.message : "Ocorreu um erro ao autenticar."
      );
    } finally {
      setEnviando(false);
    }
  }

  return (
    <main className="grid min-h-screen lg:grid-cols-2">
      <section className="hidden flex-col justify-between bg-gradient-to-br from-indigo-700 via-indigo-800 to-slate-900 p-12 text-white lg:flex">
        <Logo size="lg" light />

        <div className="max-w-md space-y-6">
          <div className="inline-flex items-center gap-2 rounded-full border border-white/20 bg-white/10 px-3 py-1 text-xs font-medium text-indigo-100">
            <Sparkles className="h-3.5 w-3.5" />
            Triagem inteligente de currículos
          </div>
          <h1 className="text-4xl font-bold leading-tight tracking-tight">
            Contrate mais rápido com análises claras e objetivas.
          </h1>
          <p className="text-sm leading-relaxed text-indigo-100/90">
            Centralize vagas, receba currículos em PDF ou DOCX e obtenha
            pontuação de compatibilidade com justificativa automática para cada
            candidato.
          </p>

          <ul className="space-y-3 pt-2 text-sm text-indigo-100">
            <li className="flex items-center gap-2.5">
              <CheckCircle2 className="h-4 w-4 text-emerald-300" />
              Extração automática de currículos em segundo plano
            </li>
            <li className="flex items-center gap-2.5">
              <CheckCircle2 className="h-4 w-4 text-emerald-300" />
              Ranking por requisitos obrigatórios e desejáveis
            </li>
            <li className="flex items-center gap-2.5">
              <CheckCircle2 className="h-4 w-4 text-emerald-300" />
              Pipeline completo de entrevistas e relatórios
            </li>
          </ul>
        </div>

        <p className="text-xs text-indigo-200/70">
          RecruitMind — Plataforma de Recrutamento e Seleção
        </p>
      </section>

      <section className="flex items-center justify-center bg-slate-50 px-6 py-10">
        <div className="w-full max-w-md space-y-6">
          <div className="flex justify-center lg:hidden">
            <Logo size="lg" />
          </div>

          <Card className="border-slate-200/80 shadow-md">
            <CardHeader className="space-y-1">
              <div className="grid grid-cols-2 gap-2 rounded-lg bg-slate-100 p-1">
                <button
                  type="button"
                  onClick={() => {
                    setModo("login");
                    setErro(null);
                  }}
                  className={`rounded-md py-1.5 text-sm font-medium transition-colors ${
                    modo === "login"
                      ? "bg-white text-slate-900 shadow-xs"
                      : "text-slate-600 hover:text-slate-900"
                  }`}
                >
                  Entrar
                </button>
                <button
                  type="button"
                  onClick={() => {
                    setModo("registrar");
                    setErro(null);
                  }}
                  className={`rounded-md py-1.5 text-sm font-medium transition-colors ${
                    modo === "registrar"
                      ? "bg-white text-slate-900 shadow-xs"
                      : "text-slate-600 hover:text-slate-900"
                  }`}
                >
                  Criar conta
                </button>
              </div>

              <CardTitle className="pt-2 text-xl">
                {modo === "login" ? "Acesse sua conta" : "Cadastre sua empresa"}
              </CardTitle>
              <CardDescription>
                {modo === "login"
                  ? "Informe seu e-mail e senha para continuar."
                  : "Crie o acesso inicial de administrador para sua empresa."}
              </CardDescription>
            </CardHeader>

            <CardContent>
              <form onSubmit={aoEnviar} className="space-y-4">
                {modo === "registrar" && (
                  <>
                    <div className="space-y-1.5">
                      <Label htmlFor="nomeEmpresa">Nome da empresa</Label>
                      <div className="relative">
                        <Building2 className="absolute left-3 top-2.5 h-4 w-4 text-slate-400" />
                        <Input
                          id="nomeEmpresa"
                          placeholder="Ex: TechRecruit Ltda"
                          value={nomeEmpresa}
                          onChange={(e) => setNomeEmpresa(e.target.value)}
                          className="pl-9"
                          required
                        />
                      </div>
                    </div>

                    <div className="space-y-1.5">
                      <Label htmlFor="cnpjEmpresa">CNPJ (opcional)</Label>
                      <Input
                        id="cnpjEmpresa"
                        placeholder="00.000.000/0001-00"
                        value={cnpjEmpresa}
                        onChange={(e) => setCnpjEmpresa(e.target.value)}
                      />
                    </div>

                    <div className="space-y-1.5">
                      <Label htmlFor="nomeUsuario">Seu nome</Label>
                      <div className="relative">
                        <User className="absolute left-3 top-2.5 h-4 w-4 text-slate-400" />
                        <Input
                          id="nomeUsuario"
                          placeholder="Ex: Thiago Silva"
                          value={nomeUsuario}
                          onChange={(e) => setNomeUsuario(e.target.value)}
                          className="pl-9"
                          required
                        />
                      </div>
                    </div>
                  </>
                )}

                <div className="space-y-1.5">
                  <Label htmlFor="email">E-mail</Label>
                  <div className="relative">
                    <Mail className="absolute left-3 top-2.5 h-4 w-4 text-slate-400" />
                    <Input
                      id="email"
                      type="email"
                      placeholder="voce@empresa.com"
                      value={email}
                      onChange={(e) => setEmail(e.target.value)}
                      className="pl-9"
                      required
                    />
                  </div>
                </div>

                <div className="space-y-1.5">
                  <Label htmlFor="senha">Senha</Label>
                  <div className="relative">
                    <Lock className="absolute left-3 top-2.5 h-4 w-4 text-slate-400" />
                    <Input
                      id="senha"
                      type="password"
                      placeholder="Mínimo 6 caracteres"
                      value={senha}
                      onChange={(e) => setSenha(e.target.value)}
                      className="pl-9"
                      required
                      minLength={6}
                    />
                  </div>
                </div>

                {erro && (
                  <div className="flex items-start gap-2 rounded-md border border-red-200 bg-red-50 p-3 text-sm text-red-700">
                    <AlertCircle className="mt-0.5 h-4 w-4 shrink-0" />
                    <p>{erro}</p>
                  </div>
                )}

                <Button type="submit" className="w-full" disabled={enviando}>
                  {enviando
                    ? "Processando..."
                    : modo === "login"
                      ? "Entrar"
                      : "Criar conta e entrar"}
                </Button>
              </form>
            </CardContent>
          </Card>
        </div>
      </section>
    </main>
  );
}
