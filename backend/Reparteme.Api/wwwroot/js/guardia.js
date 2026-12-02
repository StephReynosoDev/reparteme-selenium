if (!sessionStorage.getItem('usuario')) {
    window.location.href = 'login.html';
}

function cerrarSesion() {
    sessionStorage.removeItem('usuario');
    window.location.href = 'login.html';
}