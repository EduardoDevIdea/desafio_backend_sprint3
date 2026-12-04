// ============================================================
// dashboard.js — Passos 13, 14 e 15
// - Passo 13: listagem dinâmica (GET /api/contas)
// - Passo 14: modal de cadastro (POST /api/contas)
// - Passo 15: edição (PUT) e exclusão (DELETE) via interface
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
        const payload = JSON.parse(atob(jwt.split('.')[1]));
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
        const response = await fetch('/api/contas', {
            method: 'GET',
            headers: authHeaders()
        });

        if (response.status === 401) {
            sessionStorage.removeItem('jwtToken');
            window.location.href = '/index.html';
            return;
        }

        if (!response.ok) {
            throw new Error(`Erro ao carregar contas (HTTP ${response.status}).`);
        }

        const contas = await response.json();
        tbody.innerHTML = '';

        if (contas.length === 0) {
            emptyState.classList.remove('hidden');
            return;
        }

        emptyState.classList.add('hidden');

        contas.forEach(conta => {
            const tr = document.createElement('tr');
            tr.innerHTML = `
                <td>${conta.id}</td>
                <td>${conta.numeroConta}</td>
                <td>${conta.titular}</td>
                <td><span class="badge badge-${conta.tipoConta.toLowerCase()}">${conta.tipoConta}</span></td>
                <td class="saldo">${formatarMoeda(conta.saldo)}</td>
                <td class="acoes">
                    <button class="btn-edit" data-id="${conta.id}">Editar</button>
                    <button class="btn-delete" data-id="${conta.id}">Excluir</button>
                </td>
            `;
            tbody.appendChild(tr);
        });
    } catch (error) {
        mostrarMensagem(error.message, 'error');
    }
}

// ========== Modal — cadastro e edição (Passos 14 e 15) ==========

const modal = document.getElementById('account-modal');
const form = document.getElementById('account-form');
const submitBtn = document.getElementById('submit-btn');
const modalMessage = document.getElementById('modal-message');
const modalTitle = document.getElementById('modal-title');

// Estado do modal: 'criar' ou 'editar'
let modoEdicao = false;
let contaEditandoId = null;

// Abre o modal. Se `conta` for passada, entra em modo edição.
function abrirModal(conta = null) {
    form.reset();
    modalMessage.className = 'message hidden';

    if (conta) {
        // Modo edição: preenche os campos
        modoEdicao = true;
        contaEditandoId = conta.id;

        modalTitle.textContent = 'Editar Conta';
        submitBtn.textContent = 'Salvar';

        document.getElementById('numeroConta').value = conta.numeroConta;
        document.getElementById('numeroConta').readOnly = true;   // não se altera número
        document.getElementById('titular').value = conta.titular;
        document.getElementById('saldoInicial').value = conta.saldo;
        document.getElementById('saldoInicial').readOnly = true; // saldo não é alterado por aqui
        document.getElementById('tipoConta').value = conta.tipoConta.toLowerCase();
        document.getElementById('tipoConta').disabled = true;    // tipo não é alterado por aqui
    } else {
        // Modo criação
        modoEdicao = false;
        contaEditandoId = null;

        modalTitle.textContent = 'Nova Conta';
        submitBtn.textContent = 'Cadastrar';

        document.getElementById('numeroConta').readOnly = false;
        document.getElementById('saldoInicial').readOnly = false;
        document.getElementById('saldoInicial').value = '0';
        document.getElementById('tipoConta').disabled = false;
    }

    atualizarCamposCondicionais();
    modal.classList.remove('hidden');
}

function fecharModal() {
    modal.classList.add('hidden');
}

// Mostra/esconde os campos específicos conforme o tipo de conta
function atualizarCamposCondicionais() {
    const tipo = document.getElementById('tipoConta').value;
    document.getElementById('campo-taxa-saque').classList.toggle('hidden', tipo !== 'corrente');
    document.getElementById('campo-taxa-rendimento').classList.toggle('hidden', tipo !== 'poupanca');
    document.getElementById('campo-limite-emprestimo').classList.toggle('hidden', tipo !== 'empresarial');
}

