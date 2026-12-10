using ControleInventarioTi.Data;
using ControleInventarioTi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ControleInventarioTi.Controllers;

public class UsuariosController : Controller
{
    private readonly AppDbContext _context;
    public UsuariosController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index() =>
        View(await _context.Usuarios.Include(u => u.Setor).OrderBy(u => u.Nome).ToListAsync());

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var usuario = await _context.Usuarios.Include(u => u.Setor).FirstOrDefaultAsync(u => u.Id == id);
        return usuario == null ? NotFound() : View(usuario);
    }

    public IActionResult Create() { CarregarSetores(); return View(); }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Usuario usuario)
    {
        if (!ModelState.IsValid) { CarregarSetores(usuario); return View(usuario); }
        _context.Add(usuario);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario == null) return NotFound();
        CarregarSetores(usuario);
        return View(usuario);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Usuario usuario)
    {
        if (id != usuario.Id) return NotFound();
        if (!ModelState.IsValid) { CarregarSetores(usuario); return View(usuario); }
        _context.Update(usuario);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var usuario = await _context.Usuarios.Include(u => u.Setor).FirstOrDefaultAsync(u => u.Id == id);
        return usuario == null ? NotFound() : View(usuario);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario != null) _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private void CarregarSetores(Usuario? usuario = null) =>
        ViewBag.SetorId = new SelectList(_context.Setores.OrderBy(s => s.Nome), "Id", "Nome", usuario?.SetorId);
}
