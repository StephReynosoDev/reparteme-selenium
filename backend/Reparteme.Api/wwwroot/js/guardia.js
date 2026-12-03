function verificarSesion() {
    if (!sessionStorage.getItem('usuario')) {
        window.location.replace('login.html');
    }
}

verificarSesion();

window.addEventListener('pageshow', verificarSesion);

function cerrarSesion() {
    sessionStorage.removeItem('usuario');
    window.location.replace('login.html');
}
