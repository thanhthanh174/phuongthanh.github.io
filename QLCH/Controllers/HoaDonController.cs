using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using QLCH.Models;

namespace QLCH.Controllers
{
    public class HoaDonController : Controller
    {
        QL_BTSEntities db = new QL_BTSEntities();
        // GET: HoaDon
        public ActionResult DocBangHD()
        {
            var kq = db.HOADONs.ToList();
            return View(kq);
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var kq = db.HOADONs.Find(id);
            return View(kq);
        }

        [HttpPost]
        public ActionResult Delete(FormCollection f)
        {
            int SoHD = int.Parse(f.Get("SoHD"));
            var kq = db.HOADONs.Find(SoHD);

            //cau lenh xoa
            db.HOADONs.Remove(kq);

            //cap nhat csdl
            db.SaveChangesAsync();
            return RedirectToAction("DocBangHD");
        }

        [HttpGet]
        public ActionResult Add()
        {
            var model = new HOADON();
            ViewBag.MaKH = new SelectList(db.KHACHHANGs, "MaKH", "HoTen");
            ViewBag.MaNV = new SelectList(db.NHANVIENs, "MaNV", "HoTen");
            return View(model);
        }
        [HttpPost]
        public ActionResult Add(HOADON model, HttpPostedFileBase fileAnh)
        {
            if (model.SoHD == null)
            {
                ModelState.AddModelError("", "Thông tin bạn nhập chưa chính xác");
                ViewBag.MaKH = new SelectList(db.KHACHHANGs, "MaKH", "HoTen");
                ViewBag.MaNV = new SelectList(db.NHANVIENs, "MaNV", "HoTen");
                return View(model);
            }
            if (fileAnh.ContentLength > 0)
            {
                string rootFolder = Server.MapPath("/Data/");
                string pathEmail = rootFolder + fileAnh.FileName;
                fileAnh.SaveAs(pathEmail);
            }
            db.HOADONs.Add(model);
            return RedirectToAction("DocBangHD");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var kq = db.HOADONs.Find(id);
            if (kq == null)
            {
                return HttpNotFound();
            }
            ViewData["MaKH"] = new SelectList(db.KHACHHANGs.ToList(), "MaKH", "HoTen", kq.MaKH);
            ViewData["MaNV"] = new SelectList(db.NHANVIENs.ToList(), "MaNV", "HoTen", kq.MaKH);
            return View(kq);
        }
        [HttpPost]
        public ActionResult Edit(HOADON model)
        {
            //tìm ra đối tượng cần sửa
            var kq = db.HOADONs.SingleOrDefault(m => m.SoHD == model.SoHD);
            kq.NgHD = model.NgHD;
            kq.MaKH = model.MaKH;
            kq.MaNV = model.MaNV;
            kq.Tong = model.Tong;

            db.SaveChanges();

            return RedirectToAction("DocBangHD");
        }
    }
}