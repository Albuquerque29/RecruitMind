import { useEffect, useState, type FormEvent } from "react";
import { AlertCircle, ShieldCheck, UserPlus, X } from "lucide-react";
import { Layout } from "@/components/Layout";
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
import {
  atualizarAtivoUsuario,
  criarUsuarioEmpresa,
  listarUsuariosEmpresa,
} from "@/services/usuarioService";
import type { UsuarioEmpresa } from "@/types/usuario";

export function EquipePage() {
  const [usuarios, setUsuarios] = useState<UsuarioEmpresa[]>([]);
  const [carregando, setCarregando] = useState(true);
  const [erro, setErro] = useState<string | null>(null);
  const [mostrarForm, setMostrarForm] = useState(false);

  const [nome, setNome] = useState("");
  const [email, setEmail] = useState("");
  const [senha, setSenha] = useState("");
  const [perfil, setPerfil] = useState<"recrutador" | "administrador">(
    "recrutador"
  );
  const [salvando, setSalvando] = useState(false);

  async function carregar() {
    setCarregando(true);
    setErro(null);
    try {
      const dados = await listarUsuariosEmpresa();
      setUsuarios(dados);
    } catch (err) {
      setErro(
        err instanceof Error ? err.message : "Erro ao carregar equipe."
      );
    } finally {
      setCarregando(false);
    }
  }

  useEffect(() => {
    void carregar();
  }, []);

  async function aoCriar(e: FormEvent) {
    e.preventDefault();
    setSalvando(true);
    setErro(null);
    try {
      const criado = await criarUsuarioEmpresa({ nome, email, senha, perfil });
      setUsuarios((prev) => [...prev, criado]);
      setNome("");
      setEmail("");
      setSenha("");
      setPerfil("recrutador");
      setMostrarForm(false);
    } catch (err) {
      setErro(err instanceof Error ? err.message : "Erro ao criar usuário.");
    } finally {
      setSalvando(false);
    }
  }

  async function aoAlternarAtivo(u: UsuarioEmpresa) {
    try {
      const atualizado = await atualizarAtivoUsuario(u.usuarioId, !u.ativo);
      setUsuarios((prev) =>
        prev.map((item) =>
          item.usuarioId === u.usuarioId ? atualizado : item
        )
      );
    } catch (err) {
      setErro(
        err instanceof Error ? err.message : "Erro ao atualizar usuário."
      );
    }
  }

  return (
    <Layout>
      <div className="space-y-6">
        <div className="flex flex-wrap items-center justify-between gap-4">
          <div>
            <h1 className="flex items-center gap-2 text-2xl font-bold tracking-tight text-slate-900">
              <ShieldCheck className="h-6 w-6 text-indigo-600" />
              Equipe (Admin)
            </h1>
            <p className="text-sm text-slate-600">
              Gerencie os recrutadores e administradores da sua empresa.
            </p>
          </div>
          <Button onClick={() => setMostrarForm((v) => !v)}>
            {mostrarForm ? (
              <>
                <X className="mr-1.5 h-4 w-4" />
                Cancelar
              </>
            ) : (
              <>
                <UserPlus className="mr-1.5 h-4 w-4" />
                Novo usuário
              </>
            )}
          </Button>
        </div>

        {erro && (
          <div className="flex items-center gap-2 rounded-md border border-red-200 bg-red-50 p-3 text-sm text-red-700">
            <AlertCircle className="h-4 w-4 shrink-0" />
            <p>{erro}</p>
          </div>
        )}

        {mostrarForm && (
          <Card className="border-indigo-200">
            <CardHeader>
              <CardTitle>Adicionar membro da equipe</CardTitle>
              <CardDescription>
                O usuário poderá acessar o painel com este e-mail e senha.
              </CardDescription>
            </CardHeader>
            <CardContent>
              <form onSubmit={aoCriar} className="grid gap-4 md:grid-cols-2">
                <div className="space-y-1.5">
                  <Label htmlFor="nomeUser">Nome</Label>
                  <Input
                    id="nomeUser"
                    value={nome}
                    onChange={(e) => setNome(e.target.value)}
                    required
                  />
                </div>
                <div className="space-y-1.5">
                  <Label htmlFor="emailUser">E-mail</Label>
                  <Input
                    id="emailUser"
                    type="email"
                    value={email}
                    onChange={(e) => setEmail(e.target.value)}
                    required
                  />
                </div>
                <div className="space-y-1.5">
                  <Label htmlFor="senhaUser">Senha inicial</Label>
                  <Input
                    id="senhaUser"
                    type="password"
                    minLength={6}
                    value={senha}
                    onChange={(e) => setSenha(e.target.value)}
                    required
                  />
                </div>
                <div className="space-y-1.5">
                  <Label htmlFor="perfilUser">Perfil</Label>
                  <select
                    id="perfilUser"
                    value={perfil}
                    onChange={(e) =>
                      setPerfil(
                        e.target.value as "recrutador" | "administrador"
                      )
                    }
                    className="flex h-9 w-full rounded-md border border-input bg-transparent px-3 text-sm"
                  >
                    <option value="recrutador">Recrutador</option>
                    <option value="administrador">Administrador</option>
                  </select>
                </div>
                <div className="flex justify-end md:col-span-2">
                  <Button type="submit" disabled={salvando}>
                    {salvando ? "Salvando..." : "Criar usuário"}
                  </Button>
                </div>
              </form>
            </CardContent>
          </Card>
        )}

        {carregando ? (
          <p className="text-sm text-slate-500">Carregando equipe...</p>
        ) : (
          <div className="grid gap-3 md:grid-cols-2">
            {usuarios.map((u) => (
              <Card key={u.usuarioId}>
                <CardContent className="flex items-center justify-between pt-6">
                  <div>
                    <p className="font-semibold text-slate-900">{u.nome}</p>
                    <p className="text-xs text-slate-500">{u.email}</p>
                    <div className="mt-2 flex items-center gap-2">
                      <span className="rounded-md bg-slate-100 px-2 py-0.5 text-xs capitalize text-slate-700">
                        {u.perfil}
                      </span>
                      <span
                        className={`rounded-md px-2 py-0.5 text-xs ${
                          u.ativo
                            ? "bg-emerald-50 text-emerald-700"
                            : "bg-red-50 text-red-700"
                        }`}
                      >
                        {u.ativo ? "Ativo" : "Inativo"}
                      </span>
                    </div>
                  </div>
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => aoAlternarAtivo(u)}
                  >
                    {u.ativo ? "Desativar" : "Ativar"}
                  </Button>
                </CardContent>
              </Card>
            ))}
          </div>
        )}
      </div>
    </Layout>
  );
}
