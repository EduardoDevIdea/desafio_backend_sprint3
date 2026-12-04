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

// Exibe uma mensagem de feedback na tela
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

// ========== Listagem de contas ==========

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

// ========== Inicialização ==========

document.addEventListener('DOMContentLoaded', () => {
    // Mostra o nome do usuário na topbar
    document.getElementById('user-info').textContent = `Olá, ${extrairNomeDoToken(token)}`;

    // Botão "Sair"
    document.getElementById('logout-btn').addEventListener('click', () => {
        sessionStorage.removeItem('jwtToken');
        window.location.href = '/index.html';
    });

    // Botão "Atualizar"
    document.getElementById('reload-btn').addEventListener('click', carregarContas);

    // Carrega a lista inicial
    carregarContas();
});