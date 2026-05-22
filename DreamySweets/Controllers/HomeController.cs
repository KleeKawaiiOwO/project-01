using DreamySweets.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DreamySweets.Controllers
{
    public class HomeController : Controller
    {
        DreamySweetsDBEntities db = new DreamySweetsDBEntities();
        public ActionResult Index()
        {
            ViewBag.Title = "Home Page";

            return View();
        }

        public ActionResult _CategoryList()
        {
            var list = db.Categories
                     .Where(x => x.IsActive == true && x.GroupId == 1)
                     .OrderBy(x => x.SortOrder)
                     .ToList();
            return PartialView(list);
        }

        public ActionResult _FastSale()
        {
            var list = db.Products
                 .Where(p => p.IsActive == true &&
                             p.Categories.Any(c => c.CategoryId == 29))
                 .OrderByDescending(p => p.CreatedAt)
                 .ToList();

            return PartialView(list);
        }

        public ActionResult _NewProducts()
        {
            var list = db.Products
                         .Where(p => p.IsActive == true &&
                                     p.Categories.Any(c => c.CategoryId == 25))
                         .OrderByDescending(p => p.CreatedAt)
                         .ToList();

            return PartialView(list);
        }

        public ActionResult _BestSeller()
        {
            var list = db.Products
                         .Where(p => p.IsActive == true &&
                                     p.Categories.Any(c => c.CategoryId == 26))
                         .OrderByDescending(p => p.Price)
                         .ToList();

            return PartialView(list);
        }

        public ActionResult Contact()
        {
            return View();
        }

        public ActionResult Blog()
        {
            var posts = new List<BlogPost>
            {
                new BlogPost { Id = 1, Image = "blog-1.jpg", Title = "Bánh sinh nhật hoa quả tươi tại TP.HCM: Đặt bánh giao nhanh!", Excerpt = "Bánh sinh nhật hoa quả tươi không chỉ đem lại cảm giác căng tràn sức sống mà còn giúp kích thích vị giác khiến bạn ngon miệng hơn khi thưởng thức." },
                new BlogPost { Id = 2, Image = "blog-2.jpg", Title = "9+ mẫu bánh sinh nhật cute cho bé gái khiến trẻ thích mê", Excerpt = "Những chiếc bánh sinh nhật ngọt ngào và đáng yêu sẽ lựa chọn “chân ái” khi tổ chức tiệc cho bé gái. Đừng quên tham khảo những mẫu bánh siêu xinh từ DreamySweets." },
                new BlogPost { Id = 3, Image = "blog-3.jpg", Title = "A – Z các mẫu bánh sinh nhật hiện đại đơn giản hot trend 2024", Excerpt = "Với sự kết hợp hoàn hảo giữa hương vị thơm ngon, kiểu dáng đẹp mắt và dịch vụ chuyên nghiệp, DreamySweets đã dần chiếm trọn trái tim của các tín đồ bánh ngọt." },
                new BlogPost { Id = 4, Image = "blog-4.jpg", Title = "[HOT] Mẫu bánh sinh nhật con gái đẹp: Đặt bánh giao ngay", Excerpt = "Các mẫu bánh sinh nhật con gái thích thường có vẻ ngoài xinh xắn, tinh xảo. Với công thức độc quyền ít ngọt, các mẫu bánh sau sẽ là lựa chọn hoàn hảo." },
                new BlogPost { Id = 5, Image = "blog-5.jpg", Title = "[Top 7+] Bánh sinh nhật hiện đại cho nam đẹp, sang trọng", Excerpt = "Tặng bánh sinh nhật hiện đại cho nam không chỉ là cách trao gửi yêu thương mà còn thể hiện sự quan tâm đến sở thích cũng như phong cách của họ." },
                new BlogPost { Id = 6, Image = "blog-6.jpg", Title = "Mẫu bánh sinh nhật đẹp cho người yêu và lời chúc ý nghĩa", Excerpt = "Chọn một mẫu bánh sinh nhật đẹp cho người yêu và gửi đến người ấy những lời chúc ý nghĩa sẽ là cách thể hiện tình cảm tốt nhất trong ngày đặc biệt." },
                new BlogPost { Id = 7, Image = "blog-7.jpg", Title = "Bánh sinh nhật đẹp cho bé trai: Mẫu bánh ngộ nghĩnh, dễ thương", Excerpt = "Trong tiệc sinh nhật của những bạn nhỏ, bạn nên chọn các mẫu bánh được trang trí đáng yêu, ngộ nghĩnh như siêu anh hùng, ô tô hay con vật." },
                new BlogPost { Id = 8, Image = "blog-8.jpg", Title = "20+ Các mẫu bánh sinh nhật đẹp, ý nghĩa, dành tặng mẹ yêu", Excerpt = "Bánh sinh nhật không chỉ là món tráng miệng thơm ngon mà còn là một món quà ý nghĩa dành cho người thân yêu nhất trên đời - đó là mẹ." },
                new BlogPost { Id = 9, Image = "blog-9.jpg", Title = "[9+] Mẫu bánh sinh nhật cho mẹ hiện đại, phong cách và ấn tượng", Excerpt = "Chọn một chiếc bánh sinh nhật cho mẹ hiện đại và ấn tượng sẽ là một cách hiệu quả để đem lại những kỷ niệm đẹp và lòng biết ơn sâu sắc." },
                new BlogPost { Id = 10, Image = "blog-10.jpg", Title = "Tổng hợp 9+ kiểu bánh sinh nhật sang trọng cho nữ hot 2024", Excerpt = "Hãy cùng Cái Lò Nướng tôn vinh những người phụ nữ quan trọng trong đời bằng các mẫu bánh sinh nhật sang trọng, thanh lịch và dẫn đầu xu hướng." },
                new BlogPost { Id = 11, Image = "blog-11.jpg", Title = "7+ Ý tưởng bánh sinh nhật độc đáo cho nữ “đẹp chất ngất”", Excerpt = "Tặng một chiếc bánh sinh nhật độc đáo cho nữ sẽ là một cách đặc biệt để trao yêu thương và thể hiện sự tinh tế của bạn dành cho nàng." },
                new BlogPost { Id = 12, Image = "blog-12.jpg", Title = "Các mẫu bánh sinh nhật sang trọng cho nam giới xu hướng 2024", Excerpt = "Các mẫu bánh quý phái, thanh lịch và ấn tượng sau chính là lựa chọn lý tưởng để dành tặng cho anh trai, đối tác hay người bạn đặc biệt." }
            };

            return View(posts);
        }

        public ActionResult Voucher()
        {
            return View();
        }
    }
}
