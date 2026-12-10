using System.ComponentModel.DataAnnotations;

namespace ControleInventarioTi.Models;

/// <summary>Status de um equipamento no inventário.</summary>
public enum StatusEquipamento
{
    [Display(Name = "Em uso")]
    EmUso,

    [Display(Name = "Em manutenção")]
    EmManutencao,

    [Display(Name = "Disponível")]
    Disponivel,

    [Display(Name = "Baixado")]
    Baixado
}
