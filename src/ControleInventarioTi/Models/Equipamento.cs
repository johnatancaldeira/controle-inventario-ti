using System.ComponentModel.DataAnnotations;

namespace ControleInventarioTi.Models;

/// <summary>Equipamento de TI: computador, notebook, impressora, monitor, periférico etc.</summary>
public class Equipamento
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    [Display(Name = "Patrimônio")]
    public string Patrimonio { get; set; } = string.Empty;

    [Required]
    public TipoEquipamento Tipo { get; set; }

    [Required, StringLength(80)]
    public string Marca { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Modelo { get; set; } = string.Empty;

    [StringLength(80)]
    [Display(Name = "Número de série")]
    public string? NumeroSerie { get; set; }

    [Required]
    public StatusEquipamento Status { get; set; } = StatusEquipamento.Disponivel;

    public int? SetorId { get; set; }
    public Setor? Setor { get; set; }

    public int? UsuarioId { get; set; }
    [Display(Name = "Responsável")]
    public Usuario? Responsavel { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Data de aquisição")]
    public DateTime? DataAquisicao { get; set; }

    public ICollection<Manutencao> Manutencoes { get; set; } = new List<Manutencao>();
}
