import { BrowserRouter, Navigate, Route, Routes } from "react-router-dom";
import { ProtectedRoute } from "@/components/ProtectedRoute";
import { AuthProvider } from "@/contexts/AuthContext";
import { HomePage } from "@/pages/HomePage";
import { LoginPage } from "@/pages/LoginPage";
import { VagasPage } from "@/pages/VagasPage";
import { CandidaturasPage } from "@/pages/CandidaturasPage";
import { CandidaturaDetalhePage } from "@/pages/CandidaturaDetalhePage";
import { RelatoriosPage } from "@/pages/RelatoriosPage";
import { EquipePage } from "@/pages/EquipePage";

export function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Routes>
          <Route path="/login" element={<LoginPage />} />
          <Route
            path="/"
            element={
              <ProtectedRoute>
                <HomePage />
              </ProtectedRoute>
            }
          />
          <Route
            path="/vagas"
            element={
              <ProtectedRoute>
                <VagasPage />
              </ProtectedRoute>
            }
          />
          <Route
            path="/candidaturas"
            element={
              <ProtectedRoute>
                <CandidaturasPage />
              </ProtectedRoute>
            }
          />
          <Route
            path="/candidaturas/:id"
            element={
              <ProtectedRoute>
                <CandidaturaDetalhePage />
              </ProtectedRoute>
            }
          />
          <Route
            path="/relatorios"
            element={
              <ProtectedRoute>
                <RelatoriosPage />
              </ProtectedRoute>
            }
          />
          <Route
            path="/equipe"
            element={
              <ProtectedRoute>
                <EquipePage />
              </ProtectedRoute>
            }
          />
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  );
}

export default App;
