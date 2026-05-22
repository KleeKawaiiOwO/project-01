using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using DreamySweets.Models;

namespace DreamySweets.Controllers
{
    public class ProductsController : Controller
    {
        private DreamySweetsDBEntities db = new DreamySweetsDBEntities();

        // GET: Products
        [HttpGet]
        public ActionResult Index()
        {
            return View(db.Products.ToList());
        }

        private IQueryable<Product> FilterProducts(string range, string kw, string[] selectedCategories)
        {
            var products = db.Products.Include("Categories")
                                      .Where(p => p.IsActive == true)
                                      .AsQueryable();

            if (!string.IsNullOrEmpty(kw))
            {
                products = products.Where(p => p.ProdName.Contains(kw));
            }

            if (!string.IsNullOrEmpty(range) && range != "-")
            {
                string[] prices = range.Split('-');
                if (prices.Length > 0)
                {
                    decimal min = decimal.Parse(prices[0]);
                    if (prices.Length > 1 && !string.IsNullOrEmpty(prices[1]))
                    {
                        decimal max = decimal.Parse(prices[1]);
                        products = products.Where(p => p.Price >= min && p.Price <= max);
                    }
                    else
                    {
                        products = products.Where(p => p.Price >= min);
                    }
                }
            }

            if (selectedCategories != null && selectedCategories.Length > 0)
            {
                products = products.Where(p => p.Categories.Any(c => selectedCategories.Contains(c.CatSlug)));
            }

            return products;
        }

        [ChildActionOnly]
        public ActionResult Sidebar()
        {
            var sidebarData = db.CategoryGroups
                .Include("Categories")
                .Where(g => g.IsActive == true)
                .OrderBy(g => g.SortOrder)
                .ToList();

            return PartialView("_Sidebar", sidebarData);
        }
        [HttpGet]
        public ActionResult List(string kw)
        {
            var products = FilterProducts(null, kw, null);
            ViewBag.Keyword = kw;
            return View(products.ToList());
        }

        [HttpPost]
        public ActionResult List(string range, string kw, string[] selectedCategories)
        {
            var products = FilterProducts(range, kw, selectedCategories);

            ViewBag.SelectedCats = selectedCategories;
            ViewBag.Keyword = kw;
            ViewBag.CurrentRange = range;

            return View("List", products.ToList());
        }

        [ChildActionOnly]
        public ActionResult CategoryList()
        {
            var categories = db.Categories
                   .Where(c => c.GroupId == 1 && c.IsActive == true)
                   .OrderBy(c => c.SortOrder)
                   .ToList();
            return PartialView("_CategoryList", categories);
        }

        [ChildActionOnly]
        public ActionResult CategoryStatus()
        {
            var categories = db.Categories
                   .Where(c => c.GroupId == 5 && c.IsActive == true)
                   .OrderBy(c => c.SortOrder)
                   .ToList();
            return PartialView("_CategoryStatus", categories);
        }

        // GET: Products/Details/5
        [HttpGet]
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Product product = db.Products.Include("Categories")
                                         .Include("ProductImages") 
                                         .FirstOrDefault(p => p.ProductId == id);

            if (product == null) return HttpNotFound();

            var currentCatId = product.Categories
                .Where(c => c.GroupId == 1)
                .Select(c => c.CategoryId)
                .FirstOrDefault();

            var relatedProducts = new List<Product>();

            if (currentCatId > 0)
            {
                relatedProducts = db.Products
                    .Include("Categories")
                    .Where(p => p.IsActive == true
                             && p.ProductId != id
                             && p.Categories.Any(c => c.CategoryId == currentCatId))
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(8)
                    .ToList();
            }
            else
            {
                relatedProducts = db.Products
                    .Include("Categories")
                    .Where(p => p.IsActive == true && p.ProductId != id)
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(3)
                    .ToList();
            }

            ViewBag.RelatedProducts = relatedProducts;

            return View(product);
        }

        // GET: Products/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product product, HttpPostedFileBase uploadMainImage, HttpPostedFileBase uploadReviewImage)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // 1. Xử lý Ảnh đại diện chính (MainImage)
                    if (uploadMainImage != null && uploadMainImage.ContentLength > 0)
                    {
                        // Lấy tên file (có thể thêm logic đổi tên file để tránh trùng)
                        string _FileName = System.IO.Path.GetFileName(uploadMainImage.FileName);

                        string _path = System.IO.Path.Combine(Server.MapPath("~/Content/assets/img/"), _FileName);

                        // Lưu file lên server
                        uploadMainImage.SaveAs(_path);

                        // Gán tên file vào đối tượng product để lưu xuống DB
                        product.MainImage = _FileName;
                    }

                    // 2. Xử lý Ảnh Review (ReviewImage)
                    if (uploadReviewImage != null && uploadReviewImage.ContentLength > 0)
                    {
                        string _FileName = System.IO.Path.GetFileName(uploadReviewImage.FileName);
                        string _path = System.IO.Path.Combine(Server.MapPath("~/Content/assets/img/"), _FileName);
                        uploadReviewImage.SaveAs(_path);
                        product.ReviewImage = _FileName;
                    }

                    product.CreatedAt = DateTime.Now; 

                    // 4. Lưu vào Database
                    db.Products.Add(product);
                    db.SaveChanges();

                    // 5. Load lại trang (Redirect)
                    // Quay về trang quản lý Admin sau khi lưu thành công
                    return RedirectToAction("Index", "Admin");
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "Lỗi lưu dữ liệu: " + ex.Message;
                }
            }

            // Nếu lỗi validation hoặc lỗi try-catch thì trả về lại View để nhập lại
            return View(product);
        }

        // GET: Products/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // POST: Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ProductId,SKU,ProdName,ProdSlug,Description,ReviewText,Price,OriginalPrice,StockQuantity,MainImage,ReviewImage,IsActive,CreatedAt")] Product product)
        {
            if (ModelState.IsValid)
            {
                db.Entry(product).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index", "Admin");
            }
            return View(product);
        }

        // GET: Products/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // POST: Products/Delete/5
        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            // 1. Tìm sản phẩm trong DB
            Product product = db.Products.Find(id);

            if (product != null)
            {
                // 2. Xóa ảnh đại diện chính (MainImage) nếu có
                if (!string.IsNullOrEmpty(product.MainImage))
                {
                    // Đường dẫn phải trùng với đường dẫn lúc bạn lưu (Create)
                    string mainImgPath = Request.MapPath("~/Content/assets/img/" + product.MainImage);

                    // Kiểm tra file có tồn tại không rồi mới xóa
                    if (System.IO.File.Exists(mainImgPath))
                    {
                        System.IO.File.Delete(mainImgPath);
                    }
                }

                // 3. Xóa ảnh Review (ReviewImage) nếu có
                if (!string.IsNullOrEmpty(product.ReviewImage))
                {
                    string reviewImgPath = Request.MapPath("~/Content/assets/img/" + product.ReviewImage);

                    if (System.IO.File.Exists(reviewImgPath))
                    {
                        System.IO.File.Delete(reviewImgPath);
                    }
                }

                // 4. Xóa dữ liệu trong Database
                db.Products.Remove(product);
                db.SaveChanges();
            }

            return RedirectToAction("Index", "Admin");
        }
    }
}
