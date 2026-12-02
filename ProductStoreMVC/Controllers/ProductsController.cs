using Microsoft.AspNetCore.Mvc;
using ProductStoreMVC.Data;
using ProductStoreMVC.Models;
using ProductStoreMVC.Services;

namespace ProductStoreMVC.Controllers
{
    // MVC controller of the Product Store (SMT Lab 09).
    // Every action takes data from the repository and passes it to a view.
    public class ProductsController : Controller
    {
        private readonly ProductRepository _repository;
        private readonly ProductImageService _imageService;

        public ProductsController(ProductRepository repository, ProductImageService imageService)
        {
            _repository = repository;
            _imageService = imageService;
        }

        // GET: /Products
        public async Task<IActionResult> Index(string? search)
        {
            ViewBag.SearchTerm = search;
            List<Product> products = await _repository.GetAllAsync(search);
            return View(products);
        }

        // GET: /Products/Details/5
        public async Task<IActionResult> Details(int id)
        {
            Product? product = await _repository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // GET: /Products/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile? photo)
        {
            string? imageError = _imageService.Validate(photo);
            if (imageError != null)
            {
                ViewBag.ImageError = imageError;
            }
            if (!ModelState.IsValid || imageError != null)
            {
                return View(product);
            }

            product.ImagePath = await _imageService.SaveAsync(photo!);
            await _repository.AddAsync(product);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Products/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            Product? product = await _repository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // POST: /Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product product, IFormFile? newPhoto)
        {
            if (newPhoto != null && newPhoto.Length > 0)
            {
                string? imageError = _imageService.Validate(newPhoto);
                if (imageError != null)
                {
                    ViewBag.ImageError = imageError;
                    return View(product);
                }

                string oldPath = product.ImagePath;
                product.ImagePath = await _imageService.SaveAsync(newPhoto);
                _imageService.Delete(oldPath);
            }
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            await _repository.UpdateAsync(product);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Products/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            Product? product = await _repository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // POST: /Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            Product? product = await _repository.GetByIdAsync(id);
            if (product != null)
            {
                _imageService.Delete(product.ImagePath);
                await _repository.DeleteAsync(id);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
