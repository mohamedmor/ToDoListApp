using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoListApp.Data;
using ToDoListApp.Models;

namespace ToDoListApp.Controllers
{
    public class TodoItemController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private const int PageSize = 5;

        public TodoItemController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: /TodoItem?CurrentPage=1&SearchDeadline=
        public async Task<IActionResult> Index(int CurrentPage = 1, DateTime? SearchDeadline = null)
        {
            if (CurrentPage < 1) CurrentPage = 1;

            var query = _context.TodoItems.AsQueryable();

            if (SearchDeadline.HasValue)
            {
                query = query.Where(t => t.Deadline.Date == SearchDeadline.Value.Date);
            }

            query = query.OrderBy(t => t.Deadline);

            var totalItems = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)PageSize);
            if (totalPages < 1) totalPages = 1;
            if (CurrentPage > totalPages) CurrentPage = totalPages;

            var items = await query
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            ViewBag.CurrentPage = CurrentPage;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchDeadline = SearchDeadline?.ToString("yyyy-MM-dd");

            return View(items);
        }

        // GET: /TodoItem/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /TodoItem/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TodoItem model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.UploadFile != null && model.UploadFile.Length > 0)
            {
                var (storedName, originalName) = await SaveFileAsync(model.UploadFile);
                model.FilePath = storedName;
                model.FileName = originalName;
            }

            _context.TodoItems.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: /TodoItem/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.TodoItems.FindAsync(id);
            if (item == null) return NotFound();

            return View(item);
        }

        // POST: /TodoItem/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TodoItem model)
        {
            if (id != model.Id) return NotFound();

            var existing = await _context.TodoItems.FindAsync(id);
            if (existing == null) return NotFound();

            if (!ModelState.IsValid)
            {
                // keep the existing file info visible on validation errors
                model.FilePath = existing.FilePath;
                model.FileName = existing.FileName;
                return View(model);
            }

            existing.Title = model.Title;
            existing.Description = model.Description;
            existing.Deadline = model.Deadline;

            if (model.UploadFile != null && model.UploadFile.Length > 0)
            {
                // remove old file if present
                DeletePhysicalFile(existing.FilePath);

                var (storedName, originalName) = await SaveFileAsync(model.UploadFile);
                existing.FilePath = storedName;
                existing.FileName = originalName;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // POST: /TodoItem/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.TodoItems.FindAsync(id);
            if (item == null) return NotFound();

            DeletePhysicalFile(item.FilePath);

            _context.TodoItems.Remove(item);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: /TodoItem/Download/5
        public async Task<IActionResult> Download(int id)
        {
            var item = await _context.TodoItems.FindAsync(id);
            if (item == null || string.IsNullOrEmpty(item.FilePath)) return NotFound();

            var fullPath = Path.Combine(_env.WebRootPath, "uploads", item.FilePath);
            if (!System.IO.File.Exists(fullPath)) return NotFound();

            var bytes = await System.IO.File.ReadAllBytesAsync(fullPath);
            var downloadName = string.IsNullOrEmpty(item.FileName) ? item.FilePath : item.FileName;

            return File(bytes, "application/octet-stream", downloadName);
        }

        private async Task<(string storedName, string originalName)> SaveFileAsync(Microsoft.AspNetCore.Http.IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var storedName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var fullPath = Path.Combine(uploadsFolder, storedName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return (storedName, file.FileName);
        }

        private void DeletePhysicalFile(string storedName)
        {
            if (string.IsNullOrEmpty(storedName)) return;

            var fullPath = Path.Combine(_env.WebRootPath, "uploads", storedName);
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }
    }
}
