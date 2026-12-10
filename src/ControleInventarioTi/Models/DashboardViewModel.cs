namespace ControleInventarioTi.Models;

/// <summary>Dados exibidos no dashboard da página inicial.</summary>
public class DashboardViewModel
{
    public int Total { get; set; }
    public int EmUso { get; set; }
    public int EmManutencao { get; set; }
    public int Disponiveis { get; set; }
    public int Baixados { get; set; }
    public int TotalSetores { get; set; }
    public int TotalUsuarios { get; set; }
    public List<Equipamento> UltimosEquipamentos { get; set; } = new();
    public List<Manutencao> UltimasManutencoes { get; set; } = new();
}
