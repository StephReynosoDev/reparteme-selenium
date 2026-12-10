async function cargar() {
    const res = await fetch('/api/reporte/consumo');
    const datos = await res.json();
    const tabla = document.getElementById('tablaReporte');
    tabla.innerHTML = datos.map(r => `
        <tr>
            <td>${r.nombre}</td>
            <td style="color:#16a34a;">${r.entradas}</td>
            <td style="color:#dc2626;">${r.salidas}</td>
            <td class="${r.cantidadActual < 0 ? 'stock-negativo' : ''}" style="font-weight:700;">${r.cantidadActual}</td>
        </tr>
    `).join('');
}

const meses = ['enero', 'febrero', 'marzo', 'abril', 'mayo', 'junio', 'julio', 'agosto', 'septiembre', 'octubre', 'noviembre', 'diciembre'];

async function cargarEstadisticas() {
    const res = await fetch('/api/reporte/estadisticas-mes');
    if (!res.ok) return;
    const datos = await res.json();

    document.getElementById('tituloMes').textContent = `Estadisticas de ${meses[datos.mes - 1]} ${datos.anio}`;
    document.getElementById('totalEntradas').textContent = datos.totalEntradas;
    document.getElementById('totalSalidas').textContent = datos.totalSalidas;

    const lista = document.getElementById('listaSolicitados');
    lista.innerHTML = '';

    if (datos.masSolicitados.length === 0) {
        const vacio = document.createElement('p');
        vacio.className = 'sin-datos';
        vacio.textContent = 'No hay salidas registradas este mes.';
        lista.appendChild(vacio);
        return;
    }

    const maximo = datos.masSolicitados[0].cantidad;

    datos.masSolicitados.forEach(p => {
        const fila = document.createElement('div');
        fila.className = 'barra-fila';

        const nombre = document.createElement('span');
        nombre.className = 'barra-nombre';
        nombre.textContent = p.nombre;

        const fondo = document.createElement('div');
        fondo.className = 'barra-fondo';

        const relleno = document.createElement('div');
        relleno.className = 'barra-relleno';
        relleno.style.width = (p.cantidad / maximo * 100) + '%';
        fondo.appendChild(relleno);

        const valor = document.createElement('span');
        valor.className = 'barra-valor';
        valor.textContent = p.cantidad;

        fila.appendChild(nombre);
        fila.appendChild(fondo);
        fila.appendChild(valor);
        lista.appendChild(fila);
    });
}

cargar();
cargarEstadisticas();