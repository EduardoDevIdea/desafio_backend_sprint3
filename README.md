# Desafio Backend Sprint 3 — API Bancária com Interface Web

API REST completa em **ASP.NET Core (.NET 10)** com **Entity Framework Core**, **MySQL**, autenticação **JWT**, autorização por perfil e **interface web integrada** para operações de CRUD.

---

## 📋 Pré-requisitos

| Ferramenta | Versão | Como verificar |
|------------|--------|----------------|
| **.NET SDK** | **10.0** ou superior | `dotnet --version` |
| **MySQL Server** | 8.0 ou superior | Serviço rodando no Windows |
| **Visual Studio 2022/2026** | Com workload **"ASP.NET e desenvolvimento web"** | — |
| **MySQL Workbench** | (opcional, para inspecionar o banco) | — |

> ⚠️ **.NET 10 é obrigatório.** O projeto tem `<TargetFramework>net10.0</TargetFramework>`. Com apenas o SDK 8, o build falha.

> ⚠️ **Smart App Control (Windows 11):** se ao rodar aparecer *"Uma política de Controle de Aplicativo bloqueou este arquivo"*, desative temporariamente o **Smart App Control** em: **Segurança do Windows → Controle de aplicativos e navegador → Configurações do Controle Inteligente de Aplicativos → Desativado**. Reinicie o PC.

---

## 🚀 Como Executar

### 1. Descompactar e abrir no Visual Studio

1. Descompacte o `.zip` em uma pasta local (ex.: `C:\DesafioSprint3`).
2. Abra o **Visual Studio** → **"Abrir um projeto ou solução"**.
3. Selecione o arquivo **`.sln`** (ou o `desafio_backend_sprint3_Eduardo_Gomes_de_Santana.csproj`).

### 2. Configurar a string de conexão do MySQL (OBRIGATÓRIO)

O projeto **não versiona a senha do banco**. Crie/edite o arquivo **`appsettings.Development.json`** na pasta do projeto com:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=BancoDb;User=root;Password=SUA_SENHA_AQUI;"
  },
  "Jwt": {
    "Key": "uma-chave-bem-longa-e-aleatoria-com-no-minimo-32-caracteres-para-seguranca"
  }
}
