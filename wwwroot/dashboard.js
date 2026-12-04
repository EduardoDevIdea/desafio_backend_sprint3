// ============================================================
// dashboard.js — Passos 13 e 14
// - Passo 13: listagem dinâmica de contas (GET /api/contas)
// - Passo 14: modal de cadastro (POST /api/contas)
// ============================================================

// ========== Configuração inicial ==========

// Recupera o token do sessionStorage. Se não existir, volta para o login.
const token = sessionStorage.getItem('jwtToken');
if (!token) {
    window.location.href = '/index.html';
}

// Extrai o nome do usuário do payload do JWT (para exibir na topbar)
function extrairNomeDoToken(jwt) {
    try {
        // O JWT tem 3 partes separadas por "."; a do meio é o payload (base64url)
        const payload = JSON.parse(atob(jwt.split('.')[1]));
        // O claim "name" ou "sub" (subject) contém o username
        return payload.name || payload.sub || 'Usuário';
    } catch {
        return 'Usuário';
    }
}

// ========== Funções auxiliares ==========

// Monta os headers padrão para chamadas autenticadas
function authHeaders(extra = {}) {
    return {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json',
        ...extra
    };
}

// Exibe uma mensagem de feedback na tela principal
function mostrarMensagem(texto, tipo = 'success') {
    const el = document.getElementById('message');
    el.textContent = texto;
    el.className = `message ${tipo}`;
    // Limpa a mensagem após 4 segundos
    setTimeout(() => { el.className = 'message hidden'; }, 4000);
}

// Formata número para Real brasileiro
function formatarMoeda(valor) {
    return new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(valor);
}

// ========== Listagem de contas (Passo 13) ==========

async function carregarContas() {
    const tbody = document.getElementById('contas-tbody');
    const emptyState = document.getElementById('empty-state');

    try {
        // Chama GET /api/contas com o token JWT
        const response = await fetch('/api/contas', {
            method: 'GET',
            headers: authHeaders()
        });

        // Se o token expirou ou é inválido, volta para o login
        if (response.status === 401) {
            sessionStorage.removeItem('jwtToken');
            window.location.href = '/index.html';
            return;
        }

        if (!response.ok) {
            throw new Error(`Erro ao carregar contas (HTTP ${response.status}).`);
        }

        const contas = await response.json();

        // Limpa a tabela
        tbody.innerHTML = '';

        if (contas.length === 0) {
            emptyState.classList.remove('hidden');
            return;
        }

        emptyState.classList.add('hidden');

        // Cria uma linha por conta
        contas.forEach(conta => {
            const tr = document.createElement('tr');
            tr.innerHTML = `
                <td>${conta.id}</td>
                <td>${conta.numeroConta}</td>
                <td>${conta.titular}</td>
                <td><span class="badge badge-${conta.tipoConta.toLowerCase()}">${conta.tipoConta}</span></td>
                <td class="saldo">${formatarMoeda(conta.saldo)}</td>
                <td class="acoes">
                    <button class="btn-edit" data-id="${conta.id}" disabled title="Disponível no Passo 15">Editar</button>
                    <button class="btn-delete" data-id="${conta.id}" disabled title="Disponível no Passo 15">Excluir</button>
                </td>
            `;
            tbody.appendChild(tr);
        });
    } catch (error) {
        mostrarMensagem(error.message, 'error');
    }
}

// ========== Modal de cadastro (Passo 14) ==========

// Referências aos elementos do modal
const modal = document.getElementById('account-modal');
const form = document.getElementById('account-form');
const submitBtn = document.getElementById('submit-btn');
const modalMessage = document.getElementById('modal-message');

// Abre o modal limpando o formulário e restaurando o estado inicial
function abrirModal() {
    form.reset();
    // Restaura o valor padrão do saldo
    document.getElementById('saldoInicial').value = '0';
    // Esconde campos condicionais (o tipo ainda não foi escolhido)
    atualizarCamposCondicionais();
    // Limpa mensagem anterior
    modalMessage.className = 'message hidden';
    // Mostra o modal
    modal.classList.remove('hidden');
}

// Fecha o modal
function fecharModal() {
    modal.classList.add('hidden');
}

