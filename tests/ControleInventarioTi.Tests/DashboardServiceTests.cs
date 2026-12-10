using ControleInventarioTi.Models;
using ControleInventarioTi.Services;

namespace ControleInventarioTi.Tests;

public class DashboardServiceTests
{
    [Fact]
    public void Calcular_DeveContarEquipamentosPorStatus()
    {
        var equipamentos = new List<Equipamento>
        {
            new() { Patrimonio = "PAT-1", Status = StatusEquipamento.EmUso },
            new() { Patrimonio = "PAT-2", Status = StatusEquipamento.EmUso },
            new() { Patrimonio = "PAT-3", Status = StatusEquipamento.EmManutencao },
            new() { Patrimonio = "PAT-4", Status = StatusEquipamento.Disponivel },
            new() { Patrimonio = "PAT-5", Status = StatusEquipamento.Baixado },
        };

        var resultado = DashboardService.Calcular(equipamentos);

        Assert.Equal(5, resultado.Total);
        Assert.Equal(2, resultado.EmUso);
        Assert.Equal(1, resultado.EmManutencao);
        Assert.Equal(1, resultado.Disponiveis);
        Assert.Equal(1, resultado.Baixados);
    }

    [Fact]
    public void Calcular_ComListaVazia_DeveRetornarZeros()
    {
        var resultado = DashboardService.Calcular(new List<Equipamento>());

        Assert.Equal(0, resultado.Total);
        Assert.Equal(0, resultado.EmUso);
        Assert.Equal(0, resultado.EmManutencao);
        Assert.Equal(0, resultado.Disponiveis);
        Assert.Equal(0, resultado.Baixados);
    }

    [Fact]
    public void Calcular_DeveTrazerAteCincoUltimosEquipamentos()
    {
        var equipamentos = Enumerable.Range(1, 8)
            .Select(i => new Equipamento { Id = i, Patrimonio = $"PAT-{i}", Status = StatusEquipamento.EmUso })
            .ToList();

        var resultado = DashboardService.Calcular(equipamentos);

        Assert.Equal(5, resultado.UltimosEquipamentos.Count);
        Assert.Equal(8, resultado.UltimosEquipamentos.First().Id);
    }
}
