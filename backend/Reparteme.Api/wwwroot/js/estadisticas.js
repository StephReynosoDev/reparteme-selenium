const meses = ['enero', 'febrero', 'marzo', 'abril', 'mayo', 'junio', 'julio', 'agosto', 'septiembre', 'octubre', 'noviembre', 'diciembre'];
const colores = ['#257de0', '#f47230', '#00b894', '#f2a600', '#ee7fac', '#94a3b8'];

function escapar(texto) {
    return String(texto)
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;');
}

function enlaceReporte(nombre) {
    return `reporte.html?producto=${encodeURIComponent(nombre)}`;
}

function dibujarBarras(lista, totalSalidas) {
    const maximo = lista[0].cantidad;
    const total = lista.length;
    let columnas = '';
    let nombres = '';
    let puntos = '';
    let marcas = '';

    lista.forEach((p, i) => {
        const alto = p.cantidad / maximo * 76;
        const x = (i + 0.5) / total * 100;
        const y = 100 - alto - 15;
        const porcentaje = Math.round(p.cantidad / totalSalidas * 100);
        const nombre = escapar(p.nombre);

        columnas += `
            <div class="barra-col">
                <a class="barra" href="${escapar(enlaceReporte(p.nombre))}"
                   data-nombre="${nombre}" data-cantidad="${p.cantidad}" data-porcentaje="${porcentaje}" data-enlace="si"
                   aria-label="${nombre}: ${p.cantidad} salidas. Ver detalle en el reporte"
                   style="height:${alto}%; --color:${colores[i]}; --i:${i}">
                    <span class="barra-valor">${p.cantidad}</span>
                </a>
            </div>`;
        nombres += `<div class="nombre-col">${nombre}</div>`;
        puntos += `${x.toFixed(2)},${y.toFixed(2)} `;
        marcas += `<span class="punto-linea" style="left:${x.toFixed(2)}%;top:${y.toFixed(2)}%; --i:${i}"></span>`;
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
        <p class="nota-grafica"><span class="clave-linea"></span>La linea une el total de salidas de cada producto</p>
    `;
}

function dibujarPastel(lista, totalSalidas) {
    const partes = lista.map(p => ({ nombre: p.nombre, cantidad: p.cantidad, producto: true }));
    const resto = totalSalidas - lista.reduce((suma, p) => suma + p.cantidad, 0);
    if (resto > 0) partes.push({ nombre: 'Otros', cantidad: resto, producto: false });

    let angulo = -Math.PI / 2;
    let trozos = '';
    let leyenda = '';

    partes.forEach((p, i) => {
        const color = colores[i];
        const fraccion = p.cantidad / totalSalidas;
        const porcentaje = Math.round(fraccion * 100);
        const inicio = angulo;
        const fin = angulo + fraccion * 2 * Math.PI;
        angulo = fin;
        const nombre = escapar(p.nombre);

        let forma;
        if (fraccion >= 1) {
            forma = `<circle cx="0" cy="0" r="1" fill="${color}"></circle>`;
        } else {
            const x1 = Math.cos(inicio).toFixed(4);
            const y1 = Math.sin(inicio).toFixed(4);
            const x2 = Math.cos(fin).toFixed(4);
            const y2 = Math.sin(fin).toFixed(4);
            const grande = fraccion > 0.5 ? 1 : 0;
            forma = `<path d="M 0 0 L ${x1} ${y1} A 1 1 0 ${grande} 1 ${x2} ${y2} Z" fill="${color}" stroke="white" stroke-width="0.03"></path>`;
        }

        const datos = `data-nombre="${nombre}" data-cantidad="${p.cantidad}" data-porcentaje="${porcentaje}"`;
        if (p.producto) {
            trozos += `<a class="rebanada" href="${escapar(enlaceReporte(p.nombre))}" ${datos} data-enlace="si" aria-label="${nombre}: ${p.cantidad} salidas. Ver detalle en el reporte" style="--i:${i}">${forma}</a>`;
        } else {
            trozos += `<g class="rebanada rebanada-otros" ${datos} data-enlace="no" style="--i:${i}">${forma}</g>`;
        }

        leyenda += `<li><span class="color-leyenda" style="background:${color}"></span>${nombre} (${porcentaje}%)</li>`;
    });

    document.getElementById('graficoPastel').innerHTML = `<svg viewBox="-1.06 -1.06 2.12 2.12">${trozos}</svg>`;
    document.getElementById('leyendaPastel').innerHTML = leyenda;
}

function mostrarSinDatos() {
    const mensaje = '<p class="sin-datos">No hay salidas registradas este mes.</p>';
    document.getElementById('graficoBarras').innerHTML = mensaje;
    document.getElementById('graficoPastel').innerHTML = mensaje;
    document.getElementById('leyendaPastel').innerHTML = '';
    document.getElementById('productoTop').textContent = '-';
}

const tooltip = document.getElementById('tooltipGrafica');

function mostrarTooltip(marca, x, y) {
    tooltip.textContent = '';

    const valor = document.createElement('strong');
    valor.textContent = `${marca.dataset.cantidad} salidas`;
    const nombre = document.createElement('span');
    nombre.textContent = `${marca.dataset.nombre} · ${marca.dataset.porcentaje}% del total`;
    tooltip.append(valor, nombre);

    if (marca.dataset.enlace === 'si') {
        const pista = document.createElement('small');
        pista.textContent = 'Clic para ver el detalle en el reporte';
        tooltip.append(pista);
    }

    tooltip.classList.add('visible');
    let izquierda = x + 16;
    if (izquierda + tooltip.offsetWidth > window.innerWidth - 8) {
        izquierda = x - tooltip.offsetWidth - 16;
    }
    tooltip.style.left = `${Math.max(8, izquierda)}px`;
    tooltip.style.top = `${Math.max(8, y - 12)}px`;
}

function ocultarTooltip() {
    tooltip.classList.remove('visible');
}

function activarTooltip(contenedor) {
    contenedor.addEventListener('pointermove', e => {
        const marca = e.target.closest('[data-nombre]');
        if (!marca) {
            ocultarTooltip();
            return;
        }
        mostrarTooltip(marca, e.clientX, e.clientY);
    });
    contenedor.addEventListener('pointerleave', ocultarTooltip);
    contenedor.addEventListener('focusin', e => {
        const marca = e.target.closest('[data-nombre]');
        if (!marca) return;
        const caja = marca.getBoundingClientRect();
        mostrarTooltip(marca, caja.left + caja.width / 2, caja.top);
    });
    contenedor.addEventListener('focusout', ocultarTooltip);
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

    dibujarBarras(datos.masSolicitados, datos.totalSalidas);
    dibujarPastel(datos.masSolicitados, datos.totalSalidas);
}

activarTooltip(document.getElementById('graficoBarras'));
activarTooltip(document.getElementById('graficoPastel'));
cargarEstadisticas();
