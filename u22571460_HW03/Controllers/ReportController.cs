using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using u22571460_HW03.Models;

namespace u22571460_HW03.Controllers
{
    public class ReportController : Controller
    {
        private readonly BikeStoresEntities db = new BikeStoresEntities();
        private string ReportsDir => Server.MapPath("~/App_Data/Reports");

        public async Task<ActionResult> Index()
        {
            var byBrand = await db.order_items
                .Include(oi => oi.product.brand)
                .GroupBy(oi => oi.product.brand.brand_name)
                .Select(g => new { Label = g.Key, Qty = g.Sum(x => (int?)x.quantity) ?? 0 })
                .OrderByDescending(x => x.Qty)
                .ToListAsync();

            var vm = new ReportViewModel();
            foreach (var x in byBrand)
            {
                vm.Labels.Add(x.Label);
                vm.Data.Add(x.Qty);
                vm.Rows.Add(new ReportRow { Label = x.Label, Quantity = x.Qty });
            }

            Directory.CreateDirectory(ReportsDir);
            var files = new DirectoryInfo(ReportsDir).GetFiles()
                .OrderByDescending(f => f.CreationTimeUtc)
                .Take(50);

            vm.Archive = files.Select(f => new ArchiveItem
            {
                FileName = f.Name,
                FileType = f.Extension.Trim('.').ToLowerInvariant(),
                SizeKB = Math.Max(1, f.Length / 1024),
                Created = f.CreationTime
            }).ToList();

            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Save(string fileName, string fileType, string fileData)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(fileType) || string.IsNullOrWhiteSpace(fileData))
            {
                TempData["Error"] = "Provide a filename, file type, and generate the report before saving.";
                return RedirectToAction("Index");
            }

            Directory.CreateDirectory(ReportsDir);

            var comma = fileData.IndexOf(',');
            var base64 = comma > -1 ? fileData.Substring(comma + 1) : fileData;
            byte[] bytes;
            try { bytes = Convert.FromBase64String(base64); }
            catch
            {
                TempData["Error"] = "Invalid file data.";
                return RedirectToAction("Index");
            }

            var safeName = string.Join("_", fileName.Split(Path.GetInvalidFileNameChars())).Trim();
            if (string.IsNullOrWhiteSpace(safeName)) safeName = "Report";

            var ext = fileType.ToLowerInvariant() == "pdf" ? ".pdf" : ".png";
            var path = Path.Combine(ReportsDir, safeName + ext);
            System.IO.File.WriteAllBytes(path, bytes);

            TempData["Success"] = $"Saved {safeName}{ext}";
            return RedirectToAction("Index");
        }

        public ActionResult Download(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return HttpNotFound();
            var path = Path.Combine(ReportsDir, name);
            if (!System.IO.File.Exists(path)) return HttpNotFound();

            var ext = Path.GetExtension(path).ToLowerInvariant();
            var mime = ext == ".pdf" ? "application/pdf" : "image/png";
            return File(path, mime, name);
        }

        public ActionResult Delete(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return HttpNotFound();
            var path = Path.Combine(ReportsDir, name);
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            TempData["Success"] = $"Deleted {name}";
            return RedirectToAction("Index");
        }
    }
}
