using ControleInventarioTi.Models;

namespace ControleInventarioTi.Data;

/// <summary>
/// Dados de exemplo para a primeira execução.
/// ATENÇÃO: todos os nomes, setores e patrimônios abaixo são FICTÍCIOS,
/// criados apenas para demonstrar o sistema. Troque pelos dados reais
/// ao usar o projeto de verdade.
/// </summary>
public static class DbInitializer
{
    public static void Seed(AppDbContext context)
    {
        if (context.Equipamentos.Any() || context.Setores.Any())
        {
            return; // Banco já populado: não duplica os dados.
        }

        var setores = new List<Setor>
        {
            new() { Nome = "Secretaria de Educação (exemplo)", Localizacao = "Prédio central — 2º andar" },
            new() { Nome = "Escola Municipal Exemplo", Localizacao = "Laboratório de informática" },
            new() { Nome = "Almoxarifado de TI (exemplo)", Localizacao = "Depósito" },
        };
        context.Setores.AddRange(setores);
        context.SaveChanges();

        var usuarios = new List<Usuario>
        {
            new() { Nome = "Ana Silva (exemplo)", Email = "ana.exemplo@email.com", Cargo = "Técnica de TI", SetorId = setores[0].Id },
            new() { Nome = "Carlos Souza (exemplo)", Email = "carlos.exemplo@email.com", Cargo = "Professor", SetorId = setores[1].Id },
            new() { Nome = "Mariana Lima (exemplo)", Email = "mariana.exemplo@email.com", Cargo = "Auxiliar administrativo", SetorId = setores[0].Id },
        };
        context.Usuarios.AddRange(usuarios);
        context.SaveChanges();

        var equipamentos = new List<Equipamento>
        {
            new() { Patrimonio = "PAT-0001", Tipo = TipoEquipamento.Computador, Marca = "Dell", Modelo = "OptiPlex 3080", NumeroSerie = "SN-EXEMPLO-001", Status = StatusEquipamento.EmUso, SetorId = setores[0].Id, UsuarioId = usuarios[0].Id, DataAquisicao = new DateTime(2023, 3, 10) },
            new() { Patrimonio = "PAT-0002", Tipo = TipoEquipamento.Notebook, Marca = "Lenovo", Modelo = "ThinkPad E14", NumeroSerie = "SN-EXEMPLO-002", Status = StatusEquipamento.EmUso, SetorId = setores[1].Id, UsuarioId = usuarios[1].Id, DataAquisicao = new DateTime(2024, 1, 22) },
            new() { Patrimonio = "PAT-0003", Tipo = TipoEquipamento.Impressora, Marca = "HP", Modelo = "LaserJet Pro M404", NumeroSerie = "SN-EXEMPLO-003", Status = StatusEquipamento.EmUso, SetorId = setores[0].Id, UsuarioId = usuarios[2].Id, DataAquisicao = new DateTime(2022, 8, 5) },
            new() { Patrimonio = "PAT-0004", Tipo = TipoEquipamento.Monitor, Marca = "Samsung", Modelo = "24\" Full HD", NumeroSerie = "SN-EXEMPLO-004", Status = StatusEquipamento.Disponivel, SetorId = setores[2].Id, DataAquisicao = new DateTime(2023, 6, 15) },
            new() { Patrimonio = "PAT-0005", Tipo = TipoEquipamento.Computador, Marca = "Dell", Modelo = "OptiPlex 3080", NumeroSerie = "SN-EXEMPLO-005", Status = StatusEquipamento.EmManutencao, SetorId = setores[1].Id, DataAquisicao = new DateTime(2021, 11, 30) },
            new() { Patrimonio = "PAT-0006", Tipo = TipoEquipamento.Periferico, Marca = "Logitech", Modelo = "Teclado + Mouse sem fio", NumeroSerie = "SN-EXEMPLO-006", Status = StatusEquipamento.Disponivel, SetorId = setores[2].Id, DataAquisicao = new DateTime(2024, 5, 2) },
            new() { Patrimonio = "PAT-0007", Tipo = TipoEquipamento.Impressora, Marca = "Epson", Modelo = "EcoTank L3250", NumeroSerie = "SN-EXEMPLO-007", Status = StatusEquipamento.EmManutencao, SetorId = setores[1].Id, DataAquisicao = new DateTime(2023, 9, 18) },
            new() { Patrimonio = "PAT-0008", Tipo = TipoEquipamento.Notebook, Marca = "Acer", Modelo = "Aspire 5", NumeroSerie = "SN-EXEMPLO-008", Status = StatusEquipamento.Baixado, SetorId = setores[2].Id, DataAquisicao = new DateTime(2019, 2, 14) },
        };
        context.Equipamentos.AddRange(equipamentos);
        context.SaveChanges();

        context.Manutencoes.AddRange(
            new Manutencao { EquipamentoId = equipamentos[4].Id, Data = new DateTime(2026, 11, 20), Descricao = "Troca da fonte de alimentação e limpeza interna.", Tipo = "Corretiva", Responsavel = "Ana Silva (exemplo)", Custo = 180.00m },
            new Manutencao { EquipamentoId = equipamentos[6].Id, Data = new DateTime(2026, 12, 2), Descricao = "Limpeza do cabeçote e troca do kit de roletes.", Tipo = "Corretiva", Responsavel = "Ana Silva (exemplo)", Custo = 95.50m },
            new Manutencao { EquipamentoId = equipamentos[0].Id, Data = new DateTime(2026, 10, 5), Descricao = "Limpeza preventiva e atualização do sistema.", Tipo = "Preventiva", Responsavel = "Ana Silva (exemplo)" }
        );
        context.SaveChanges();
    }
}
