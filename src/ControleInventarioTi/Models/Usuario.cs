using System.ComponentModel.DataAnnotations;

namespace ControleInventarioTi.Models;

/// <summary>Responsável / usuário de um equipamento.</summary>
public class Usuario
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Nome { get; set; } = string.Empty;

    [EmailAddress, StringLength(150)]
    public string? Email { get; set; }

    [StringLength(80)]
    public string? Cargo { get; set; }

    public int? SetorId { get; set; }
    public Setor? Setor { get; set; }

    public bool Ativo { get; set; } = true;

    public ICollection<Equipamento> Equipamentos { get; set; } = new List<Equipamento>();
}
