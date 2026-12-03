import { useEffect, useState, type FormEvent } from "react";
import { Link } from "react-router-dom";
import {
  AlertCircle,
  FileText,
  RefreshCw,
  Sparkles,
  Upload,
  UserPlus,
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
  atualizarStatusCandidatura,
  enviarCandidatura,
  listarCandidaturas,
  reprocessarCandidatura,
} from "@/services/candidaturaService";
import { listarVagas } from "@/services/vagaService";
import type { Candidatura, StatusCandidatura } from "@/types/candidatura";
import type { Vaga } from "@/types/vaga";

export function CandidaturasPage() {
  const [vagas, setVagas] = useState<Vaga[]>([]);
  const [candidaturas, setCandidaturas] = useState<Candidatura[]>([]);
  const [vagaFiltro, setVagaFiltro] = useState("");
  const [carregando, setCarregando] = useState(true);
  const [erro, setErro] = useState<string | null>(null);
  const [mostrarForm, setMostrarForm] = useState(false);

  // Formulário de envio
  const [vagaId, setVagaId] = useState("");
  const [nome, setNome] = useState("");
  const [email, setEmail] = useState("");
  const [telefone, setTelefone] = useState("");
  const [arquivo, setArquivo] = useState<File | null>(null);
  const [enviando, setEnviando] = useState(false);

  async function carregarTudo(filtroVagaId?: string) {
    setCarregando(true);
    setErro(null);
    try {
      const [listaVagas, listaCandidaturas] = await Promise.all([
        listarVagas(),
        listarCandidaturas(filtroVagaId || undefined),
      ]);
      setVagas(listaVagas);
      setCandidaturas(listaCandidaturas);
      if (!vagaId && listaVagas.length > 0) {
        setVagaId(listaVagas[0].vagaId);
      }
    } catch (err) {
      setErro(
        err instanceof Error ? err.message : "Erro ao carregar candidaturas."
      );
    } finally {
      setCarregando(false);
    }
  }

  useEffect(() => {
    void carregarTudo(vagaFiltro);
  }, [vagaFiltro]);

  async function aoEnviar(e: FormEvent) {
    e.preventDefault();
    if (!arquivo) {
      setErro("Selecione um arquivo PDF ou DOCX.");
      return;
    }

    setEnviando(true);
    setErro(null);
    try {
      const formData = new FormData();
      formData.append("vagaId", vagaId);
      formData.append("nome", nome);
      if (email) formData.append("email", email);
      if (telefone) formData.append("telefone", telefone);
      formData.append("arquivo", arquivo);

      await enviarCandidatura(formData);
      setNome("");
      setEmail("");
      setTelefone("");
      setArquivo(null);
      setMostrarForm(false);

      // Recarrega após breve pausa para dar tempo do worker processar
      setTimeout(() => {
        void carregarTudo(vagaFiltro);
      }, 1200);
    } catch (err) {
      setErro(
        err instanceof Error ? err.message : "Erro ao enviar candidatura."
      );
    } finally {
      setEnviando(false);
    }
  }

  async function aoMudarStatus(
    candidaturaId: string,
    status: StatusCandidatura
  ) {
    try {
      const atualizada = await atualizarStatusCandidatura(
        candidaturaId,
        status
      );
      setCandidaturas((prev) =>
        prev.map((c) => (c.candidaturaId === candidaturaId ? atualizada : c))
      );
    } catch (err) {
      setErro(
        err instanceof Error ? err.message : "Erro ao atualizar status."
      );
    }
  }

  function corPontuacao(pontuacao: number) {
    if (pontuacao >= 75) return "bg-emerald-50 text-emerald-700 border-emerald-200";
    if (pontuacao >= 50) return "bg-amber-50 text-amber-700 border-amber-200";
    return "bg-red-50 text-red-700 border-red-200";
  }

  return (
    <Layout>
      <div className="space-y-6">
        <div className="flex flex-wrap items-center justify-between gap-4">
          <div>
            <h1 className="text-2xl font-bold tracking-tight text-slate-900">
              Candidaturas e Triagem IA
            </h1>
            <p className="text-sm text-slate-600">
              Envie currículos em PDF ou DOCX e acompanhe o ranking por compatibilidade.
            </p>
          </div>
          <div className="flex items-center gap-2">
            <Button
              variant="outline"
              size="sm"
              onClick={() => carregarTudo(vagaFiltro)}
            >
              <RefreshCw className="mr-1.5 h-4 w-4" />
              Atualizar
            </Button>
            <Button onClick={() => setMostrarForm((v) => !v)}>
              {mostrarForm ? (
                <>
                  <X className="mr-1.5 h-4 w-4" />
                  Cancelar
                </>
              ) : (
                <>
                  <UserPlus className="mr-1.5 h-4 w-4" />
                  Enviar currículo
                </>
              )}
            </Button>
          </div>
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
              <CardTitle>Nova candidatura</CardTitle>
              <CardDescription>
                O currículo será salvo em área privada e analisado em segundo plano.
              </CardDescription>
            </CardHeader>
            <CardContent>
              <form onSubmit={aoEnviar} className="space-y-4">
                <div className="grid gap-4 md:grid-cols-2">
                  <div className="space-y-1.5">
                    <Label htmlFor="vagaId">Vaga</Label>
                    <select
                      id="vagaId"
                      value={vagaId}
                      onChange={(e) => setVagaId(e.target.value)}
                      className="flex h-9 w-full rounded-md border border-input bg-transparent px-3 py-1 text-sm shadow-xs"
                      required
                    >
                      {vagas.map((v) => (
                        <option key={v.vagaId} value={v.vagaId}>
                          {v.titulo}
                        </option>
                      ))}
                    </select>
                  </div>
                  <div className="space-y-1.5">
                    <Label htmlFor="nome">Nome do candidato</Label>
                    <Input
                      id="nome"
                      placeholder="Ex: Maria Oliveira"
                      value={nome}
                      onChange={(e) => setNome(e.target.value)}
                      required
                    />
                  </div>
                </div>

                <div className="grid gap-4 md:grid-cols-2">
                  <div className="space-y-1.5">
                    <Label htmlFor="email">E-mail (opcional)</Label>
                    <Input
                      id="email"
                      type="email"
                      placeholder="maria@email.com"
                      value={email}
                      onChange={(e) => setEmail(e.target.value)}
                    />
                  </div>
                  <div className="space-y-1.5">
                    <Label htmlFor="telefone">Telefone (opcional)</Label>
                    <Input
                      id="telefone"
                      placeholder="(81) 99999-9999"
                      value={telefone}
                      onChange={(e) => setTelefone(e.target.value)}
                    />
                  </div>
                </div>

                <div className="space-y-1.5">
                  <Label htmlFor="arquivo">Currículo (PDF ou DOCX)</Label>
                  <Input
                    id="arquivo"
                    type="file"
                    accept=".pdf,.docx"
                    onChange={(e) => setArquivo(e.target.files?.[0] ?? null)}
                    required
                  />
                </div>

                <div className="flex justify-end">
                  <Button type="submit" disabled={enviando || vagas.length === 0}>
                    <Upload className="mr-1.5 h-4 w-4" />
                    {enviando ? "Enviando..." : "Enviar e analisar"}
                  </Button>
                </div>
              </form>
            </CardContent>
          </Card>
        )}

        <div className="flex items-center gap-3">
          <Label htmlFor="filtroVaga" className="text-sm text-slate-600">
            Filtrar por vaga:
          </Label>
          <select
            id="filtroVaga"
            value={vagaFiltro}
            onChange={(e) => setVagaFiltro(e.target.value)}
            className="h-9 rounded-md border border-input bg-white px-3 text-sm"
          >
            <option value="">Todas as vagas</option>
            {vagas.map((v) => (
              <option key={v.vagaId} value={v.vagaId}>
                {v.titulo}
              </option>
            ))}
          </select>
        </div>

        {carregando ? (
          <p className="text-sm text-slate-500">Carregando candidaturas...</p>
        ) : candidaturas.length === 0 ? (
          <Card>
            <CardContent className="py-10 text-center text-sm text-slate-500">
              Nenhuma candidatura encontrada. Envie um currículo para iniciar a análise.
            </CardContent>
          </Card>
        ) : (
          <div className="space-y-4">
            {candidaturas.map((c) => (
              <Card key={c.candidaturaId}>
                <CardHeader>
                  <div className="flex flex-wrap items-start justify-between gap-3">
                    <div>
                      <CardTitle className="text-lg">{c.nomeCandidato}</CardTitle>
                      <CardDescription className="mt-1 flex flex-wrap items-center gap-3 text-xs">
                        <span className="font-medium text-slate-700">
                          Vaga: {c.tituloVaga}
                        </span>
                        {c.emailCandidato && <span>{c.emailCandidato}</span>}
                        {c.nomeArquivo && (
                          <span className="inline-flex items-center gap-1">
                            <FileText className="h-3 w-3" />
                            {c.nomeArquivo}
                          </span>
                        )}
                      </CardDescription>
                    </div>

                    <div className="flex items-center gap-2">
                      {c.analise ? (
                        <span
                          className={`inline-flex items-center gap-1 rounded-full border px-3 py-1 text-xs font-semibold ${corPontuacao(
                            c.analise.pontuacao
                          )}`}
                        >
                          <Sparkles className="h-3.5 w-3.5" />
                          {c.analise.pontuacao}% compatível
                        </span>
                      ) : (
                        <div className="flex items-center gap-2">
                          <span className="rounded-full border border-slate-200 bg-slate-100 px-3 py-1 text-xs text-slate-600">
                            Processamento: {c.statusProcessamentoCurriculo}
                          </span>
                          <Button
                            variant="outline"
                            size="xs"
                            onClick={async () => {
                              await reprocessarCandidatura(c.candidaturaId);
                              setTimeout(() => void carregarTudo(vagaFiltro), 1200);
                            }}
                          >
                            Reprocessar
                          </Button>
                        </div>
                      )}
                    </div>
                  </div>
                </CardHeader>

                <CardContent className="space-y-3">
                  {c.analise && (
                    <div className="rounded-md border border-slate-200 bg-slate-50 p-3 text-sm text-slate-700">
                      <p className="mb-1 text-xs font-semibold uppercase tracking-wide text-slate-500">
                        Justificativa ({c.analise.versaoModelo})
                      </p>
                      <p>{c.analise.justificativa}</p>
                    </div>
                  )}

                  <div className="flex flex-wrap items-center justify-between gap-2 border-t border-slate-100 pt-3">
                    <div className="flex items-center gap-2">
                      <span className="text-xs text-slate-500">
                        Etapa:
                      </span>
                      <select
                        value={c.status}
                        onChange={(e) =>
                          aoMudarStatus(
                            c.candidaturaId,
                            e.target.value as StatusCandidatura
                          )
                        }
                        className="h-8 rounded-md border border-input bg-white px-2.5 text-xs"
                      >
                        <option value="recebido">Recebido</option>
                        <option value="em_analise">Em análise</option>
                        <option value="selecionado">Selecionado</option>
                        <option value="entrevista">Entrevista</option>
                        <option value="aprovado">Aprovado</option>
                        <option value="rejeitado">Rejeitado</option>
                      </select>
                    </div>
                    <Button variant="outline" size="sm" asChild>
                      <Link to={`/candidaturas/${c.candidaturaId}`}>
                        Ver detalhes e entrevistas
                      </Link>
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
