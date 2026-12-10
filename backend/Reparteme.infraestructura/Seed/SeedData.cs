using Microsoft.EntityFrameworkCore;
using Reparteme.Dominio.Entidades;
using Reparteme.Dominio.Enums;
using Reparteme.Infraestructura.Persistencia;

namespace Reparteme.Infraestructura.Seed;

public static class SeedData
{
    public static async Task Inicializar(AppDbContext context, string clavePrueba)
    {
        await context.Database.EnsureCreatedAsync();

        if (await context.Categorias.AnyAsync())
        {
            await SembrarMovimientos(context);
            return;
        }

        var alimentos = new Categoria { Nombre = "Alimentos", Descripcion = "Productos alimenticios", Activa = true };
        var bebidas = new Categoria { Nombre = "Bebidas", Descripcion = "Bebidas y liquidos", Activa = true };
        var limpieza = new Categoria { Nombre = "Limpieza", Descripcion = "Productos de limpieza", Activa = true };

        context.Categorias.AddRange(alimentos, bebidas, limpieza);
        await context.SaveChangesAsync();

        context.Productos.AddRange(
            new Producto { Nombre = "Arroz", Descripcion = "Arroz blanco 5lb", CantidadActual = 50, CategoriaId = alimentos.Id, Activo = true },
            new Producto { Nombre = "Habichuela", Descripcion = "Habichuela roja 3lb", CantidadActual = 30, CategoriaId = alimentos.Id, Activo = true },
            new Producto { Nombre = "Agua", Descripcion = "Botellon de agua 5gal", CantidadActual = 20, CategoriaId = bebidas.Id, Activo = true },
            new Producto { Nombre = "Jugo", Descripcion = "Jugo de naranja 1lt", CantidadActual = 25, CategoriaId = bebidas.Id, Activo = true },
            new Producto { Nombre = "Cloro", Descripcion = "Cloro desinfectante 1gal", CantidadActual = 15, CategoriaId = limpieza.Id, Activo = true }
        );


        if (!await context.Usuarios.AnyAsync())
        {
            context.Usuarios.AddRange(
                new Usuario { NombreUsuario = "admin", NombreCompleto = "Administrador", ContrasenaHash = BCrypt.Net.BCrypt.HashPassword(clavePrueba),
                Activo = true, FechaCreacion = DateTime.UtcNow},
                new Usuario {NombreUsuario = "inactivo", NombreCompleto = "Usuario Inactivo", ContrasenaHash = BCrypt.Net.BCrypt.HashPassword(clavePrueba),
                Activo = false, FechaCreacion = DateTime.UtcNow}


            );
        }
        await context.SaveChangesAsync();

        await SembrarMovimientos(context);
    }

    private static async Task SembrarMovimientos(AppDbContext context)
    {
        if (await context.Movimientos.AnyAsync()) return;

        var productos = await context.Productos.OrderBy(p => p.Nombre).Take(5).ToListAsync();
        var hoy = DateTime.UtcNow;

        for (var i = 0; i < productos.Count; i++)
        {
            var dia = Math.Min(i + 1, hoy.Day);
            var fecha = new DateTime(hoy.Year, hoy.Month, dia, 9, 0, 0, DateTimeKind.Utc);

            context.Movimientos.Add(new MovimientoInventario
            {
                ProductoId = productos[i].Id,
                Cantidad = 20 + i * 5,
                Tipo = TipoMovimiento.Entrada,
                Motivo = "Compra al suplidor",
                FechaCreacion = fecha
            });

            context.Movimientos.Add(new MovimientoInventario
            {
                ProductoId = productos[i].Id,
                Cantidad = 12 - i * 2,
                Tipo = TipoMovimiento.Salida,
                Motivo = "Consumo del dia",
                FechaCreacion = fecha.AddHours(3)
            });
        }

        await context.SaveChangesAsync();
    }
}