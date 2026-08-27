
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetCrud.Models;

public class AnimalController : Controller
{
    private readonly PetContext _context;

    public AnimalController(PetContext context)
    {
        _context = context;
    }

    // GET: ANIMALS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Animals.ToListAsync());
    }

    // GET: ANIMALS/Details/5
    public async Task<IActionResult> Details(int? idanimal)
    {
        if (idanimal == null)
        {
            return NotFound();
        }

        var animal = await _context.Animals
            .FirstOrDefaultAsync(m => m.IdAnimal == idanimal);
        if (animal == null)
        {
            return NotFound();
        }

        return View(animal);
    }

    // GET: ANIMALS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ANIMALS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdAnimal,Nome,Idade,Raca")] Animal animal)
    {
        if (ModelState.IsValid)
        {
            _context.Add(animal);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(animal);
    }

    // GET: ANIMALS/Edit/5
    public async Task<IActionResult> Edit(int? idanimal)
    {
        if (idanimal == null)
        {
            return NotFound();
        }

        var animal = await _context.Animals.FindAsync(idanimal);
        if (animal == null)
        {
            return NotFound();
        }
        return View(animal);
    }

    // POST: ANIMALS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idanimal, [Bind("IdAnimal,Nome,Idade,Raca")] Animal animal)
    {
        if (idanimal != animal.IdAnimal)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(animal);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AnimalExists(animal.IdAnimal))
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
        return View(animal);
    }

    // GET: ANIMALS/Delete/5
    public async Task<IActionResult> Delete(int? idanimal)
    {
        if (idanimal == null)
        {
            return NotFound();
        }

        var animal = await _context.Animals
            .FirstOrDefaultAsync(m => m.IdAnimal == idanimal);
        if (animal == null)
        {
            return NotFound();
        }

        return View(animal);
    }

    // POST: ANIMALS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idanimal)
    {
        var animal = await _context.Animals.FindAsync(idanimal);
        if (animal != null)
        {
            _context.Animals.Remove(animal);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AnimalExists(int? idanimal)
    {
        return _context.Animals.Any(e => e.IdAnimal == idanimal);
    }
}
