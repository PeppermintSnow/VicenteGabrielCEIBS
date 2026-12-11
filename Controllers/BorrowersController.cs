using InventoryMvcApp.Data;
using InventoryMvcApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryMvcApp.Controllers;

public class BorrowersController : Controller
{
    private readonly ApplicationDbContext _context;

    public BorrowersController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Borrowers.Include(b => b.BorrowRecords).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var borrower = await _context.Borrowers
            .Include(b => b.BorrowRecords)
                .ThenInclude(r => r.Equipment)
            .FirstOrDefaultAsync(m => m.Id == id);

        return borrower == null ? NotFound() : View(borrower);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,FullName,IdNumber")] Borrower borrower)
    {
        if (ModelState.IsValid)
        {
            _context.Add(borrower);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(borrower);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var borrower = await _context.Borrowers.FindAsync(id);
        return borrower == null ? NotFound() : View(borrower);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,IdNumber")] Borrower borrower)
    {
        if (id != borrower.Id) return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(borrower);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(borrower);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var borrower = await _context.Borrowers
            .Include(b => b.BorrowRecords)
            .FirstOrDefaultAsync(m => m.Id == id);

        return borrower == null ? NotFound() : View(borrower);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var borrower = await _context.Borrowers
            .Include(b => b.BorrowRecords)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (borrower == null) return NotFound();

        if (borrower.BorrowRecords.Any())
        {
            ModelState.AddModelError(string.Empty, "Cannot delete borrower with borrow records.");
            return View("Delete", borrower);
        }

        _context.Borrowers.Remove(borrower);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
