using System.Diagnostics;
using ControleInventarioTi.Data;
using ControleInventarioTi.Models;
using ControleInventarioTi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ControleInventarioTi.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;
    private readonly ILogger<HomeController> _logger;

    public HomeController(AppDbContext context, ILogger<HomeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var equipamentos = await _context.Equipamentos
            .Include(e => e.Setor)
            .Include(e => e.Responsavel)
            .ToListAsync();

        var dashboard = DashboardService.Calcular(equipamentos);
        dashboard.TotalSetores = await _context.Setores.CountAsync();
        dashboard.TotalUsuarios = await _context.Usuarios.CountAsync();
        dashboard.UltimasManutencoes = await _context.Manutencoes
            .Include(m => m.Equipamento)
            .OrderByDescending(m => m.Data)
            .Take(5)
            .ToListAsync();

        return View(dashboard);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
