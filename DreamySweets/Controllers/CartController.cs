using DreamySweets.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

public class CartController : Controller
{
    private DreamySweetsDBEntities db = new DreamySweetsDBEntities();

    private List<CartItemViewModel> GetCartFromSession()
    {
        var cart = Session["Cart"] as List<CartItemViewModel>;
        if(cart == null)
        {
            cart = new List<CartItemViewModel>();
            Session["Cart"] = cart;
        }
        return cart;
    }

    public ActionResult Index()
    {
        var cart = GetCartFromSession();

        return View(cart);
    }

    public ActionResult CheckOut()
    {
        if (Session["UserId"] == null)
        {
            TempData["ErrorLogin"] = "Bạn cần đăng nhập để thực hiện thanh toán!";
        }

        var cart = GetCartFromSession();

        return View(cart);
    }

    [HttpPost]
    public ActionResult AddToCart(int ProductId, int Quantity = 1, string Note = "")
    {
        try
        {
            var product = db.Products.Find(ProductId);
            if(product == null)
            {
                TempData["Error"] = "Không tìm thấy sản phẩm!";
                return RedirectToAction("Index", "Products");
            }

            var cart = GetCartFromSession();

            var existingItem = cart.FirstOrDefault(x => x.ProductId == ProductId);

            if (existingItem != null)
            {
                existingItem.Quantity += Quantity;
                if (!string.IsNullOrEmpty(Note))
                {
                    existingItem.Note = Note;
                }
            }
            else
            {
                var cartItem = new CartItemViewModel
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProdName,
                    MainImage = product.MainImage,
                    Quantity = Quantity,
                    UnitPrice = product.Price,
                    Note = Note,
                    Category = product.Categories.FirstOrDefault()?.CatName ?? ""
                };
                cart.Add(cartItem);
            }
            Session["Cart"] = cart;
            return RedirectToAction("Index", "Cart");

        }
        catch (Exception ex)
        {
            TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
            return RedirectToAction("Details", "Products", new { id = ProductId });
        }
    }

    [HttpPost]
    public ActionResult UpdateQuantity(int ProductId, int Quantity)
    {
        try
        {
            var cart = GetCartFromSession();
            var item = cart.FirstOrDefault(x => x.ProductId == ProductId);

            if (item != null)
            {
                if (Quantity > 0)
                {
                    item.Quantity = Quantity;
                }
                else
                {
                    cart.Remove(item);
                }
                Session["Cart"] = cart;
                TempData["Success"] = "Đã cập nhật giỏ hàng!";
            }

            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public ActionResult RemoveFromCart(int ProductId)
    {
        try
        {
            var cart = GetCartFromSession();
            var item = cart.FirstOrDefault(x => x.ProductId == ProductId);

            if (item != null)
            {
                cart.Remove(item);
                Session["Cart"] = cart;
                TempData["Success"] = "Đã xóa sản phẩm khỏi giỏ hàng!";
            }

            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public ActionResult ApplyVoucher(string VoucherCode)
    {

        using (var db = new DreamySweetsDBEntities())
        {
            // 2. Tìm mã trong DB
            var voucher = db.Vouchers.FirstOrDefault(v => v.VoucherCode == VoucherCode && v.IsActive == true);

            // 3. Validate cơ bản (Tồn tại & Hạn sử dụng)
            if (voucher == null || voucher.ExpiryDate < DateTime.Now)
            {
                TempData["VoucherMessage"] = "Mã không tồn tại hoặc đã hết hạn.";
                // Xóa session cũ nếu mã sai để tránh lỗi
                Session["CurrentVoucher"] = null;
            }
            else
            {
                // 4. Lưu Voucher hợp lệ vào Session
                Session["CurrentVoucher"] = voucher;
                TempData["VoucherMessage"] = null; // Xóa thông báo lỗi cũ
                TempData["Success"] = "Áp dụng mã thành công!";
            }
        }

        return RedirectToAction("Index");
    }

    public ActionResult RemoveVoucher()
    {
        Session["CurrentVoucher"] = null;
        return RedirectToAction("Index");
    }

    [HttpPost]
    public ActionResult ProcessCheckout(string CustomerName, string Phone, string ShippingAddress, string MessageCard)
    {

        if (Session["UserId"] == null)
        {
            TempData["ErrorLogin"] = "Bạn cần đăng nhập để thực hiện thanh toán!";
            return RedirectToAction("CheckOut");
        }

        var cart = GetCartFromSession();
        if (cart == null || cart.Count == 0)
        {
            TempData["Error"] = "Giỏ hàng trống!";
            return RedirectToAction("Index");
        }

        // 1. Tính toán lại số liệu
        decimal subtotal = cart.Sum(x => x.TotalPrice);
        decimal discount = 0;
        decimal shippingFee = 0; // Có thể cập nhật logic phí ship tại đây
        int? voucherId = null;

        var currentVoucher = Session["CurrentVoucher"] as DreamySweets.Models.Voucher;
        if (currentVoucher != null)
        {
            // Kiểm tra lại điều kiện voucher
            if (subtotal >= (currentVoucher.MinAmount ?? 0))
            {
                voucherId = currentVoucher.VoucherId;
                if (currentVoucher.IsPercent)
                {
                    discount = subtotal * (currentVoucher.DiscountValue / 100);
                    if (currentVoucher.MaxDiscountAmount > 0 && discount > currentVoucher.MaxDiscountAmount)
                    {
                        discount = (decimal)currentVoucher.MaxDiscountAmount;
                    }
                }
                else
                {
                    discount = currentVoucher.DiscountValue;
                }
            }
        }

        decimal finalAmount = (subtotal + shippingFee) - discount;
        if (finalAmount < 0) finalAmount = 0;

        using (var transaction = db.Database.BeginTransaction())
        {
            try
            {
                // 2. Lưu vào bảng Orders
                var order = new Order
                {
                    // Nếu user đã đăng nhập, lấy UserId (giả sử có lưu trong Session hoặc User.Identity)
                    UserId = (int)Session["UserId"],
                    CustomerName = CustomerName,
                    Phone = Phone,
                    ShippingAddress = ShippingAddress,
                    MessageCard = MessageCard,
                    Status = "Chờ xác nhận",
                    VoucherId = voucherId,
                    TotalAmount = subtotal,
                    DiscountAmount = discount,
                    FinalAmount = finalAmount,
                    CreatedAt = DateTime.Now
                };

                db.Orders.Add(order);
                db.SaveChanges(); // Lưu để lấy OrderId

                // 3. Lưu vào bảng OrderDetail và 4. Cập nhật Products (Trừ kho)
                foreach (var item in cart)
                {
                    var orderDetail = new OrderDetail
                    {
                        OrderId = order.OrderId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice
                    };
                    db.OrderDetails.Add(orderDetail);

                    // Cập nhật kho (Bảng Products)
                    var product = db.Products.Find(item.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity -= item.Quantity;
                    }
                }

                // 5. Lưu vào bảng Payment
                var payment = new Payment
                {
                    OrderId = order.OrderId,
                    PaymentMethod = "COD", // Mặc định hoặc lấy từ form
                    Amount = finalAmount,
                    Status = "Pending",
                    CreatedAt = DateTime.Now
                };
                db.Payments.Add(payment);

                db.SaveChanges();
                transaction.Commit();

                // 6. Xóa giỏ hàng và Voucher sau khi mua thành công
                Session["Cart"] = null;
                Session["CurrentVoucher"] = null;

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                TempData["Error"] = "Lỗi thanh toán: " + ex.Message;
                return RedirectToAction("CheckOut");
            }
        }
    }

    public ActionResult Success()
    {
        return View();
    }
}