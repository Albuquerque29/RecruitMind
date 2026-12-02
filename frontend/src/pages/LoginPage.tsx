import { useState, type FormEvent } from "react";
import { useNavigate } from "react-router-dom";
import { AlertCircle, BriefcaseBusiness, Lock, Mail, User, Building2 } from "lucide-react";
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
    <main className="flex min-h-screen items-center justify-center bg-slate-100 px-4 py-8">
      <div className="w-full max-w-md space-y-6">
        <div className="flex flex-col items-center text-center">
          <div className="mb-3 flex h-12 w-12 items-center justify-center rounded-xl bg-indigo-600 text-white shadow-sm">
            <BriefcaseBusiness className="h-6 w-6" />
          </div>
          <h1 className="text-2xl font-bold tracking-tight text-slate-900">
            RecruitMind
          </h1>
          <p className="text-sm text-slate-600">
            Plataforma inteligente de triagem e gestão de vagas
          </p>
        </div>

        <Card className="border-slate-200 shadow-sm">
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

            <CardTitle className="pt-2 text-lg">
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
    </main>
  );
}
