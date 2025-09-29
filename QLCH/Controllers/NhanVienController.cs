using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using QLCH.Areas.Admin;
using QLCH.Areas.Admin.Controllers;
using QLCH.Models;

namespace QLCH.Controllers
{
    public class NhanVienController : Controller
    {
        QL_BTSEntities db = new QL_BTSEntities();
        // GET: NhanVien
        public ActionResult DocBangNV()
        {
            //Cac cau lenh doc bang du lieu
            var kq = db.NHANVIENs.ToList();
            return View(kq);
        }

        [HttpGet]
        public ActionResult Delete(string id)
        {
            var kq = db.NHANVIENs.Find(id);
            return View(kq);
        }

        [HttpPost]
        public ActionResult Delete(FormCollection f)
        {
            string MaNV = f.Get("MaNV");
            var kq = db.NHANVIENs.Find(MaNV);

            //cau lenh xoa
            db.NHANVIENs.Remove(kq);

            //cap nhat csdl
            db.SaveChangesAsync();
            return RedirectToAction("DocBangNV");
        }

        [HttpGet]
        public ActionResult Add()
        {
            var model = new NHANVIEN();
            return View(model);
        }
        [HttpPost]
        public ActionResult Add(NHANVIEN model, HttpPostedFileBase fileAnh)
        {
            if (model.MaNV == null)
            {
                ModelState.AddModelError("", "Phải nhập đúng mã nhân viên (NV...)");
                return View(model);
            }
            if (fileAnh.ContentLength > 0)
            {
                string rootFolder = Server.MapPath("/Data/");
                string pathEmail = rootFolder + fileAnh.FileName;
                fileAnh.SaveAs(pathEmail);
            }
            db.NHANVIENs.Add(model);
            return RedirectToAction("DocBangKH");
        }

        [HttpGet]
        public ActionResult Edit(string id)
        {
            var kq = db.NHANVIENs.Find(id);
            return View(kq);
        }
        [HttpPost]
        public ActionResult Edit(NHANVIEN model)
        {
            //tìm ra đối tượng cần sửa
            var kq = db.NHANVIENs.SingleOrDefault(m => m.MaNV == model.MaNV);
            //cập nhật dữ liệu mới cho đối tượng cần sửa
            kq.HoTen = model.HoTen;
            kq.SDT = model.SDT;
            kq.NgLV = model.NgLV;

            db.SaveChanges();

            return RedirectToAction("DocBangNV");
        }
    }
}