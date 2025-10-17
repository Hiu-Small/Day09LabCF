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
    public class NthSan_PhamController : Controller
    {
        private readonly NthCFContext _context;

        public NthSan_PhamController(NthCFContext context)
        {
            _context = context;
        }

        // GET: NthSan_Pham
        public async Task<IActionResult> Index()
        {
            var nthCFContext = _context.NthSan_Phams.Include(n => n.NthLoai_San_Pham);
            return View(await nthCFContext.ToListAsync());
        }

        // GET: NthSan_Pham/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nthSan_Pham = await _context.NthSan_Phams
                .Include(n => n.NthLoai_San_Pham)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nthSan_Pham == null)
            {
                return NotFound();
            }

            return View(nthSan_Pham);
        }

        // GET: NthSan_Pham/Create
        public IActionResult Create()
        {
            ViewData["MaLoai"] = new SelectList(_context.NthLoai_San_Phams, "Id", "TenLoai");
            return View();
        }

        // POST: NthSan_Pham/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MaSanPham,TenSanPham,HinhAnh,SoLuong,DonGia,MaLoai")] NthSan_Pham nthSan_Pham)
        {
            if (_context.NthSan_Phams.Any(x => x.MaSanPham == nthSan_Pham.MaSanPham))
            {
                ModelState.AddModelError("MaSanPham", "Mã sản phẩm đã tồn tại!");
            }

            if (ModelState.IsValid)
            {
                _context.Add(nthSan_Pham);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaLoai"] = new SelectList(_context.NthLoai_San_Phams, "Id", "TenLoai", nthSan_Pham.MaLoai);
            return View(nthSan_Pham);
        }

        // GET: NthSan_Pham/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nthSan_Pham = await _context.NthSan_Phams.FindAsync(id);
            if (nthSan_Pham == null)
            {
                return NotFound();
            }
            ViewData["MaLoai"] = new SelectList(_context.NthLoai_San_Phams, "Id", "TenLoai", nthSan_Pham.MaLoai);
            return View(nthSan_Pham);
        }

        // POST: NthSan_Pham/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("Id,MaSanPham,TenSanPham,HinhAnh,SoLuong,DonGia,MaLoai")] NthSan_Pham nthSan_Pham)
        {
            if (id != nthSan_Pham.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(nthSan_Pham);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NthSan_PhamExists(nthSan_Pham.Id))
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
            ViewData["MaLoai"] = new SelectList(_context.NthLoai_San_Phams, "Id", "TenLoai", nthSan_Pham.MaLoai);
            return View(nthSan_Pham);
        }

        // GET: NthSan_Pham/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nthSan_Pham = await _context.NthSan_Phams
                .Include(n => n.NthLoai_San_Pham)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nthSan_Pham == null)
            {
                return NotFound();
            }

            return View(nthSan_Pham);
        }

        // POST: NthSan_Pham/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var nthSan_Pham = await _context.NthSan_Phams.FindAsync(id);
            if (nthSan_Pham != null)
            {
                _context.NthSan_Phams.Remove(nthSan_Pham);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NthSan_PhamExists(long id)
        {
            return _context.NthSan_Phams.Any(e => e.Id == id);
        }
    }
}