// Mostra/esconde os campos específicos conforme o tipo de conta escolhido
function atualizarCamposCondicionais() {
    const tipo = document.getElementById('tipoConta').value;
    document.getElementById('campo-taxa-saque').classList.toggle('hidden', tipo !== 'corrente');
    document.getElementById('campo-taxa-rendimento').classList.toggle('hidden', tipo !== 'poupanca');
    document.getElementById('campo-limite-emprestimo').classList.toggle('hidden', tipo !== 'empresarial');
}

// Envia o formulário para POST /api/contas
async function cadastrarConta(event) {
    event.preventDefault();   // impede o envio "tradicional" do form (recarregar a página)
    submitBtn.disabled = true;
    modalMessage.className = 'message hidden';

    // Monta o DTO a partir dos campos
    const tipo = document.getElementById('tipoConta').value;
    const dto = {
        numeroConta: document.getElementById('numeroConta').value.trim(),
        titular: document.getElementById('titular').value.trim(),
        saldoInicial: parseFloat(document.getElementById('saldoInicial').value) || 0,
        tipoConta: tipo
    };

    // Adiciona o campo específico do tipo escolhido (a API aceita os 3 como nullable)
    if (tipo === 'corrente') {
        dto.taxaSaque = parseFloat(document.getElementById('taxaSaque').value) || 0;
    } else if (tipo === 'poupanca') {
        dto.taxaRendimento = parseFloat(document.getElementById('taxaRendimento').value) || 0;
    } else if (tipo === 'empresarial') {
        dto.limiteEmprestimo = parseFloat(document.getElementById('limiteEmprestimo').value) || 0;
    }

    try {
        const response = await fetch('/api/contas', {
            method: 'POST',
            headers: authHeaders(),
            body: JSON.stringify(dto)
        });

        // Token expirado → volta ao login
        if (response.status === 401) {
            sessionStorage.removeItem('jwtToken');
            window.location.href = '/index.html';
            return;
        }

        // Erros (400 validação / 400 negócio / 500)
        if (!response.ok) {
            let mensagem = `Erro ao cadastrar (HTTP ${response.status}).`;
            try {
                const erro = await response.json();
                if (erro.mensagem) {
                    // Erro de negócio (ex.: número duplicado) → { mensagem: "..." }
                    mensagem = erro.mensagem;
                } else if (erro.errors) {
                    // ProblemDetails do [ApiController] (validação) → { errors: { campo: ["msg"] } }
                    const lista = Object.values(erro.errors).flat();
                    mensagem = lista.join(' ');
                }
            } catch { /* corpo não era JSON */ }
            throw new Error(mensagem);
        }

        // Sucesso: fecha o modal, avisa o usuário e recarrega a tabela
        fecharModal();
        mostrarMensagem('Conta cadastrada com sucesso!', 'success');
        await carregarContas();

    } catch (error) {
        modalMessage.textContent = error.message;
        modalMessage.className = 'message error';
    } finally {
        submitBtn.disabled = false;
    }
}

// ========== Inicialização ==========

document.addEventListener('DOMContentLoaded', () => {
    // Mostra o nome do usuário na topbar
    document.getElementById('user-info').textContent = `Olá, ${extrairNomeDoToken(token)}`;

    // Logout
    document.getElementById('logout-btn').addEventListener('click', () => {
        sessionStorage.removeItem('jwtToken');
        window.location.href = '/index.html';
    });

    // Atualizar tabela
    document.getElementById('reload-btn').addEventListener('click', carregarContas);

    // Nova conta → abre modal
    document.getElementById('new-account-btn').addEventListener('click', abrirModal);

    // Fechar modal (botão X e botão Cancelar)
    document.getElementById('close-modal-btn').addEventListener('click', fecharModal);
    document.getElementById('cancel-btn').addEventListener('click', fecharModal);

    // Fechar modal clicando fora do conteúdo (no fundo escuro)
    modal.addEventListener('click', (e) => {
        if (e.target === modal) fecharModal();
    });

    // Fechar modal com Esc
    document.addEventListener('keydown', (e) => {
        if (e.key === 'Escape' && !modal.classList.contains('hidden')) fecharModal();
    });

    // Tipo de conta mudou → mostra/esconde campos condicionais
    document.getElementById('tipoConta').addEventListener('change', atualizarCamposCondicionais);

    // Submit do formulário
    form.addEventListener('submit', cadastrarConta);

    // Carrega a lista inicial
    carregarContas();
});