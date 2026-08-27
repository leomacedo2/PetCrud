
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetCrud.Models;

public class VeterinarioController : Controller
{
    private readonly PetContext _context;

    public VeterinarioController(PetContext context)
    {
        _context = context;
    }

    // GET: VETERINARIOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Veterinarios.ToListAsync());
    }

    // GET: VETERINARIOS/Details/5
    public async Task<IActionResult> Details(int? idveterinario)
    {
        if (idveterinario == null)
        {
            return NotFound();
        }

        var veterinario = await _context.Veterinarios
            .FirstOrDefaultAsync(m => m.IdVeterinario == idveterinario);
        if (veterinario == null)
        {
            return NotFound();
        }

        return View(veterinario);
    }

    // GET: VETERINARIOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: VETERINARIOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdVeterinario,Nome,CRMV,Especialidade,Telefone,sexo")] Veterinario veterinario)
    {
        if (ModelState.IsValid)
        {
            _context.Add(veterinario);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(veterinario);
    }

    // GET: VETERINARIOS/Edit/5
    public async Task<IActionResult> Edit(int? idveterinario)
    {
        if (idveterinario == null)
        {
            return NotFound();
        }

        var veterinario = await _context.Veterinarios.FindAsync(idveterinario);
        if (veterinario == null)
        {
            return NotFound();
        }
        return View(veterinario);
    }

    // POST: VETERINARIOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idveterinario, [Bind("IdVeterinario,Nome,CRMV,Especialidade,Telefone,sexo")] Veterinario veterinario)
    {
        if (idveterinario != veterinario.IdVeterinario)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(veterinario);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VeterinarioExists(veterinario.IdVeterinario))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(veterinario);
    }

    // GET: VETERINARIOS/Delete/5
    public async Task<IActionResult> Delete(int? idveterinario)
    {
        if (idveterinario == null)
        {
            return NotFound();
        }

        var veterinario = await _context.Veterinarios
            .FirstOrDefaultAsync(m => m.IdVeterinario == idveterinario);
        if (veterinario == null)
        {
            return NotFound();
        }

        return View(veterinario);
    }

    // POST: VETERINARIOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idveterinario)
    {
        var veterinario = await _context.Veterinarios.FindAsync(idveterinario);
        if (veterinario != null)
        {
            _context.Veterinarios.Remove(veterinario);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool VeterinarioExists(int? idveterinario)
    {
        return _context.Veterinarios.Any(e => e.IdVeterinario == idveterinario);
    }
}
