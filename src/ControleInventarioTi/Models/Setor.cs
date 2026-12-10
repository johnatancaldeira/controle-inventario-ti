using System.ComponentModel.DataAnnotations;

namespace ControleInventarioTi.Models;

/// <summary>Setor / localização onde os equipamentos ficam (ex.: Secretaria, Escola, Laboratório).</summary>
public class Setor
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [StringLength(150)]
    public string? Localizacao { get; set; }

    public ICollection<Equipamento> Equipamentos { get; set; } = new List<Equipamento>();
    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
