using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Core.Types;
using TestCoreApp.Models;
using TestCoreApp.Repository.Base;

namespace TestCoreApp.Controllers
{
    [Authorize(Roles = "Admin")]

    public class CategoryController : Controller
    {
		//public CategoryController(IRepository<Category> repository)
		//{
		//	_repository = repository;
		//}
        //private IRepository<Category> _repository;

		public CategoryController(IUnitOfWork _myunit)
		{
			myunit = _myunit;
		}
		private readonly IUnitOfWork myunit;


		public async Task<IActionResult> Index()
        {
            return View(await myunit.categories.FindAllAsync());
        }

        //GET
        public IActionResult New()
        {
            return View();
        }

        //POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult New(Category category)
        {
            if (ModelState.IsValid)
            {
                if (category.clientFile != null)
                {
                    MemoryStream stream = new MemoryStream();
                    category.clientFile.CopyTo(stream);
                    category.dbImage=stream.ToArray();
                }
                myunit.categories.AddOne(category);
                TempData["SuccessfulAdd"] = "New Category has been added successfully.";
                return RedirectToAction("Index", "Category");
            }
            else
            {
                return View(category);
            }
        }

        //GET
        public IActionResult Edit(int? Id)
        {
            if (Id == null || Id == 0) { return NotFound(); }
            var category = myunit.categories.FindById(Id.Value);
            if (category == null) { return NotFound(); }

            return View(category);
        }

        //POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                myunit.categories.UpdateOne(category);
                TempData["SuccessfulEdit"] = "The Category has been Updated successfully.";
                return RedirectToAction("Index", "Category");
            }
            else
            {
                return View(category);
            }
        }

        //GET
        public IActionResult Delete(int? Id)
        {
            if (Id == null || Id == 0) { return NotFound(); }
            var category = myunit.categories.FindById(Id.Value);
            if (category == null) { return NotFound(); }

            return View(category);
        }

        //POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Category category)
        {
            myunit.categories.DeleteOne(category);
            TempData["SuccessfulDelete"] = "The Category has been Removed successfully.";
            return RedirectToAction("Index","Category");
        }

    }
}
