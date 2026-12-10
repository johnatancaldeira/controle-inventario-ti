using ControleInventarioTi.Data;
using ControleInventarioTi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ControleInventarioTi.Controllers;

public class SetoresController : Controller
{
    private readonly AppDbContext _context;
    public SetoresController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index() =>
        View(await _context.Setores.OrderBy(s => s.Nome).ToListAsync());

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Setor setor)
    {
        if (!ModelState.IsValid) return View(setor);
        _context.Add(setor);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var setor = await _context.Setores.FindAsync(id);
        return setor == null ? NotFound() : View(setor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Setor setor)
    {
        if (id != setor.Id) return NotFound();
        if (!ModelState.IsValid) return View(setor);
        _context.Update(setor);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var setor = await _context.Setores.FindAsync(id);
        return setor == null ? NotFound() : View(setor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var setor = await _context.Setores.FindAsync(id);
        if (setor != null) _context.Setores.Remove(setor);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
