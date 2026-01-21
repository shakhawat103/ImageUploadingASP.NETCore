using ImageUploadingASP.NETCore.Models;
using Microsoft.AspNetCore.Mvc;

namespace ImageUploadingASP.NETCore.Controllers
{
    public class ProductController : Controller
    {
        private readonly ImageDbContext context;

        private readonly IWebHostEnvironment env;

        public ProductController(ImageDbContext context, IWebHostEnvironment env)
        {
            this.context = context;
            this.env = env;
        }

        public IActionResult Index()
        {
            return View(context.Products.ToList());
        }

        public IActionResult AddProduct()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddProduct(ProductViewModel prod)
        {
            string Filename = "";

            if (prod.Photo != null)
            {
                var extension = Path.GetExtension(prod.Photo.FileName).ToLower();
                if (extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".gif")
                {
                    TempData["ext_msg"] = "Only .jpg, .jpeg, .png, .gif files are allowed";
                    return RedirectToAction("AddProduct");
                }
                else
                {
                    var size = prod.Photo.Length;
                    if (size > 1048576)
                    {
                        TempData["size_msg"] = "File size cannot be more than 1 MB";
                        return RedirectToAction("AddProduct");
                    }
                    else
                    {
                        string uploadDir = Path.Combine(env.WebRootPath, "Images");
                        Filename = Guid.NewGuid().ToString() + "_" + prod.Photo.FileName;
                        string filePath = Path.Combine(uploadDir, Filename);
                        //using (var fileStream = new FileStream(filePath, FileMode.Create))
                        //{
                        //    prod.Photo.CopyTo(fileStream);
                        //}
                        prod.Photo.CopyTo(new FileStream(filePath, FileMode.Create));

                        Product product = new Product()
                        {
                            Name = prod.Name,
                            Price = prod.Price,
                            ImagePath = Filename
                        };

                        context.Products.Add(product);
                        context.SaveChanges();
                        TempData["msg"] = "Product Added Successfully";
                        return RedirectToAction("Index");
                    }
                }
            }
            return View();
        }
    }
}
