using ControleInventarioTi.Data;
using ControleInventarioTi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ControleInventarioTi.Controllers;

public class ManutencoesController : Controller
{
    private readonly AppDbContext _context;
    public ManutencoesController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index() =>
        View(await _context.Manutencoes
            .Include(m => m.Equipamento)
            .OrderByDescending(m => m.Data)
            .ToListAsync());

    public IActionResult Create(int? equipamentoId)
    {
        ViewBag.EquipamentoId = new SelectList(
            _context.Equipamentos.OrderBy(e => e.Patrimonio), "Id", "Patrimonio", equipamentoId);
        return View(new Manutencao { EquipamentoId = equipamentoId ?? 0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Manutencao manutencao)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.EquipamentoId = new SelectList(
                _context.Equipamentos.OrderBy(e => e.Patrimonio), "Id", "Patrimonio", manutencao.EquipamentoId);
            return View(manutencao);
        }
        _context.Add(manutencao);
        await _context.SaveChangesAsync();
        return RedirectToAction("Details", "Equipamentos", new { id = manutencao.EquipamentoId });
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var manutencao = await _context.Manutencoes
            .Include(m => m.Equipamento)
            .FirstOrDefaultAsync(m => m.Id == id);
        return manutencao == null ? NotFound() : View(manutencao);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var manutencao = await _context.Manutencoes.FindAsync(id);
        var equipamentoId = manutencao?.EquipamentoId;
        if (manutencao != null) _context.Manutencoes.Remove(manutencao);
        await _context.SaveChangesAsync();
        return equipamentoId.HasValue
            ? RedirectToAction("Details", "Equipamentos", new { id = equipamentoId.Value })
            : RedirectToAction(nameof(Index));
    }
}
