using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeEmpire.Intranet.Data;
using OfficeEmpire.Intranet.Models;
using System.Security.Claims;

namespace OfficeEmpire.Intranet.Controllers.Document
{
    [Authorize]
    public class AttachmentController : Controller
    {
        private readonly OfficeEmpireIntranetContext _context;
        private readonly IWebHostEnvironment _env;

        public AttachmentController(OfficeEmpireIntranetContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ✅ Lista widocznych dokumentów
        public async Task<IActionResult> Index()
        {
            return View("~/Views/Document/Attachment/Index.cshtml", await _context.Attachments.ToListAsync());
        }

        // ✅ Widok formularza do dodawania
        public IActionResult Upload()
        {
            return View("~/Views/Document/Attachment/Upload.cshtml");
        }

        // ✅ Obsługa formularza uploadu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("", "No file selected");
                return View("~/Views/Document/Attachment/Upload.cshtml");
            }

            // ✅ Lista dozwolonych rozszerzeń
            var allowedExtensions = new[]
            {
                ".jpg", ".jpeg", ".png", ".pdf", ".xlsx", ".docx", ".txt"
            };

            // ✅ Sprawdzenie rozszerzenia
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("", $"Files with extension '{extension}' are not allowed.");
                return View("~/Views/Document/Attachment/Upload.cshtml");
            }

            // ✅ Tworzenie folderu "uploads", jeśli nie istnieje
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            // ✅ Ścieżka zapisu pliku
            var filePath = Path.Combine(uploadsFolder, file.FileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // ✅ Zapisz informacje o pliku do bazy danych
            var attachment = new Attachment
            {
                FileName = file.FileName,
                FilePath = "/uploads/" + file.FileName,
                FileType = extension, // teraz zapisujemy rozszerzenie zamiast ContentType
                UploadedBy = User.Identity?.Name ?? "Unknown",
                UploadDate = DateTime.Now
            };

            _context.Attachments.Add(attachment);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ✅ Usuwanie plików – tylko dla Admina
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var attachment = await _context.Attachments.FindAsync(id);
            if (attachment == null)
                return NotFound();

            var physicalPath = Path.Combine(_env.WebRootPath, attachment.FilePath.TrimStart('/'));
            if (System.IO.File.Exists(physicalPath))
            {
                System.IO.File.Delete(physicalPath);
            }

            _context.Attachments.Remove(attachment);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