// Envia o formulário: POST se modo criação, PUT se modo edição
async function salvarConta(event) {
    event.preventDefault();
    submitBtn.disabled = true;
    modalMessage.className = 'message hidden';

    const tipo = document.getElementById('tipoConta').value;
    const titular = document.getElementById('titular').value.trim();

    let url, method, body;

    if (modoEdicao) {
        // PUT /api/contas/{id} — só o Titular é alterável (ContaUpdateDto)
        url = `/api/contas/${contaEditandoId}`;
        method = 'PUT';
        body = JSON.stringify({ titular });
    } else {
        // POST /api/contas
        const dto = {
            numeroConta: document.getElementById('numeroConta').value.trim(),
            titular,
            saldoInicial: parseFloat(document.getElementById('saldoInicial').value) || 0,
            tipoConta: tipo
        };

        if (tipo === 'corrente') {
            dto.taxaSaque = parseFloat(document.getElementById('taxaSaque').value) || 0;
        } else if (tipo === 'poupanca') {
            dto.taxaRendimento = parseFloat(document.getElementById('taxaRendimento').value) || 0;
        } else if (tipo === 'empresarial') {
            dto.limiteEmprestimo = parseFloat(document.getElementById('limiteEmprestimo').value) || 0;
        }

        url = '/api/contas';
        method = 'POST';
        body = JSON.stringify(dto);
    }

    try {
        const response = await fetch(url, {
            method,
            headers: authHeaders(),
            body
        });

        // Token expirado/inválido
        if (response.status === 401) {
            sessionStorage.removeItem('jwtToken');
            window.location.href = '/index.html';
            return;
        }

        // Sem permissão (User tentando PUT)
        if (response.status === 403) {
            throw new Error('Você não tem permissão para esta operação. Apenas administradores podem editar contas.');
        }

        // Conta não encontrada (removida por outro usuário)
        if (response.status === 404) {
            throw new Error('Conta não encontrada. Ela pode ter sido removida.');
        }

        // Outros erros (400 validação/negócio, 500)
        if (!response.ok) {
            let mensagem = `Erro ao salvar (HTTP ${response.status}).`;
            try {
                const erro = await response.json();
                if (erro.mensagem) mensagem = erro.mensagem;
                else if (erro.errors) {
                    const lista = Object.values(erro.errors).flat();
                    mensagem = lista.join(' ');
                }
            } catch { /* não era JSON */ }
            throw new Error(mensagem);
        }

        // Sucesso
        fecharModal();
        mostrarMensagem(modoEdicao ? 'Conta atualizada com sucesso!' : 'Conta cadastrada com sucesso!', 'success');
        await carregarContas();

    } catch (error) {
        modalMessage.textContent = error.message;
        modalMessage.className = 'message error';
    } finally {
        submitBtn.disabled = false;
    }
}

// ========== Exclusão (Passo 15) ==========

async function excluirConta(id) {
    if (!confirm(`Tem certeza que deseja excluir a conta #${id}? Esta ação não pode ser desfeita.`)) {
        return;
    }

    try {
        const response = await fetch(`/api/contas/${id}`, {
            method: 'DELETE',
            headers: authHeaders()
        });

        if (response.status === 401) {
            sessionStorage.removeItem('jwtToken');
            window.location.href = '/index.html';
            return;
        }

        if (response.status === 403) {
            throw new Error('Apenas administradores podem excluir contas.');
        }

        if (response.status === 404) {
            throw new Error('Conta não encontrada. Ela pode já ter sido removida.');
        }

        if (!response.ok) {
            throw new Error(`Erro ao excluir (HTTP ${response.status}).`);
        }

        mostrarMensagem('Conta excluída com sucesso!', 'success');
        await carregarContas();

    } catch (error) {
        mostrarMensagem(error.message, 'error');
    }
}

// ========== Event delegation para Editar/Excluir ==========
// As linhas da tabela são criadas dinamicamente pelo JS, então não dá para
// registrar listener em cada botão no carregamento. Usamos event delegation
// no tbody: escutamos cliques e filtramos pelo botão clicado.

document.addEventListener('click', (e) => {
    const btn = e.target.closest('button');
    if (!btn) return;

    if (btn.classList.contains('btn-edit')) {
        const id = parseInt(btn.dataset.id, 10);
        // Busca a conta na tabela local (já carregada) para pré-preencher
        const contas = document.querySelectorAll('#contas-tbody tr');
        // Mais seguro: refazer o GET? Para evitar latência, extraímos da linha.
        // Como o PUT só altera titular, precisamos de numeroConta e titular.
        const linha = btn.closest('tr');
        const celulas = linha.querySelectorAll('td');
        const conta = {
            id,
            numeroConta: celulas[1].textContent.trim(),
            titular: celulas[2].textContent.trim(),
            tipoConta: celulas[3].textContent.trim(),
            saldo: parseFloat(celulas[4].textContent.replace(/[^\d,.-]/g, '').replace(',', '.')) || 0
        };
        abrirModal(conta);
    }

    if (btn.classList.contains('btn-delete')) {
        const id = parseInt(btn.dataset.id, 10);
        excluirConta(id);
    }
});

// ========== Inicialização ==========

function inicializarDashboard() {
    document.getElementById('user-info').textContent = `Olá, ${extrairNomeDoToken(token)}`;

    document.getElementById('logout-btn').addEventListener('click', () => {
        sessionStorage.removeItem('jwtToken');
        window.location.href = '/index.html';
    });

    document.getElementById('reload-btn').addEventListener('click', carregarContas);
    document.getElementById('new-account-btn').addEventListener('click', () => abrirModal());
    document.getElementById('close-modal-btn').addEventListener('click', fecharModal);
    document.getElementById('cancel-btn').addEventListener('click', fecharModal);

    modal.addEventListener('click', (e) => {
        if (e.target === modal) fecharModal();
    });

    document.addEventListener('keydown', (e) => {
        if (e.key === 'Escape' && !modal.classList.contains('hidden')) fecharModal();
    });

    document.getElementById('tipoConta').addEventListener('change', atualizarCamposCondicionais);
    form.addEventListener('submit', salvarConta);

    carregarContas();
}

if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', inicializarDashboard);
} else {
    inicializarDashboard();
}