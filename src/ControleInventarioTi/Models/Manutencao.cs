using System.ComponentModel.DataAnnotations;

namespace ControleInventarioTi.Models;

/// <summary>Registro de manutenção (preventiva ou corretiva) de um equipamento.</summary>
public class Manutencao
{
    public int Id { get; set; }

    [Required]
    public int EquipamentoId { get; set; }
    public Equipamento? Equipamento { get; set; }

    [Required, DataType(DataType.Date)]
    public DateTime Data { get; set; } = DateTime.Today;

    [Required, StringLength(500)]
    [Display(Name = "Descrição")]
    public string Descricao { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Tipo { get; set; } = "Corretiva"; // Preventiva ou Corretiva

    [StringLength(120)]
    [Display(Name = "Responsável pela manutenção")]
    public string? Responsavel { get; set; }

    [DataType(DataType.Currency)]
    public decimal? Custo { get; set; }
}
