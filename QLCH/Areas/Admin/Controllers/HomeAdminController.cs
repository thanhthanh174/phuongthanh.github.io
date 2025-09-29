using QLCH.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace QLCH.Areas.Admin.Controllers
{
    public class HomeAdminController : Controller
    {
        // GET: Admin/HomeAdmin
        public ActionResult Index()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("DangNhap");
            }
            else
            {
                return View();
            }
        }

        public ActionResult DangNhap()
        {
            return View();
        }

        public ActionResult NVien()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("DangNhap");
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult DangNhap(String user, String password)
        {
            //check code
            if (user.ToLower() == "admin" && password == "987123")
            {
                Session["username"] = user;
                ViewBag.user = user;
                return RedirectToAction("Index");
            }
            else if (user.ToLower() == "nhanvien4" && password == "123456")
            {
                Session["username"] = user;
                ViewBag.user = user;
                return RedirectToAction("NVien");
            }    
            else
            {
                TempData["error"] = "Tài khoản đăng nhập không đúng";
                return View();
            }
        }

        public ActionResult DangXuat()
        {
            // xóa session
            Session.Remove("username");
            FormsAuthentication.SignOut();
            return RedirectToAction("DangNhap");
        }
    }
}