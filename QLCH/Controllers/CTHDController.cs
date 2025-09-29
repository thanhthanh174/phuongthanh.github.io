using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using QLCH.Models;

namespace QLCH.Controllers
{
    public class CTHDController : Controller
    {
        QL_BTSEntities db = new QL_BTSEntities();
        // GET: CTHD
        public ActionResult DocBangCTHD()
        {
            var kq = db.CTHDs.ToList();
            return View(kq);
        }

        [HttpGet]
        public ActionResult Delete(int id, string MaSP)
        {
            var kq = db.CTHDs.Find(id, MaSP);
            return View(kq);
        }

        [HttpPost]
        public ActionResult Delete(FormCollection f)
        {
            int SoHD = int.Parse(f.Get("SoHD"));
            string MaSP = f.Get("MaSP");
            var kq = db.CTHDs.Find(SoHD, MaSP);

            //cau lenh xoa
            db.CTHDs.Remove(kq);

            //cap nhat csdl
            db.SaveChangesAsync();
            return RedirectToAction("DocBangCTHD");
        }

        [HttpGet]
        public ActionResult Add()
        {
            var model = new CTHD();
            var dsHoaDon = db.HOADONs.Select(h => new SelectListItem
            {
                Value = h.SoHD.ToString(),
                Text = "Hóa đơn số " + h.SoHD
            }).ToList();
            // Truyền vào ViewData
            ViewData["SoHD"] = dsHoaDon;
            ViewBag.MaSP = new SelectList(db.SANPHAMs, "MaSP", "TenSP");
            return View(model);
        }
        [HttpPost]
        public ActionResult Add(CTHD model, HttpPostedFileBase fileAnh)
        {
            if (model.SoHD == null && model.MaSP == null)
            {
                ModelState.AddModelError("", "Thông tin bạn nhập chưa chính xác");
                ViewBag.MaSP = new SelectList(db.SANPHAMs, "MaSP", "TenSP");
                return View(model);
            }
            if (fileAnh.ContentLength > 0)
            {
                string rootFolder = Server.MapPath("/Data/");
                string pathEmail = rootFolder + fileAnh.FileName;
                fileAnh.SaveAs(pathEmail);
            }
            db.CTHDs.Add(model);
            return RedirectToAction("DocBangCTHD");
        }

        [HttpGet]
        public ActionResult Edit(int id, string MaSP)
        {
            if (id < 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var kq = db.CTHDs.Find(id, MaSP);
            if (kq == null)
            {
                return HttpNotFound();
            }
            var dsHoaDon = db.HOADONs.Select(h => new SelectListItem
            {
                Value = h.SoHD.ToString(),
                Text = "Hóa đơn số " + h.SoHD
            }).ToList();
            // Truyền vào ViewData
            ViewData["SoHD"] = dsHoaDon;
            ViewData["MaSP"] = new SelectList(db.SANPHAMs.ToList(), "MaSP", "TenSP", kq.MaSP);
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