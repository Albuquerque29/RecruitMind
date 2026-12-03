# RecruitMind

Plataforma de recrutamento e triagem inteligente de currículos desenvolvida com **.NET 8** (arquitetura em camadas + SOLID), **PostgreSQL** e **React + TypeScript + shadcn/ui**.

---

## Pré-requisitos na máquina

- **.NET 8 SDK** (`8.0+`)
- **Node.js** (`20+` LTS) e **npm**
- **PostgreSQL 16** (rodando na porta `5432`)

---

## 1. Clonar o repositório

```powershell
git clone https://github.com/Albuquerque29/RecruitMind.git
cd RecruitMind
```

---

## 2. Configurar e rodar o Backend (.NET 8)

1. Crie o arquivo `backend/RecruitMind.API/appsettings.Development.json` (ele é ignorado pelo Git para proteger senhas locais):

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=recruitmind;Username=postgres;Password=SUA_SENHA_POSTGRES"
  },
  "Jwt": {
    "Secret": "RecruitMind_ChaveSuperSecreta_Desenvolvimento_2026!",
    "Issuer": "RecruitMind",
    "Audience": "RecruitMind.Frontend",
    "ExpirationHours": 8
  }
}
```

*(Opcional)* Para ativar a análise via **Gemini**, adicione também:
```json
  "Gemini": {
    "ApiKey": "SUA_CHAVE_GEMINI"
  }
```
Sem essa chave, o sistema utiliza automaticamente o motor heurístico local por peso de requisitos.

2. Crie as tabelas no PostgreSQL usando as *Migrations* do Entity Framework Core:

```powershell
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef database update --project backend/RecruitMind.Infrastructure --startup-project backend/RecruitMind.API
```

3. Inicie a API:

```powershell
dotnet run --project backend/RecruitMind.API --launch-profile http
```

A API ficará disponível em `http://localhost:5052` (e o Swagger em `http://localhost:5052/swagger`).

---

## 3. Configurar e rodar o Frontend (React + TypeScript)

Em outro terminal:

```powershell
cd frontend
npm install
npm run dev
```

Acesse **`http://localhost:5173/`** no navegador, crie a conta inicial da empresa na aba **Criar conta** e comece a usar.
