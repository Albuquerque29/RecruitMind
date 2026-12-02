import { useEffect, useState } from "react";
import { Activity, AlertCircle, CheckCircle2 } from "lucide-react";
import { Button } from "@/components/ui/button";
import {
    Card,
    CardContent,
    CardDescription,
    CardHeader,
    CardTitle,
} from "@/components/ui/card";
import { verificarSaudeApi } from "@/services/healthService";
import type { HealthStatus } from "@/types/health";

export function HomePage() {
    const [saude, setSaude] = useState<HealthStatus | null>(null);
    const [erro, setErro] = useState<string | null>(null);
    const [carregando, setCarregando] = useState(false);

    async function testarConexao() {
        setCarregando(true);
        setErro(null);

        try {
            const dados = await verificarSaudeApi();
            setSaude(dados);
        } catch {
            setSaude(null);
            setErro(
                "Não foi possível conectar na API (.NET). Verifique se ela está rodando na porta 5052."
            );
        } finally {
            setCarregando(false);
        }
    }

    useEffect(() => {
        void testarConexao();
    }, []);

    return (
        <main className="flex min-h-screen items-center justify-center bg-slate-50 p-6">
            <Card className="w-full max-w-md">
                <CardHeader>
                    <CardTitle className="flex items-center gap-2 text-2xl">
                        <Activity className="h-6 w-6 text-indigo-600" />
                        RecruitMind
                    </CardTitle>
                    <CardDescription>
                        Teste inicial de integração entre React + TypeScript e .NET 8
                    </CardDescription>
                </CardHeader>

                <CardContent className="space-y-4">
                    {saude && (
                        <div className="flex items-start gap-2 rounded-md border border-emerald-200 bg-emerald-50 p-3 text-sm text-emerald-800">
                            <CheckCircle2 className="mt-0.5 h-4 w-4 shrink-0" />
                            <div>
                                <p className="font-medium">
                                    API {saude.status}: {saude.sistema}
                                </p>
                                <p className="text-xs text-emerald-700">
                                    Resposta em: {new Date(saude.dataHora).toLocaleString("pt-BR")}
                                </p>
                            </div>
                        </div>
                    )}

                    {erro && (
                        <div className="flex items-start gap-2 rounded-md border border-red-200 bg-red-50 p-3 text-sm text-red-800">
                            <AlertCircle className="mt-0.5 h-4 w-4 shrink-0" />
                            <p>{erro}</p>
                        </div>
                    )}

                    <Button
                        onClick={testarConexao}
                        disabled={carregando}
                        className="w-full"
                    >
                        {carregando ? "Verificando..." : "Testar conexão com a API"}
                    </Button>
                </CardContent>
            </Card>
        </main>
    );
}