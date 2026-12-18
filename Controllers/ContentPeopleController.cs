using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PrimeVideo.Data;
using PrimeVideo.Models;

namespace PrimeVideo.Controllers
{
    public class ContentPeopleController : Controller
    {
        private readonly PrimevideoContext _context;

        public ContentPeopleController(PrimevideoContext context)
        {
            _context = context;
        }

        // GET: ContentPeople
        public async Task<IActionResult> Index()
        {
            var primevideoContext = _context.ContentPeople.Include(c => c.Content).Include(c => c.Person);
            return View(await primevideoContext.ToListAsync());
        }

        // GET: ContentPeople/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contentPerson = await _context.ContentPeople
                .Include(c => c.Content)
                .Include(c => c.Person)
                .FirstOrDefaultAsync(m => m.ContentId == id);
            if (contentPerson == null)
            {
                return NotFound();
            }

            return View(contentPerson);
        }

        // GET: ContentPeople/Create
        public IActionResult Create()
        {
            ViewData["ContentId"] = new SelectList(_context.Contents, "Id", "Id");
            ViewData["PersonId"] = new SelectList(_context.People, "Id", "Id");
            return View();
        }

        // POST: ContentPeople/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ContentId,PersonId,Role,CreditOrder")] ContentPerson contentPerson)
        {
            if (ModelState.IsValid)
            {
                _context.Add(contentPerson);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ContentId"] = new SelectList(_context.Contents, "Id", "Id", contentPerson.ContentId);
            ViewData["PersonId"] = new SelectList(_context.People, "Id", "Id", contentPerson.PersonId);
            return View(contentPerson);
        }

        // GET: ContentPeople/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contentPerson = await _context.ContentPeople.FindAsync(id);
            if (contentPerson == null)
            {
                return NotFound();
            }
            ViewData["ContentId"] = new SelectList(_context.Contents, "Id", "Id", contentPerson.ContentId);
            ViewData["PersonId"] = new SelectList(_context.People, "Id", "Id", contentPerson.PersonId);
            return View(contentPerson);
        }

        // POST: ContentPeople/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ContentId,PersonId,Role,CreditOrder")] ContentPerson contentPerson)
        {
            if (id != contentPerson.ContentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(contentPerson);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContentPersonExists(contentPerson.ContentId))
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
            ViewData["ContentId"] = new SelectList(_context.Contents, "Id", "Id", contentPerson.ContentId);
            ViewData["PersonId"] = new SelectList(_context.People, "Id", "Id", contentPerson.PersonId);
            return View(contentPerson);
        }

        // GET: ContentPeople/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contentPerson = await _context.ContentPeople
                .Include(c => c.Content)
                .Include(c => c.Person)
                .FirstOrDefaultAsync(m => m.ContentId == id);
            if (contentPerson == null)
            {
                return NotFound();
            }

            return View(contentPerson);
        }

        // POST: ContentPeople/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contentPerson = await _context.ContentPeople.FindAsync(id);
            if (contentPerson != null)
            {
                _context.ContentPeople.Remove(contentPerson);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ContentPersonExists(int id)
        {
            return _context.ContentPeople.Any(e => e.ContentId == id);
        }
    }
}
