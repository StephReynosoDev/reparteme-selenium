document.getElementById('formLogin').addEventListener('submit', async (e) => {
    e.preventDefault();
    const mensaje = document.getElementById('mensajeError');
    mensaje.textContent = '';

    const res = await fetch('/api/auth/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
            nombreUsuario: document.getElementById('usuario').value,
            contrasena: document.getElementById('contrasena').value
        })
    });

    if (res.ok) {
        const data = await res.json();
        sessionStorage.setItem('usuario', data.nombreCompleto);
        window.location.replace('index.html');
    } else {
        mensaje.textContent = await res.text();
    }
});