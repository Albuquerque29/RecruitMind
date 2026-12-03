import { useEffect, useState, type FormEvent } from "react";
import {
  AlertCircle,
  MapPin,
  Plus,
  Trash2,
  X,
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
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import {
  atualizarStatusVaga,
  criarVaga,
  excluirVaga,
  listarVagas,
} from "@/services/vagaService";
import type { CriarRequisitoPayload, Vaga } from "@/types/vaga";

const STATUS_CORES: Record<Vaga["status"], string> = {
  aberta: "bg-emerald-50 text-emerald-700 border-emerald-200",
  pausada: "bg-amber-50 text-amber-700 border-amber-200",
  rascunho: "bg-slate-100 text-slate-700 border-slate-200",
  encerrada: "bg-red-50 text-red-700 border-red-200",
};

export function VagasPage() {
  const [vagas, setVagas] = useState<Vaga[]>([]);
  const [carregando, setCarregando] = useState(true);
  const [erro, setErro] = useState<string | null>(null);
  const [mostrarFormulario, setMostrarFormulario] = useState(false);
  const [busca, setBusca] = useState("");
  const [filtroStatus, setFiltroStatus] = useState("todas");

  // Campos do formulário de nova vaga
  const [titulo, setTitulo] = useState("");
  const [descricao, setDescricao] = useState("");
  const [localizacao, setLocalizacao] = useState("");
  const [modalidade, setModalidade] = useState("remoto");
  const [requisitos, setRequisitos] = useState<CriarRequisitoPayload[]>([
    { descricao: "", tipo: "tecnico", obrigatorio: true, peso: 2 },
  ]);
  const [salvando, setSalvando] = useState(false);

  async function carregarVagas() {
    setCarregando(true);
    setErro(null);
    try {
      const dados = await listarVagas();
      setVagas(dados);
    } catch (err) {
      setErro(
        err instanceof Error ? err.message : "Erro ao carregar as vagas."
      );
    } finally {
      setCarregando(false);
    }
  }

  useEffect(() => {
    void carregarVagas();
  }, []);

  function adicionarRequisito() {
    setRequisitos((prev) => [
      ...prev,
      { descricao: "", tipo: "tecnico", obrigatorio: true, peso: 1 },
    ]);
  }

  function removerRequisito(index: number) {
    setRequisitos((prev) => prev.filter((_, i) => i !== index));
  }

  function atualizarRequisito(
    index: number,
    campo: keyof CriarRequisitoPayload,
    valor: string | boolean | number
  ) {
    setRequisitos((prev) =>
      prev.map((req, i) => (i === index ? { ...req, [campo]: valor } : req))
    );
  }

  async function aoCriarVaga(e: FormEvent) {
    e.preventDefault();
    setSalvando(true);
    setErro(null);

    try {
      const requisitosValidos = requisitos.filter(
        (r) => r.descricao.trim().length > 0
      );
      const nova = await criarVaga({
        titulo,
        descricao,
        localizacao: localizacao || undefined,
        modalidade,
        requisitos: requisitosValidos,
      });
      setVagas((prev) => [nova, ...prev]);
      setTitulo("");
      setDescricao("");
      setLocalizacao("");
      setModalidade("remoto");
      setRequisitos([
        { descricao: "", tipo: "tecnico", obrigatorio: true, peso: 2 },
      ]);
      setMostrarFormulario(false);
    } catch (err) {
      setErro(err instanceof Error ? err.message : "Erro ao criar vaga.");
    } finally {
      setSalvando(false);
    }
  }

  async function aoMudarStatus(vagaId: string, status: Vaga["status"]) {
    try {
      const atualizada = await atualizarStatusVaga(vagaId, status);
      setVagas((prev) =>
        prev.map((v) => (v.vagaId === vagaId ? atualizada : v))
      );
    } catch (err) {
      setErro(
        err instanceof Error ? err.message : "Erro ao atualizar status."
      );
    }
  }

  async function aoExcluir(vagaId: string) {
    try {
      await excluirVaga(vagaId);
      setVagas((prev) => prev.filter((v) => v.vagaId !== vagaId));
    } catch (err) {
      setErro(err instanceof Error ? err.message : "Erro ao excluir vaga.");
    }
  }

  const vagasFiltradas = vagas.filter((v) => {
    const bateBusca = v.titulo.toLowerCase().includes(busca.toLowerCase());
    const bateStatus = filtroStatus === "todas" || v.status === filtroStatus;
    return bateBusca && bateStatus;
  });

  return (
    <Layout>
      <div className="space-y-6">
        <div className="flex flex-wrap items-center justify-between gap-4">
          <div>
            <h1 className="text-2xl font-bold tracking-tight text-slate-900">
              Vagas
            </h1>
            <p className="text-sm text-slate-600">
              Cadastre vagas e defina os requisitos obrigatórios e desejáveis.
            </p>
          </div>
          <Button onClick={() => setMostrarFormulario((v) => !v)}>
            {mostrarFormulario ? (
              <>
                <X className="mr-1.5 h-4 w-4" />
                Cancelar
              </>
            ) : (
              <>
                <Plus className="mr-1.5 h-4 w-4" />
                Nova vaga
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

        {mostrarFormulario && (
          <Card className="border-indigo-200">
            <CardHeader>
              <CardTitle>Criar nova vaga</CardTitle>
              <CardDescription>
                Preencha os dados principais e os critérios de avaliação.
              </CardDescription>
            </CardHeader>
            <CardContent>
              <form onSubmit={aoCriarVaga} className="space-y-4">
                <div className="grid gap-4 md:grid-cols-2">
                  <div className="space-y-1.5">
                    <Label htmlFor="titulo">Título da vaga</Label>
                    <Input
                      id="titulo"
                      placeholder="Ex: Desenvolvedor Backend .NET Júnior"
                      value={titulo}
                      onChange={(e) => setTitulo(e.target.value)}
                      required
                    />
                  </div>
                  <div className="grid grid-cols-2 gap-3">
                    <div className="space-y-1.5">
                      <Label htmlFor="modalidade">Modalidade</Label>
                      <select
                        id="modalidade"
                        value={modalidade}
                        onChange={(e) => setModalidade(e.target.value)}
                        className="flex h-9 w-full rounded-md border border-input bg-transparent px-3 py-1 text-sm shadow-xs"
                      >
                        <option value="remoto">Remoto</option>
                        <option value="hibrido">Híbrido</option>
                        <option value="presencial">Presencial</option>
                      </select>
                    </div>
                    <div className="space-y-1.5">
                      <Label htmlFor="localizacao">Localização</Label>
                      <Input
                        id="localizacao"
                        placeholder="Ex: Recife - PE"
                        value={localizacao}
                        onChange={(e) => setLocalizacao(e.target.value)}
                      />
                    </div>
                  </div>
                </div>

                <div className="space-y-1.5">
                  <Label htmlFor="descricao">Descrição</Label>
                  <textarea
                    id="descricao"
                    rows={3}
                    placeholder="Descreva as responsabilidades e o perfil buscado..."
                    value={descricao}
                    onChange={(e) => setDescricao(e.target.value)}
                    className="w-full rounded-md border border-input bg-transparent px-3 py-2 text-sm shadow-xs"
                    required
                  />
                </div>

                <div className="space-y-2">
                  <div className="flex items-center justify-between">
                    <Label>Requisitos da vaga</Label>
                    <Button
                      type="button"
                      variant="outline"
                      size="sm"
                      onClick={adicionarRequisito}
                    >
                      <Plus className="mr-1 h-3.5 w-3.5" />
                      Adicionar requisito
                    </Button>
                  </div>

                  <div className="space-y-2">
                    {requisitos.map((req, index) => (
                      <div
                        key={index}
                        className="flex flex-wrap items-center gap-2 rounded-md border border-slate-200 bg-slate-50 p-2.5"
                      >
                        <Input
                          placeholder="Ex: Conhecimento em C# e .NET 8"
                          value={req.descricao}
                          onChange={(e) =>
                            atualizarRequisito(
                              index,
                              "descricao",
                              e.target.value
                            )
                          }
                          className="min-w-48 flex-1 bg-white"
                        />
                        <select
                          value={req.obrigatorio ? "true" : "false"}
                          onChange={(e) =>
                            atualizarRequisito(
                              index,
                              "obrigatorio",
                              e.target.value === "true"
                            )
                          }
                          className="h-9 rounded-md border border-input bg-white px-2.5 text-sm"
                        >
                          <option value="true">Obrigatório</option>
                          <option value="false">Desejável</option>
                        </select>
                        <Input
                          type="number"
                          min={1}
                          max={5}
                          value={req.peso}
                          onChange={(e) =>
                            atualizarRequisito(
                              index,
                              "peso",
                              Number(e.target.value) || 1
                            )
                          }
                          className="w-20 bg-white"
                          title="Peso (1 a 5)"
                        />
                        {requisitos.length > 1 && (
                          <Button
                            type="button"
                            variant="ghost"
                            size="icon-sm"
                            onClick={() => removerRequisito(index)}
                          >
                            <Trash2 className="h-4 w-4 text-slate-500" />
                          </Button>
                        )}
                      </div>
                    ))}
                  </div>
                </div>

                <div className="flex justify-end gap-2">
                  <Button type="submit" disabled={salvando}>
                    {salvando ? "Salvando..." : "Salvar vaga"}
                  </Button>
                </div>
              </form>
            </CardContent>
          </Card>
        )}

        <div className="flex flex-wrap items-center gap-3">
          <Input
            placeholder="Buscar vaga por título..."
            value={busca}
            onChange={(e) => setBusca(e.target.value)}
            className="max-w-xs bg-white"
          />
          <select
            value={filtroStatus}
            onChange={(e) => setFiltroStatus(e.target.value)}
            className="h-9 rounded-md border border-input bg-white px-3 text-sm"
          >
            <option value="todas">Todos os status</option>
            <option value="aberta">Aberta</option>
            <option value="pausada">Pausada</option>
            <option value="rascunho">Rascunho</option>
            <option value="encerrada">Encerrada</option>
          </select>
        </div>

        {carregando ? (
          <p className="text-sm text-slate-500">Carregando vagas...</p>
        ) : vagasFiltradas.length === 0 ? (
          <Card>
            <CardContent className="py-10 text-center text-sm text-slate-500">
              Nenhuma vaga encontrada.
            </CardContent>
          </Card>
        ) : (
          <div className="grid gap-4 md:grid-cols-2">
            {vagasFiltradas.map((vaga) => (
              <Card key={vaga.vagaId} className="flex flex-col justify-between">
                <CardHeader>
                  <div className="flex items-start justify-between gap-2">
                    <div>
                      <CardTitle className="text-lg">{vaga.titulo}</CardTitle>
                      <CardDescription className="mt-1 flex items-center gap-2 text-xs">
                        {vaga.modalidade && (
                          <span className="capitalize">{vaga.modalidade}</span>
                        )}
                        {vaga.localizacao && (
                          <span className="inline-flex items-center gap-1">
                            <MapPin className="h-3 w-3" />
                            {vaga.localizacao}
                          </span>
                        )}
                      </CardDescription>
                    </div>
                    <span
                      className={`rounded-full border px-2.5 py-0.5 text-xs font-medium capitalize ${
                        STATUS_CORES[vaga.status]
                      }`}
                    >
                      {vaga.status}
                    </span>
                  </div>
                </CardHeader>

                <CardContent className="space-y-4">
                  <p className="line-clamp-2 text-sm text-slate-600">
                    {vaga.descricao}
                  </p>

                  {vaga.requisitos.length > 0 && (
                    <div className="flex flex-wrap gap-1.5">
                      {vaga.requisitos.map((req) => (
                        <span
                          key={req.requisitoId}
                          className={`rounded-md px-2 py-0.5 text-xs ${
                            req.obrigatorio
                              ? "bg-indigo-50 text-indigo-700"
                              : "bg-slate-100 text-slate-700"
                          }`}
                        >
                          {req.descricao} (peso {req.peso})
                        </span>
                      ))}
                    </div>
                  )}

                  <div className="flex items-center justify-between border-t border-slate-100 pt-3">
                    <select
                      value={vaga.status}
                      onChange={(e) =>
                        aoMudarStatus(
                          vaga.vagaId,
                          e.target.value as Vaga["status"]
                        )
                      }
                      className="h-8 rounded-md border border-input bg-white px-2 text-xs"
                    >
                      <option value="aberta">Aberta</option>
                      <option value="pausada">Pausada</option>
                      <option value="rascunho">Rascunho</option>
                      <option value="encerrada">Encerrada</option>
                    </select>

                    <Button
                      variant="ghost"
                      size="sm"
                      onClick={() => aoExcluir(vaga.vagaId)}
                      className="text-red-600 hover:bg-red-50 hover:text-red-700"
                    >
                      <Trash2 className="mr-1 h-3.5 w-3.5" />
                      Excluir
                    </Button>
                  </div>
                </CardContent>
              </Card>
            ))}
          </div>
        )}
      </div>
    </Layout>
  );
}
