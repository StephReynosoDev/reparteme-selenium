function escapar(texto) {
    return String(texto)
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;');
}

function mostrarDetalle(datos, nombre) {
    const caja = document.getElementById('detalleProducto');
    const producto = datos.find(r => r.nombre === nombre);
    caja.classList.remove('hidden');

    if (!producto) {
        caja.innerHTML = `
            <div>
                <span class="detalle-etiqueta">Producto seleccionado</span>
                <strong class="detalle-nombre">${escapar(nombre)}</strong>
                <span class="detalle-aviso">No se encontro este producto en el reporte.</span>
            </div>
            <a href="reporte.html" class="enlace-quitar">Ver todos</a>
        `;
        return;
    }

    caja.innerHTML = `
        <div>
            <span class="detalle-etiqueta">Producto seleccionado</span>
            <strong class="detalle-nombre">${escapar(producto.nombre)}</strong>
        </div>
        <div class="detalle-cifras">
            <div><span>Entradas</span><strong class="valor-entrada">${producto.entradas}</strong></div>
            <div><span>Salidas</span><strong class="valor-salida">${producto.salidas}</strong></div>
            <div><span>Stock actual</span><strong>${producto.cantidadActual}</strong></div>
        </div>
        <a href="reporte.html" class="enlace-quitar">Quitar seleccion</a>
    `;
}

async function cargar() {
    const res = await fetch('/api/reporte/consumo');
    const datos = await res.json();
    const seleccionado = new URLSearchParams(window.location.search).get('producto');

    const tabla = document.getElementById('tablaReporte');
    tabla.innerHTML = datos.map(r => `
        <tr data-producto="${escapar(r.nombre)}" class="${r.nombre === seleccionado ? 'fila-resaltada' : ''}">
            <td>${escapar(r.nombre)}</td>
            <td class="valor-entrada">${r.entradas}</td>
            <td class="valor-salida">${r.salidas}</td>
            <td class="${r.cantidadActual < 0 ? 'stock-negativo' : ''}" style="font-weight:700;">${r.cantidadActual}</td>
        </tr>
    `).join('');

    if (!seleccionado) return;

    mostrarDetalle(datos, seleccionado);
    const fila = document.querySelector('.fila-resaltada');
    if (fila) fila.scrollIntoView({ behavior: 'smooth', block: 'center' });
}

cargar();
