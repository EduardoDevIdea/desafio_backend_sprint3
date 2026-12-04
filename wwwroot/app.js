document.addEventListener('DOMContentLoaded', () => {
    const loginForm = document.getElementById('login-form');
    const messageDiv = document.getElementById('message');
    const loginBtn = document.getElementById('login-btn');

    // Se já houver um token, redireciona para a página principal (que criaremos depois)
    if (sessionStorage.getItem('jwtToken')) {
        window.location.href = '/dashboard.html';
        console.log('Usuário já autenticado.');
    }

    loginForm.addEventListener('submit', async (e) => {
        e.preventDefault();
        loginBtn.disabled = true;
        messageDiv.className = 'message hidden';

        const username = document.getElementById('username').value;
        const password = document.getElementById('password').value;

        try {
            const response = await fetch('/api/auth/login', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ username, password })
            });

            if (!response.ok) {
                const errorData = await response.json();
                throw new Error(errorData.mensagem || 'Falha no login.');
            }

            const data = await response.json();

            // Armazena o token no sessionStorage
            sessionStorage.setItem('jwtToken', data.token);

            messageDiv.textContent = 'Login realizado com sucesso! Redirecionando...';
            messageDiv.className = 'message success';

            // Redireciona para a página principal (será criada no Passo 13)
            setTimeout(() => { window.location.href = '/dashboard.html'; }, 1000);
            console.log('Token JWT recebido e armazenado:', data.token);

        } catch (error) {
            messageDiv.textContent = error.message;
            messageDiv.className = 'message error';
        } finally {
            loginBtn.disabled = false;
        }
    });
});