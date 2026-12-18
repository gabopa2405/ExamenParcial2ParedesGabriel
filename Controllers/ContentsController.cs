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
    public class ContentsController : Controller
    {
        private readonly PrimevideoContext _context;

        public ContentsController(PrimevideoContext context)
        {
            _context = context;
        }

        // GET: Contents 
        public async Task<IActionResult> Index(string searchTitle, string contentType, int page = 1)
        {
            int pageSize = 20;

            var typesQuery = _context.Contents
                .Where(c => c.ContentType != null)
                .Select(c => c.ContentType)
                .Distinct()
                .OrderBy(t => t);

            ViewBag.ContentTypes = new SelectList(await typesQuery.ToListAsync(), contentType);
            ViewBag.CurrentTitle = searchTitle;
            ViewBag.CurrentType = contentType;

            var contentsQuery = _context.Contents.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTitle))
            {
                contentsQuery = contentsQuery.Where(c => EF.Functions.ILike(c.Title, $"%{searchTitle.Trim()}%"));
            }

            if (!string.IsNullOrWhiteSpace(contentType))
            {
                contentsQuery = contentsQuery.Where(c => c.ContentType == contentType);
            }

            int totalItems = await contentsQuery.CountAsync();
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            ViewBag.CurrentPage = page;
            ViewBag.TotalItems = totalItems;

            var items = await contentsQuery
                .OrderByDescending(c => c.ReleaseYear)
                .ThenBy(c => c.Title)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return View(items);
        }

        // GET: Contents/Details/5 (Incluye géneros, países y elenco)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var content = await _context.Contents
                .Include(c => c.Genres)
                .Include(c => c.Countries)
                .Include(c => c.ContentPeople)
                    .ThenInclude(cp => cp.Person)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (content == null)
            {
                return NotFound();
            }

            return View(content);
        }

        // GET: Contents/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Contents/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,SourceId,ContentType,Title,DateAdded,ReleaseYear,Rating,DurationValue,DurationUnit,DurationText,Description")] Content content)
        {
            if (ModelState.IsValid)
            {
                _context.Add(content);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(content);
        }

        // GET: Contents/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var content = await _context.Contents.FindAsync(id);
            if (content == null)
            {
                return NotFound();
            }
            return View(content);
        }

        // POST: Contents/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,SourceId,ContentType,Title,DateAdded,ReleaseYear,Rating,DurationValue,DurationUnit,DurationText,Description")] Content content)
        {
            if (id != content.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(content);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContentExists(content.Id))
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
            return View(content);
        }

        // GET: Contents/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var content = await _context.Contents
                .FirstOrDefaultAsync(m => m.Id == id);
            if (content == null)
            {
                return NotFound();
            }

            return View(content);
        }

        // POST: Contents/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var content = await _context.Contents.FindAsync(id);
            if (content != null)
            {
                _context.Contents.Remove(content);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ContentExists(int id)
        {
            return _context.Contents.Any(e => e.Id == id);
        }
    }
}
