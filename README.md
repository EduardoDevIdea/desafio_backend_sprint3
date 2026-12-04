# Desafio Backend Sprint 3 — API Bancária com Interface Web

API REST completa em **ASP.NET Core (.NET 10)** com **Entity Framework Core**, **MySQL**, autenticação **JWT**, autorização por perfil e **interface web integrada** para operações de CRUD.

---

> ## ⚠️ AVISO IMPORTANTE — COMO RODAR A APLICAÇÃO
>
> A forma **recomendada e mais segura** de executar o projeto é pela **linha de comando**:
>
> ```bash
> dotnet run
> ```
>
> Execute no **terminal integrado do Visual Studio** (menu **Exibir > Terminal**) ou no **Git Bash**, dentro da pasta do projeto (onde está o `.csproj`).
>
> **Evite rodar com F5 (Start/Debug) no Visual Studio.** O F5 utiliza o perfil HTTPS (`https://localhost:7167`) e, em conjunto com o recurso **CSS Hot Reload** do Visual Studio, provoca o erro **`ERR_CONTENT_DECODING_FAILED`** no navegador — a página fica **em branco** e a interface web (login e dashboard) não é renderizada. Esse é um bug conhecido do Visual Studio 2026 com projetos .NET 10 que usam `MapStaticAssets()`: o VS injeta um script de hot reload no HTML **sem recomprimir** o conteúdo, mas mantém o cabeçalho `Content-Encoding: gzip`, e o navegador falha ao descomprimir.
>
> Rodar via `dotnet run` **não aciona o CSS Hot Reload**, portanto o problema não ocorre. Essa foi a alternativa mais rápida encontrada para executar o sistema **sem** precisar alterar configurações do Visual Studio ou do Windows (como desativar o Hot Reload ou o Smart App Control).
>
> **Resumo:** use `dotnet run` no terminal. Se for usar o F5, desative o **CSS Hot Reload** em **Ferramentas > Opções > Depurador > Geral**.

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
