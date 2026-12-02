namespace Reparteme.Dominio.Entidades;

public class Usuario : BaseEntidad
{
    public string NombreUsuario { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string ContrasenaHash { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}