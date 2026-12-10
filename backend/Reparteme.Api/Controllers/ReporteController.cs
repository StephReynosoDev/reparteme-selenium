using Microsoft.AspNetCore.Mvc;
using Reparteme.Dominio.Interfaces;

namespace Reparteme.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReporteController : ControllerBase
{
    private readonly IMovimientoRepositorio _movimientoRepo;
    private readonly IProductoRepositorio _productoRepo;

    public ReporteController(IMovimientoRepositorio movimientoRepo, IProductoRepositorio productoRepo)
    {
        _movimientoRepo = movimientoRepo;
        _productoRepo = productoRepo;
    }

    [HttpGet("consumo")]
    public async Task<ActionResult> ObtenerReporte()
    {
        var productos = await _productoRepo.ObtenerTodos();
        var movimientos = await _movimientoRepo.ObtenerTodos();

        var reporte = productos.Select(p => new
        {
            p.Id,
            p.Nombre,
            p.CantidadActual,
            Entradas = movimientos.Where(m => m.ProductoId == p.Id && m.Tipo == Dominio.Enums.TipoMovimiento.Entrada).Sum(m => m.Cantidad),
            Salidas = movimientos.Where(m => m.ProductoId == p.Id && m.Tipo == Dominio.Enums.TipoMovimiento.Salida).Sum(m => m.Cantidad)
        }).ToList();

        return Ok(reporte);
    }

    [HttpGet("estadisticas-mes")]
    public async Task<ActionResult> ObtenerEstadisticasMes()
    {
        var movimientos = await _movimientoRepo.ObtenerTodos();

        var hoy = DateTime.UtcNow;
        var inicioMes = new DateTime(hoy.Year, hoy.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var inicioMesSiguiente = inicioMes.AddMonths(1);

        var delMes = movimientos
            .Where(m => m.Cantidad > 0 && m.FechaCreacion >= inicioMes && m.FechaCreacion < inicioMesSiguiente)
            .ToList();

        var entradas = delMes.Where(m => m.Tipo == Dominio.Enums.TipoMovimiento.Entrada).ToList();
        var salidas = delMes.Where(m => m.Tipo == Dominio.Enums.TipoMovimiento.Salida).ToList();

        var masSolicitados = salidas
            .GroupBy(m => m.ProductoId)
            .Select(g => new
            {
                Nombre = g.First().Producto.Nombre,
                Cantidad = g.Sum(m => (long)m.Cantidad)
            })
            .OrderByDescending(x => x.Cantidad)
            .ThenBy(x => x.Nombre)
            .Take(5)
            .ToList();

        return Ok(new
        {
            Anio = hoy.Year,
            Mes = hoy.Month,
            TotalEntradas = entradas.Sum(m => (long)m.Cantidad),
            TotalSalidas = salidas.Sum(m => (long)m.Cantidad),
            MasSolicitados = masSolicitados
        });
    }
}