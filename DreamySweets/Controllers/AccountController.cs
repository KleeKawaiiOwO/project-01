using DreamySweets.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace DreamySweets.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account
        private DreamySweetsDBEntities db = new DreamySweetsDBEntities();
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        public string GetSHA256(string str)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(str));
                var builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("X2"));
                }
                return builder.ToString();
            }
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            string hashedInput = GetSHA256(password);

            var user = db.AppUsers.FirstOrDefault(u => u.Username == username
                                                   && u.PasswordHash == hashedInput);

            if (user != null)
            {
                Session["UserID"] = user.UserID;
                Session["FullName"] = user.FullName;
                Session["RoleID"] = user.RoleID;
                TempData["LoginStatus"] = "success";

                if (Request.UrlReferrer != null)
                {
                    return Redirect(Request.UrlReferrer.ToString());
                }
                return RedirectToAction("Index", "Home");
            }

            TempData["LoginStatus"] = "error";
            if (Request.UrlReferrer != null)
            {
                return Redirect(Request.UrlReferrer.ToString());
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(AppUser user, string ConfirmPassword, HttpPostedFileBase AvatarFile)
        {
            if (user.PasswordHash != ConfirmPassword)
            {
                TempData["RegisterError"] = "Mật khẩu xác nhận không khớp nhen! 🥺";
                return Redirect(Request.UrlReferrer.ToString());
            }

            var check = db.AppUsers.FirstOrDefault(s => s.Username == user.Username);
            if (check == null)
            {
                if (AvatarFile != null && AvatarFile.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(AvatarFile.FileName);
                    string path = Path.Combine(Server.MapPath("~/Content/assets/img/"), fileName);
                    AvatarFile.SaveAs(path);
                    user.Avatar = fileName;
                }

                user.IsActive = true;
                user.RoleID = 2;
                user.CreatedAt = DateTime.Now;
                user.PasswordHash = GetSHA256(user.PasswordHash);

                db.AppUsers.Add(user);
                db.SaveChanges();

                TempData["RegisterSuccess"] = "Chào mừng thành viên mới! Đăng nhập thôi nào 🌸";
                return RedirectToAction("Index", "Home");
            }

            TempData["RegisterError"] = "Tên này có người dùng rồi, Hân chọn tên khác nhé! 🍰";
            return Redirect(Request.UrlReferrer.ToString());
        }
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}