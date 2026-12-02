import {
  createContext,
  useContext,
  useEffect,
  useState,
  type ReactNode,
} from "react";
import {
  obterTokenSalvo,
  removerToken,
  salvarToken,
} from "@/services/api";
import {
  login as loginApi,
  obterPerfilAtual,
  registrar as registrarApi,
} from "@/services/authService";
import type {
  LoginPayload,
  RegistrarPayload,
  UsuarioLogado,
} from "@/types/auth";

interface AuthContextValue {
  usuario: UsuarioLogado | null;
  carregando: boolean;
  entrar: (payload: LoginPayload) => Promise<void>;
  criarConta: (payload: RegistrarPayload) => Promise<void>;
  sair: () => void;
}

const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [usuario, setUsuario] = useState<UsuarioLogado | null>(null);
  const [carregando, setCarregando] = useState(true);

  useEffect(() => {
    async function carregarSessao() {
      const token = obterTokenSalvo();
      if (!token) {
        setCarregando(false);
        return;
      }

      try {
        const perfil = await obterPerfilAtual();
        setUsuario(perfil);
      } catch {
        removerToken();
        setUsuario(null);
      } finally {
        setCarregando(false);
      }
    }

    void carregarSessao();
  }, []);

  async function entrar(payload: LoginPayload) {
    const resposta = await loginApi(payload);
    salvarToken(resposta.token);
    setUsuario(resposta.usuario);
  }

  async function criarConta(payload: RegistrarPayload) {
    const resposta = await registrarApi(payload);
    salvarToken(resposta.token);
    setUsuario(resposta.usuario);
  }

  function sair() {
    removerToken();
    setUsuario(null);
  }

  return (
    <AuthContext.Provider
      value={{ usuario, carregando, entrar, criarConta, sair }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error("useAuth deve ser usado dentro de AuthProvider.");
  }
  return context;
}
