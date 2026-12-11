import { useEffect, useState, type FormEvent } from "react";
import { Link, useParams } from "react-router-dom";
import {
  ArrowLeft,
  Calendar,
  CheckCircle2,
  History,
  MessageSquare,
  Sparkles,
  XCircle,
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
  adicionarObservacao,
  agendarEntrevista,
  atualizarStatusEntrevista,
  obterDetalheCandidatura,
  revisarAnalise,
} from "@/services/pipelineService";
import type { CandidaturaDetalhe } from "@/types/pipeline";

export function CandidaturaDetalhePage() {
  const { id } = useParams<{ id: string }>();
  const [detalhe, setDetalhe] = useState<CandidaturaDetalhe | null>(null);
  const [carregando, setCarregando] = useState(true);

  const [dataHora, setDataHora] = useState("");
  const [modalidade, setModalidade] = useState("online");
  const [obsEntrevista, setObsEntrevista] = useState("");
  const [textoObservacao, setTextoObservacao] = useState("");
  const [editandoNota, setEditandoNota] = useState(false);
  const [novaPontuacao, setNovaPontuacao] = useState(0);
  const [novaJustificativa, setNovaJustificativa] = useState("");

  async function carregar() {
    if (!id) return;
    setCarregando(true);
    try {
      const dados = await obterDetalheCandidatura(id);
      setDetalhe(dados);
      if (dados.analise) {
        setNovaPontuacao(dados.analise.pontuacao);
        setNovaJustificativa(dados.analise.justificativa);
      }
    } finally {
      setCarregando(false);
    }
  }

  useEffect(() => {
    void carregar();
  }, [id]);

  async function aoAgendar(e: FormEvent) {
    e.preventDefault();
    if (!id || !dataHora) return;
    await agendarEntrevista(id, {
      dataHora,
      modalidade,
      observacoes: obsEntrevista || undefined,
    });
    setDataHora("");
    setObsEntrevista("");
    await carregar();
  }

  async function aoComentar(e: FormEvent) {
    e.preventDefault();
    if (!id || !textoObservacao.trim()) return;
    await adicionarObservacao(id, textoObservacao);
    setTextoObservacao("");
    await carregar();
  }

  async function aoRevisarNota(e: FormEvent) {
    e.preventDefault();
    if (!id) return;
    await revisarAnalise(id, novaPontuacao, novaJustificativa);
    setEditandoNota(false);
    await carregar();
  }

  async function aoMudarStatusEntrevista(
    entrevistaId: string,
    status: "realizada" | "cancelada"
  ) {
    await atualizarStatusEntrevista(entrevistaId, status);
    await carregar();
  }

  return (
    <Layout>
      <div className="space-y-6">
        <div className="flex items-center gap-3">
          <Button variant="outline" size="sm" asChild>
            <Link to="/candidaturas">
              <ArrowLeft className="mr-1.5 h-4 w-4" />
              Voltar
            </Link>
          </Button>
          <div>
            <h1 className="text-2xl font-bold tracking-tight text-slate-900">
              {detalhe?.nomeCandidato ?? "Detalhes da Candidatura"}
            </h1>
            {detalhe && (
              <p className="text-sm text-slate-600">
                Vaga: {detalhe.tituloVaga} | Etapa atual: {detalhe.status}
              </p>
            )}
          </div>
        </div>

        {carregando || !detalhe ? (
          <p className="text-sm text-slate-500">Carregando informações...</p>
        ) : (
          <div className="grid gap-6 lg:grid-cols-2">
            {detalhe.analise && (
              <Card className="lg:col-span-2">
                <CardHeader className="flex flex-row items-start justify-between gap-4">
                  <div>
                    <CardTitle className="flex items-center gap-2 text-base">
                      <Sparkles className="h-4 w-4 text-indigo-600" />
                      Análise de Compatibilidade ({detalhe.analise.pontuacao}%)
                    </CardTitle>
                    <CardDescription>
                      Modelo: {detalhe.analise.versaoModelo}
                    </CardDescription>
                  </div>
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => setEditandoNota((v) => !v)}
                  >
                    {editandoNota ? "Cancelar revisão" : "Revisar nota"}
                  </Button>
                </CardHeader>
                <CardContent className="space-y-4">
                  {editandoNota ? (
                    <form onSubmit={aoRevisarNota} className="space-y-3 rounded-md border border-slate-200 bg-slate-50 p-3">
                      <div className="space-y-1">
                        <Label htmlFor="novaPontuacao">Pontuação (0 a 100)</Label>
                        <Input
                          id="novaPontuacao"
                          type="number"
                          min={0}
                          max={100}
                          step="0.5"
                          value={novaPontuacao}
                          onChange={(e) => setNovaPontuacao(Number(e.target.value))}
                          className="w-32 bg-white"
                        />
                      </div>
                      <div className="space-y-1">
                        <Label htmlFor="novaJustificativa">Justificativa</Label>
                        <textarea
                          id="novaJustificativa"
                          rows={3}
                          value={novaJustificativa}
                          onChange={(e) => setNovaJustificativa(e.target.value)}
                          className="w-full rounded-md border border-input bg-white px-3 py-2 text-sm"
                        />
                      </div>
                      <Button type="submit" size="sm">
                        Salvar revisão
                      </Button>
                    </form>
                  ) : (
                    <p className="text-sm text-slate-700">
                      {detalhe.analise.justificativa}
                    </p>
                  )}

                  {detalhe.analise.criteriosJson && (() => {
                    try {
                      const lista = JSON.parse(detalhe.analise.criteriosJson) as {
                        requisito: string;
                        atendido: boolean;
                      }[];
                      if (!Array.isArray(lista) || lista.length === 0) return null;
                      return (
                        <div className="grid gap-2 pt-2 sm:grid-cols-2">
                          {lista.map((item, idx) => (
                            <div
                              key={idx}
                              className="flex items-center gap-2 rounded-md border border-slate-200 px-3 py-2 text-xs"
                            >
                              {item.atendido ? (
                                <CheckCircle2 className="h-4 w-4 shrink-0 text-emerald-600" />
                              ) : (
                                <XCircle className="h-4 w-4 shrink-0 text-slate-400" />
                              )}
                              <span className="text-slate-700">{item.requisito}</span>
                            </div>
                          ))}
                        </div>
                      );
                    } catch {
                      return null;
                    }
                  })()}
                </CardContent>
              </Card>
            )}

            <Card>
              <CardHeader>
                <CardTitle className="flex items-center gap-2 text-base">
                  <Calendar className="h-4 w-4 text-indigo-600" />
                  Entrevistas
                </CardTitle>
              </CardHeader>
              <CardContent className="space-y-4">
                <form onSubmit={aoAgendar} className="space-y-3 rounded-md border border-slate-200 bg-slate-50 p-3">
                  <div className="grid gap-2 sm:grid-cols-2">
                    <div className="space-y-1">
                      <Label htmlFor="dataHora">Data e hora</Label>
                      <Input
                        id="dataHora"
                        type="datetime-local"
                        value={dataHora}
                        onChange={(e) => setDataHora(e.target.value)}
                        className="bg-white"
                        required
                      />
                    </div>
                    <div className="space-y-1">
                      <Label htmlFor="modEntrevista">Modalidade</Label>
                      <select
                        id="modEntrevista"
                        value={modalidade}
                        onChange={(e) => setModalidade(e.target.value)}
                        className="flex h-9 w-full rounded-md border border-input bg-white px-2.5 text-sm"
                      >
                        <option value="online">Online</option>
                        <option value="presencial">Presencial</option>
                      </select>
                    </div>
                  </div>
                  <Input
                    placeholder="Observações ou link da reunião"
                    value={obsEntrevista}
                    onChange={(e) => setObsEntrevista(e.target.value)}
                    className="bg-white"
                  />
                  <Button type="submit" size="sm">
                    Agendar entrevista
                  </Button>
                </form>

                {detalhe.entrevistas.length === 0 ? (
                  <p className="text-xs text-slate-500">
                    Nenhuma entrevista agendada.
                  </p>
                ) : (
                  <ul className="space-y-2">
                    {detalhe.entrevistas.map((ent) => (
                      <li
                        key={ent.entrevistaId}
                        className="flex flex-wrap items-center justify-between gap-2 rounded-md border border-slate-200 p-2.5 text-sm"
                      >
                        <div>
                          <p className="font-medium text-slate-900">
                            {new Date(ent.dataHora).toLocaleString("pt-BR")} (
                            {ent.modalidade}) —{" "}
                            <span className="capitalize text-indigo-700">
                              {ent.status}
                            </span>
                          </p>
                          {ent.observacoes && (
                            <p className="text-xs text-slate-600">
                              {ent.observacoes}
                            </p>
                          )}
                        </div>
                        {ent.status === "agendada" && (
                          <div className="flex gap-1.5">
                            <Button
                              variant="outline"
                              size="xs"
                              onClick={() =>
                                aoMudarStatusEntrevista(
                                  ent.entrevistaId,
                                  "realizada"
                                )
                              }
                            >
                              Concluir
                            </Button>
                            <Button
                              variant="ghost"
                              size="xs"
                              className="text-red-600"
                              onClick={() =>
                                aoMudarStatusEntrevista(
                                  ent.entrevistaId,
                                  "cancelada"
                                )
                              }
                            >
                              Cancelar
                            </Button>
                          </div>
                        )}
                      </li>
                    ))}
                  </ul>
                )}
              </CardContent>
            </Card>

            <Card>
              <CardHeader>
                <CardTitle className="flex items-center gap-2 text-base">
                  <MessageSquare className="h-4 w-4 text-indigo-600" />
                  Observações do Recrutador
                </CardTitle>
              </CardHeader>
              <CardContent className="space-y-4">
                <form onSubmit={aoComentar} className="flex gap-2">
                  <Input
                    placeholder="Adicionar anotação sobre o candidato..."
                    value={textoObservacao}
                    onChange={(e) => setTextoObservacao(e.target.value)}
                    required
                  />
                  <Button type="submit" size="sm">
                    Salvar
                  </Button>
                </form>

                {detalhe.observacoes.length === 0 ? (
                  <p className="text-xs text-slate-500">
                    Nenhuma observação registrada.
                  </p>
                ) : (
                  <ul className="space-y-2">
                    {detalhe.observacoes.map((obs) => (
                      <li
                        key={obs.observacaoId}
                        className="rounded-md border border-slate-200 p-2.5 text-sm"
                      >
                        <p className="text-slate-800">{obs.texto}</p>
                        <p className="mt-1 text-xs text-slate-500">
                          {new Date(obs.criadaEm).toLocaleString("pt-BR")}
                        </p>
                      </li>
                    ))}
                  </ul>
                )}
              </CardContent>
            </Card>

            <Card className="lg:col-span-2">
              <CardHeader>
                <CardTitle className="flex items-center gap-2 text-base">
                  <History className="h-4 w-4 text-indigo-600" />
                  Histórico de Movimentação
                </CardTitle>
              </CardHeader>
              <CardContent>
                {detalhe.historicoStatus.length === 0 ? (
                  <p className="text-xs text-slate-500">
                    Nenhuma mudança de etapa registrada ainda.
                  </p>
                ) : (
                  <ul className="space-y-2 text-sm">
                    {detalhe.historicoStatus.map((h) => (
                      <li
                        key={h.historicoId}
                        className="flex flex-wrap items-center justify-between border-b border-slate-100 pb-2"
                      >
                        <span>
                          {h.statusAnterior ?? "inicial"} para{" "}
                          <strong className="text-slate-900">
                            {h.statusNovo}
                          </strong>
                        </span>
                        <span className="text-xs text-slate-500">
                          {new Date(h.alteradoEm).toLocaleString("pt-BR")}
                        </span>
                      </li>
                    ))}
                  </ul>
                )}
              </CardContent>
            </Card>
          </div>
        )}
      </div>
    </Layout>
  );
}
