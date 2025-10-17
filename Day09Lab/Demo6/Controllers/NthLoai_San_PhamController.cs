using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Demo6.Models;

namespace Demo6.Controllers
{
    public class NthLoai_San_PhamController : Controller
    {
        private readonly NthCFContext _context;

        public NthLoai_San_PhamController(NthCFContext context)
        {
            _context = context;
        }

        // GET: NthLoai_San_Pham
        public async Task<IActionResult> Index()
        {
            return View(await _context.NthLoai_San_Phams.ToListAsync());
        }

        // GET: NthLoai_San_Pham/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nthLoai_San_Pham = await _context.NthLoai_San_Phams
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nthLoai_San_Pham == null)
            {
                return NotFound();
            }

            return View(nthLoai_San_Pham);
        }

        // GET: NthLoai_San_Pham/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: NthLoai_San_Pham/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MaLoai,TenLoai,TrangThai")] NthLoai_San_Pham nthLoai_San_Pham)
        {
            if (_context.NthLoai_San_Phams.Any(x => x.MaLoai == nthLoai_San_Pham.MaLoai))
            {
                ModelState.AddModelError("MaLoai", "Mã loại đã tồn tại!");
            }
            if (ModelState.IsValid)
            {
                _context.Add(nthLoai_San_Pham);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(nthLoai_San_Pham);
        }

        // GET: NthLoai_San_Pham/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nthLoai_San_Pham = await _context.NthLoai_San_Phams.FindAsync(id);
            if (nthLoai_San_Pham == null)
            {
                return NotFound();
            }
            return View(nthLoai_San_Pham);
        }

        // POST: NthLoai_San_Pham/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,MaLoai,TenLoai,TrangThai")] NthLoai_San_Pham nthLoai_San_Pham)
        {
            if (id != nthLoai_San_Pham.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(nthLoai_San_Pham);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NthLoai_San_PhamExists(nthLoai_San_Pham.Id))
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
            return View(nthLoai_San_Pham);
        }

        // GET: NthLoai_San_Pham/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nthLoai_San_Pham = await _context.NthLoai_San_Phams
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nthLoai_San_Pham == null)
            {
                return NotFound();
            }

            return View(nthLoai_San_Pham);
        }

        // POST: NthLoai_San_Pham/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var nthLoai_San_Pham = await _context.NthLoai_San_Phams.FindAsync(id);
            if (nthLoai_San_Pham != null)
            {
                _context.NthLoai_San_Phams.Remove(nthLoai_San_Pham);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NthLoai_San_PhamExists(int id)
        {
            return _context.NthLoai_San_Phams.Any(e => e.Id == id);
        }
    }
}
