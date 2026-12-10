using ControleInventarioTi.Models;

namespace ControleInventarioTi.Services;

/// <summary>
/// Regras de cálculo do dashboard, separadas do controller para
/// poderem ser testadas sem banco de dados.
/// </summary>
public static class DashboardService
{
    public static DashboardViewModel Calcular(IEnumerable<Equipamento> equipamentos)
    {
        var lista = equipamentos.ToList();
        return new DashboardViewModel
        {
            Total = lista.Count,
            EmUso = lista.Count(e => e.Status == StatusEquipamento.EmUso),
            EmManutencao = lista.Count(e => e.Status == StatusEquipamento.EmManutencao),
            Disponiveis = lista.Count(e => e.Status == StatusEquipamento.Disponivel),
            Baixados = lista.Count(e => e.Status == StatusEquipamento.Baixado),
            UltimosEquipamentos = lista.OrderByDescending(e => e.Id).Take(5).ToList()
        };
    }
}
