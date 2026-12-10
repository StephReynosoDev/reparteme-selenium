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
const colores = ['#1e40af', '#3b82f6', '#06b6d4', '#10b981', '#f59e0b', '#94a3b8'];

function escapar(texto) {
    return String(texto)
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;');
}

function dibujarBarras(lista) {
    const maximo = lista[0].cantidad;
    const total = lista.length;
    let columnas = '';
    let nombres = '';
    let puntos = '';
    let marcas = '';

    lista.forEach((p, i) => {
        const alto = p.cantidad / maximo * 85;
        const x = (i + 0.5) / total * 100;
        const y = 100 - alto - 7;

        columnas += `<div class="barra-col"><div class="barra" style="height:${alto}%"><span class="barra-valor">${p.cantidad}</span></div></div>`;
        nombres += `<div class="nombre-col">${escapar(p.nombre)}</div>`;
        puntos += `${x.toFixed(2)},${y.toFixed(2)} `;
        marcas += `<span class="punto-linea" style="left:${x.toFixed(2)}%;top:${y.toFixed(2)}%"></span>`;
    });

    document.getElementById('graficoBarras').innerHTML = `
        <div class="barras-area">
            <div class="barras-fila">${columnas}</div>
            <svg class="linea-tendencia" viewBox="0 0 100 100" preserveAspectRatio="none">
                <polyline points="${puntos.trim()}"></polyline>
            </svg>
            ${marcas}
        </div>
        <div class="nombres-fila">${nombres}</div>
    `;
}

function dibujarPastel(lista, totalSalidas) {
    const partes = lista.map(p => ({ nombre: p.nombre, cantidad: p.cantidad }));
    const resto = totalSalidas - lista.reduce((suma, p) => suma + p.cantidad, 0);
    if (resto > 0) partes.push({ nombre: 'Otros', cantidad: resto });

    let angulo = -Math.PI / 2;
    let trozos = '';
    let leyenda = '';

    partes.forEach((p, i) => {
        const color = colores[i];
        const fraccion = p.cantidad / totalSalidas;
        const inicio = angulo;
        const fin = angulo + fraccion * 2 * Math.PI;
        angulo = fin;

        if (fraccion >= 1) {
            trozos += `<circle cx="0" cy="0" r="1" fill="${color}"><title>${escapar(p.nombre)}: ${p.cantidad}</title></circle>`;
        } else {
            const x1 = Math.cos(inicio).toFixed(4);
            const y1 = Math.sin(inicio).toFixed(4);
            const x2 = Math.cos(fin).toFixed(4);
            const y2 = Math.sin(fin).toFixed(4);
            const grande = fraccion > 0.5 ? 1 : 0;
            trozos += `<path d="M 0 0 L ${x1} ${y1} A 1 1 0 ${grande} 1 ${x2} ${y2} Z" fill="${color}" stroke="white" stroke-width="0.02"><title>${escapar(p.nombre)}: ${p.cantidad}</title></path>`;
        }

        leyenda += `<li><span class="color-leyenda" style="background:${color}"></span>${escapar(p.nombre)} (${Math.round(fraccion * 100)}%)</li>`;
    });

    document.getElementById('graficoPastel').innerHTML = `<svg viewBox="-1 -1 2 2">${trozos}</svg>`;
    document.getElementById('leyendaPastel').innerHTML = leyenda;
}

function mostrarSinDatos() {
    const mensaje = '<p class="sin-datos">No hay salidas registradas este mes.</p>';
    document.getElementById('graficoBarras').innerHTML = mensaje;
    document.getElementById('graficoPastel').innerHTML = mensaje;
    document.getElementById('leyendaPastel').innerHTML = '';
    document.getElementById('productoTop').textContent = '-';
}

async function cargarEstadisticas() {
    const res = await fetch('/api/reporte/estadisticas-mes');
    if (!res.ok) return;
    const datos = await res.json();

    document.getElementById('tituloMes').textContent = `Estadisticas de ${meses[datos.mes - 1]} ${datos.anio}`;
    document.getElementById('totalEntradas').textContent = datos.totalEntradas;
    document.getElementById('totalSalidas').textContent = datos.totalSalidas;

    if (datos.masSolicitados.length === 0) {
        mostrarSinDatos();
        return;
    }

    const primero = datos.masSolicitados[0];
    document.getElementById('productoTop').textContent = `${primero.nombre} (${primero.cantidad})`;

    dibujarBarras(datos.masSolicitados);
    dibujarPastel(datos.masSolicitados, datos.totalSalidas);
}

cargar();
cargarEstadisticas();
