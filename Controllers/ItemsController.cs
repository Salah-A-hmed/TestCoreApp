using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TestCoreApp.Data;
using TestCoreApp.Models;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace TestCoreApp.Controllers
{
    [Authorize(Roles ="User")]
    public class ItemsController : Controller
    {
        public ItemsController(AppDbContext db, IHostingEnvironment host)
        {
            _db = db;
            _host = host;   
        }
        private readonly IHostingEnvironment _host;
        private readonly AppDbContext _db;
        public IActionResult Index()
        {
            IEnumerable<Item> ItemsList = _db.Items.Include(c => c.Category).ToList();
            return View(ItemsList);
        }
        //Get
        public IActionResult New()
        {
            createSelectList();
            return View();
        }

        //Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult New(Item item)
        {
            if (ModelState.IsValid)
            {
                string fileName=string.Empty;
                if (item.clientFile != null)
                {
                    string myUpload = Path.Combine(_host.WebRootPath, "images");
                    fileName = item.clientFile.FileName;
                    string fullPath = Path.Combine(myUpload, fileName);
                    item.clientFile.CopyTo(new FileStream(fullPath, FileMode.Create));
                    item.imagePath = fileName;

                }
                _db.Items.Add(item);
                _db.SaveChanges();
                TempData["SuccessfulAdd"] = "New Item has been added successfully.";
                return RedirectToAction("Index", "Items");
            }
            else { return View(item); }
        }
        public void createSelectList(int selectId = 1)
        {
            List<Category> categories = _db.Categories.ToList();
            SelectList listItems = new SelectList(categories, "Id", "Name", selectId);
            ViewBag.CategoryList = listItems;
        }

        //Get
        public IActionResult Edit(int? Id)
        {
            if (Id == null || Id == 0) { return NotFound(); }
            var item = _db.Items.Find(Id);
            if (item == null) { return NotFound(); }
            createSelectList(item.CategoryId);
            return View(item);
        }

        //Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Item item)
        {
            if (ModelState.IsValid)
            {
                _db.Items.Update(item);
                _db.SaveChanges();
                TempData["SuccessfulEdit"] = "The Item has been Updated successfully.";
                return RedirectToAction("Index", "Items");
            }
            else { return View(item); }
        }
        //Get
        public IActionResult Delete(int? Id)
        {
            if (Id == null || Id == 0) { return NotFound(); }
            var item = _db.Items.Find(Id);
            if (item == null) { return NotFound(); }
            createSelectList(item.CategoryId);
            return View(item);
        }

        //Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Item item)
        {
            _db.Items.Remove(item);
                _db.SaveChanges();
            TempData["SuccessfulDelete"] = "The Item has been Removed successfully.";
            return RedirectToAction("Index", "Items");
        }
    }
}
