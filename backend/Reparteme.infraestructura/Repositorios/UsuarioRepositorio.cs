using Microsoft.EntityFrameworkCore;
using Reparteme.Dominio.Entidades;
using Reparteme.Dominio.Interfaces;
using Reparteme.Infraestructura.Persistencia;
using SQLitePCL;

namespace Reparteme.Infraestructura.Repositorios;

public class UsuarioRepositorio : IUsuarioRepositorio
{

    private readonly AppDbContext _context;

    public UsuarioRepositorio(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> ObtenerPorNombreUsuario(string nombreUsuario)
    {
        return await _context.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario.ToLower() == nombreUsuario.ToLower());
    }
}
