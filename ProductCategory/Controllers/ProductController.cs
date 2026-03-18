using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Build.Evaluation;
using ProductCategory.Data;

namespace ProductCategory.Controllers
{
    public class ProductController : Controller
    {
        // GET: ProductController
        // Đã gộp và chỉ giữ lại 1 hàm Index này có chứa chức năng tìm kiếm
        public ActionResult Index(string searchString)
        {
            // Giữ lại từ khóa tìm kiếm trên giao diện (nếu muốn)
            ViewData["CurrentFilter"] = searchString;

            // Truy vấn cơ bản lấy toàn bộ dữ liệu
            var data = from p in Data.SeedData.Products
                       join c in Data.SeedData.Categories on p.CategoryId equals c.CategoryId
                       select new Models.ProductViewModel
                       {
                           ProductId = p.ProductId,
                           ProductName = p.ProductName,
                           ProductPrice = p.ProductPrice,
                           CategoryName = c.CategoryName
                       };

            // Kiểm tra xem người dùng có nhập từ khóa tìm kiếm không
            if (!string.IsNullOrEmpty(searchString))
            {
                // Lọc các sản phẩm có tên chứa từ khóa tìm kiếm (không phân biệt hoa/thường)
                data = data.Where(p => p.ProductName.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }

            return View(data);
        }

        // GET: ProductController/Details/5
        public ActionResult Details(int id)
        {
            var product = Data.SeedData.Products.FirstOrDefault(p => p.ProductId == id);
            var category = Data.SeedData.Categories.FirstOrDefault(c => c.CategoryId == product.CategoryId);
            var productViewModel = new Models.ProductViewModel
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                ProductPrice = product.ProductPrice,
                CategoryName = category.CategoryName
            };
            return View(productViewModel);
        }

        // GET: ProductController/Create
        public ActionResult Create()
        {
            ViewBag.CategoryID = new SelectList(Data.SeedData.Categories, "CategoryId", "CategoryName");
            return View();
        }

        // POST: ProductController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Models.Product newProduct)
        {
            if (ModelState.IsValid)
            {
                //Simulate adding the new product to the database
                newProduct.ProductId = Data.SeedData.Products.Max(p => p.ProductId) + 1; // Auto-increment ID
                Data.SeedData.Products.Add(newProduct);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.CategoryID = new SelectList(Data.SeedData.Categories, "CategoryId", "Category", newProduct.CategoryId);
            return View(newProduct);
        }

        // GET: ProductController/Edit/5
        public ActionResult Edit(int id)
        {
            var product = Data.SeedData.Products.FirstOrDefault(p => p.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }
            ViewBag.CategoryID = new SelectList(Data.SeedData.Categories, "CategoryId", "CategoryName", product.CategoryId);
            return View(product);
        }

        // POST: ProductController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Models.Product editProduct)
        {
            if (ModelState.IsValid)
            {
                var product = Data.SeedData.Products.FirstOrDefault(p => p.ProductId == editProduct.ProductId);
                if (product == null)
                {
                    return NotFound();
                }
                product.ProductName = editProduct.ProductName;
                product.ProductPrice = editProduct.ProductPrice;
                product.CategoryId = editProduct.CategoryId;
                return RedirectToAction(nameof(Index));
            }
            ViewBag.CategoryID = new SelectList(Data.SeedData.Categories, "CategoryId", "CategoryName", editProduct.CategoryId);
            return View(editProduct);
        }

        // GET: ProductController/Delete/5
        public ActionResult Delete(int id)
        {
            var product = Data.SeedData.Products.FirstOrDefault(p => p.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }
            var category = Data.SeedData.Categories.FirstOrDefault(c => c.CategoryId == product.CategoryId);
            ViewBag.CategoryName = category?.CategoryName;
            return View(product);
        }

        // POST: ProductController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var product = Data.SeedData.Products.FirstOrDefault(p => p.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }
            SeedData.Products.Remove(product);
            return RedirectToAction(nameof(Index));
        }
    }
}