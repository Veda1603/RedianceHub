using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RadianceHub.Models;
using RadianceHub.Repositories;

namespace RadianceHub.Controllers
{
    // Keeping the index catalog view open to the public,
    // but securing administrative actions behind authorization.
    public class ProductsController : Controller
    {
        private readonly IProductRepository _productRepository;

        public ProductsController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        // PUBLIC: Anyone can browse the gorgeous formula directory
        [AllowAnonymous]
        public IActionResult Index(string category, string skinType)
        {
            var products = _productRepository.GetAllProducts();

            // Filter logic
            if (!string.IsNullOrEmpty(category))
            {
                products = products.Where(p => p.Category == category).ToList();
            }

            if (!string.IsNullOrEmpty(skinType))
            {
                products = products.Where(p => p.SkinType == skinType).ToList();
            }

            return View(products);
        }

        // SECURED: Must be logged in to view detailed clinical profiles
        [Authorize]
        public IActionResult Details(int id)
        {
            var product = _productRepository.GetProductById(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // SECURED: Must be logged in to open the creation catalog form
        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        // SECURED: Must be logged in to commit new botanical products
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _productRepository.AddProduct(product);
                TempData["Success"] = "The botanical formula has been safely registered to the catalog!";
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        // SECURED: Must be logged in to modify formula parameters
        [Authorize]
        public IActionResult Edit(int id)
        {
            var product = _productRepository.GetProductById(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // SECURED: Must be logged in to commit modifications
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                _productRepository.UpdateProduct(product);
                TempData["Success"] = "The product profiles have been beautifully updated.";
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        // SECURED: Must be logged in to initiate product retirement forms
        [Authorize]
        public IActionResult Delete(int id)
        {
            var product = _productRepository.GetProductById(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // SECURED: Must be logged in to execute hard-deletes
        [Authorize]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _productRepository.DeleteProduct(id);
            TempData["Success"] = "The formula has been successfully retired from your inventory.";
            return RedirectToAction(nameof(Index));
        }
    }
}