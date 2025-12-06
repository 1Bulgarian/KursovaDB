using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KursovaDB.Data;
using KursovaDB.Models;

namespace KursovaDB.Controllers
{
    public class VotingOptionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<VotingOptionsController> _logger;

        public VotingOptionsController(ApplicationDbContext context, ILogger<VotingOptionsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: VotingOptions
        public async Task<IActionResult> Index()
        {
            var votingOptions = await _context.VotingOptions
                .Include(vo => vo.Votes)
                .OrderByDescending(vo => vo.CreatedAt)
                .ToListAsync();
            return View(votingOptions);
        }

        // GET: VotingOptions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var votingOption = await _context.VotingOptions
                .Include(vo => vo.Votes)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (votingOption == null)
            {
                return NotFound();
            }

            return View(votingOption);
        }

        // GET: VotingOptions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: VotingOptions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Description,IsActive")] VotingOption votingOption)
        {
            if (ModelState.IsValid)
            {
                votingOption.CreatedAt = DateTime.UtcNow;
                _context.Add(votingOption);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Voting option created successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(votingOption);
        }

        // GET: VotingOptions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var votingOption = await _context.VotingOptions.FindAsync(id);
            if (votingOption == null)
            {
                return NotFound();
            }
            return View(votingOption);
        }

        // POST: VotingOptions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,IsActive,CreatedAt")] VotingOption votingOption)
        {
            if (id != votingOption.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(votingOption);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Voting option updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VotingOptionExists(votingOption.Id))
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
            return View(votingOption);
        }

        // GET: VotingOptions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var votingOption = await _context.VotingOptions
                .Include(vo => vo.Votes)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (votingOption == null)
            {
                return NotFound();
            }

            return View(votingOption);
        }

        // POST: VotingOptions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var votingOption = await _context.VotingOptions
                .Include(vo => vo.Votes)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (votingOption != null)
            {
                // Check if there are votes for this option
                if (votingOption.Votes.Any())
                {
                    TempData["ErrorMessage"] = "Cannot delete voting option that has votes. Deactivate it instead.";
                    return RedirectToAction(nameof(Index));
                }

                _context.VotingOptions.Remove(votingOption);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Voting option deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool VotingOptionExists(int id)
        {
            return _context.VotingOptions.Any(e => e.Id == id);
        }
    }
}

