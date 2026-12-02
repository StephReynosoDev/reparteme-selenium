using Reparteme.Dominio.Entidades;

namespace Reparteme.Dominio.Interfaces;

public interface IUsuarioRepositorio
{
    Task<Usuario?> ObtenerPorNombreUsuario(string nombreUsuario);
    
}

