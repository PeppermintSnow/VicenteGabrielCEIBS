using InventoryMvcApp.Data;
using InventoryMvcApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryMvcApp.Controllers;

public class BorrowRecordsController : Controller
{
    private readonly ApplicationDbContext _context;

    public BorrowRecordsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var records = await _context.BorrowRecords
            .Include(r => r.Borrower)
            .Include(r => r.Equipment)
                .ThenInclude(e => e!.Category)
            .OrderByDescending(r => r.Id)
            .ToListAsync();

        return View(records);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var record = await _context.BorrowRecords
            .Include(r => r.Borrower)
            .Include(r => r.Equipment)
            .FirstOrDefaultAsync(m => m.Id == id);

        return record == null ? NotFound() : View(record);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateSelectLists();
        return View(new BorrowRecord { BorrowDate = DateTime.Today, Quantity = 1 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,BorrowerId,EquipmentId,Quantity,BorrowDate")] BorrowRecord record)
    {
        var equipment = await _context.Equipments.FirstOrDefaultAsync(e => e.Id == record.EquipmentId);

        if (equipment == null)
        {
            ModelState.AddModelError(nameof(BorrowRecord.EquipmentId), "Selected equipment was not found.");
        }
        else
        {
            if (!equipment.IsOperational)
            {
                ModelState.AddModelError(string.Empty, "Equipment is currently under repair and cannot be borrowed.");
            }
            if (equipment.AvailableStock < record.Quantity)
            {
                ModelState.AddModelError(nameof(BorrowRecord.Quantity),
                    $"Insufficient stock. Available units: {equipment.AvailableStock}.");
            }
        }

        if (ModelState.IsValid && equipment != null)
        {
            equipment.AvailableStock -= record.Quantity;
            record.IsReturned = false;
            _context.BorrowRecords.Add(record);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await PopulateSelectLists(record.BorrowerId, record.EquipmentId);
        return View(record);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(int id)
    {
        var record = await _context.BorrowRecords
            .Include(r => r.Equipment)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (record == null) return NotFound();

        if (!record.IsReturned)
        {
            record.IsReturned = true;
            if (record.Equipment != null)
            {
                record.Equipment.AvailableStock = Math.Min(
                    record.Equipment.TotalQuantity,
                    record.Equipment.AvailableStock + record.Quantity
                );
            }
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var record = await _context.BorrowRecords
            .Include(r => r.Borrower)
            .Include(r => r.Equipment)
            .FirstOrDefaultAsync(m => m.Id == id);

        return record == null ? NotFound() : View(record);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var record = await _context.BorrowRecords
            .Include(r => r.Equipment)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (record != null)
        {
            if (!record.IsReturned && record.Equipment != null)
            {
                record.Equipment.AvailableStock = Math.Min(
                    record.Equipment.TotalQuantity,
                    record.Equipment.AvailableStock + record.Quantity
                );
            }
            _context.BorrowRecords.Remove(record);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateSelectLists(int? borrowerId = null, int? equipmentId = null)
    {
        ViewData["BorrowerId"] = new SelectList(
            await _context.Borrowers.OrderBy(b => b.FullName).ToListAsync(),
            "Id",
            "FullName",
            borrowerId
        );
        ViewData["EquipmentId"] = new SelectList(
            await _context.Equipments.OrderBy(e => e.AssetTag).ToListAsync(),
            "Id",
            "ItemName",
            equipmentId
        );
    }
}
