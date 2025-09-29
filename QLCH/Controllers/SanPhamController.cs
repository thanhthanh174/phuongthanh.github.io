using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QLCH.Models;

namespace QLCH.Controllers
{
    public class SanPhamController : Controller
    {
        QL_BTSEntities db = new QL_BTSEntities();
        // GET: SanPham
        public ActionResult DocBangSP()
        {
            var kq = db.SANPHAMs.ToList();
            return View(kq);
        }

        [HttpGet]
        public ActionResult Delete(string id)
        {
            var kq = db.SANPHAMs.Find(id);
            return View(kq);
        }

        [HttpPost]
        public ActionResult Delete(FormCollection f)
        {
            string MaSP = f.Get("MaSP");
            var kq = db.SANPHAMs.Find(MaSP);

            //cau lenh xoa
            db.SANPHAMs.Remove(kq);

            //cap nhat csdl
            db.SaveChangesAsync();
            return RedirectToAction("DocBangSP");
        }

        [HttpGet]
        public ActionResult Add()
        {
            var model = new SANPHAM();
            return View(model);
        }
        [HttpPost]
        public ActionResult Add(SANPHAM model, HttpPostedFileBase fileAnh)
        {
            if (model.MaSP == null)
            {
                ModelState.AddModelError("", "Phải nhập đúng mã sản phẩm (SP...)");
                return View(model);
            }
            if (fileAnh.ContentLength > 0)
            {
                string rootFolder = Server.MapPath("/Data/");
                string pathEmail = rootFolder + fileAnh.FileName;
                fileAnh.SaveAs(pathEmail);
            }
            db.SANPHAMs.Add(model);
            return RedirectToAction("DocBangSP");
        }

        [HttpGet]
        public ActionResult Edit(string id)
        {
            var kq = db.SANPHAMs.Find(id);
            return View(kq);
        }
        [HttpPost]
        public ActionResult Edit(SANPHAM model)
        {
            //tìm ra đối tượng cần sửa
            var kq = db.SANPHAMs.SingleOrDefault(m => m.MaSP == model.MaSP);
            //cập nhật dữ liệu mới cho đối tượng cần sửa
            kq.TenSP = model.TenSP;
            kq.DVT = model.DVT;
            kq.Gia = model.Gia;

            db.SaveChanges();

            return RedirectToAction("DocBangSP");
        }
    }
}