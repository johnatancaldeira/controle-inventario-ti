using System.ComponentModel.DataAnnotations;

namespace ControleInventarioTi.Models;

/// <summary>Tipos de equipamento controlados pelo inventário.</summary>
public enum TipoEquipamento
{
    [Display(Name = "Computador")]
    Computador,

    [Display(Name = "Notebook")]
    Notebook,

    [Display(Name = "Impressora")]
    Impressora,

    [Display(Name = "Monitor")]
    Monitor,

    [Display(Name = "Periférico")]
    Periferico,

    [Display(Name = "Rede")]
    Rede,

    [Display(Name = "Outro")]
    Outro
}
