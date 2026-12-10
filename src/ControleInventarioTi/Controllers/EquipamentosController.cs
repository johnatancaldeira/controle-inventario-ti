using ControleInventarioTi.Data;
using ControleInventarioTi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ControleInventarioTi.Controllers;

public class EquipamentosController : Controller
{
    private readonly AppDbContext _context;

    public EquipamentosController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Equipamentos?busca=PAT-0001&status=EmUso&tipo=Notebook&setorId=1
    public async Task<IActionResult> Index(string? busca, StatusEquipamento? status, TipoEquipamento? tipo, int? setorId)
    {
        var query = _context.Equipamentos
            .Include(e => e.Setor)
            .Include(e => e.Responsavel)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            query = query.Where(e =>
                e.Patrimonio.Contains(busca) ||
                e.Marca.Contains(busca) ||
                e.Modelo.Contains(busca) ||
                (e.NumeroSerie != null && e.NumeroSerie.Contains(busca)));
        }
        if (status.HasValue) query = query.Where(e => e.Status == status.Value);
        if (tipo.HasValue) query = query.Where(e => e.Tipo == tipo.Value);
        if (setorId.HasValue) query = query.Where(e => e.SetorId == setorId.Value);

        ViewBag.Busca = busca;
        ViewBag.Status = status;
        ViewBag.Tipo = tipo;
        ViewBag.SetorId = setorId;
        ViewBag.Setores = new SelectList(await _context.Setores.OrderBy(s => s.Nome).ToListAsync(), "Id", "Nome", setorId);

        return View(await query.OrderBy(e => e.Patrimonio).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var equipamento = await _context.Equipamentos
            .Include(e => e.Setor)
            .Include(e => e.Responsavel)
            .Include(e => e.Manutencoes)
            .FirstOrDefaultAsync(e => e.Id == id);
        return equipamento == null ? NotFound() : View(equipamento);
    }

    public IActionResult Create()
    {
        CarregarListas();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Equipamento equipamento)
    {
        if (ModelState.IsValid)
        {
            _context.Add(equipamento);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        CarregarListas(equipamento);
        return View(equipamento);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var equipamento = await _context.Equipamentos.FindAsync(id);
        if (equipamento == null) return NotFound();
        CarregarListas(equipamento);
        return View(equipamento);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Equipamento equipamento)
    {
        if (id != equipamento.Id) return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(equipamento);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Equipamentos.AnyAsync(e => e.Id == id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        CarregarListas(equipamento);
        return View(equipamento);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var equipamento = await _context.Equipamentos
            .Include(e => e.Setor)
            .Include(e => e.Responsavel)
            .FirstOrDefaultAsync(e => e.Id == id);
        return equipamento == null ? NotFound() : View(equipamento);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var equipamento = await _context.Equipamentos.FindAsync(id);
        if (equipamento != null) _context.Equipamentos.Remove(equipamento);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private void CarregarListas(Equipamento? equipamento = null)
    {
        ViewBag.SetorId = new SelectList(_context.Setores.OrderBy(s => s.Nome), "Id", "Nome", equipamento?.SetorId);
        ViewBag.UsuarioId = new SelectList(_context.Usuarios.Where(u => u.Ativo).OrderBy(u => u.Nome), "Id", "Nome", equipamento?.UsuarioId);
    }
}
