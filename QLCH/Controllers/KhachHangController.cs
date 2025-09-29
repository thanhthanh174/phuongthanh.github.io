using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using QLCH.Models;

namespace QLCH.Controllers
{
    public class KhachHangController : Controller
    {
        QL_BTSEntities db = new QL_BTSEntities();
        // GET: KhachHang
        public ActionResult DocBangKH()
        {
            //Cac cau lenh doc bang du lieu 
            var kq = db.KHACHHANGs.ToList();
            return View(kq);
        }


        [HttpGet]
        public ActionResult Delete(string id)
        {
            var kq = db.KHACHHANGs.Find(id);
            return View(kq);
        }
        [HttpPost]
        public ActionResult Delete(FormCollection f)
        {
            string MaKH = f.Get("MaKH");
            var kq = db.KHACHHANGs.Find(MaKH);

            //cau lenh xoa
            db.KHACHHANGs.Remove(kq);

            //cap nhat csdl
            db.SaveChangesAsync();
            return RedirectToAction("DocBangKH");
        }


        // GET: KhachHang/Add
        [HttpGet]
        public ActionResult Add()
        {
            var model = new KHACHHANG();
            return View(model);
        }
        [HttpPost]
        public ActionResult Add(KHACHHANG model, HttpPostedFileBase fileAnh)
        {
            if (model.MaKH == null)
            {
                ModelState.AddModelError("", "Phải nhập đúng mã khách hàng (KH...)");
                return View(model);
            }
            if (fileAnh.ContentLength > 0)
            {
                string rootFolder = Server.MapPath("/Data/");
                string pathEmail = rootFolder + fileAnh.FileName;
                fileAnh.SaveAs(pathEmail);
            }
            db.KHACHHANGs.Add(model);
            return RedirectToAction("DocBangKH");
        }

        [HttpGet]
        public ActionResult Edit(string id)
        {
            var kq = db.KHACHHANGs.Find(id);
            return View(kq);
        }
        [HttpPost]
        public ActionResult Edit(KHACHHANG model)
        {
            //tìm ra đối tượng cần sửa
            var kq = db.KHACHHANGs.SingleOrDefault(m => m.MaKH == model.MaKH);
            //cập nhật dữ liệu mới cho đối tượng cần sửa
            kq.HoTen = model.HoTen;
            kq.DiaChi = model.DiaChi;   
            kq.SDT = model.SDT;
            kq.NgSinh = model.NgSinh;
            kq.NgDH = model.NgDH;
            kq.DSO = model.DSO;

            db.SaveChanges();

            return RedirectToAction("DocBangKH");
        }
    }
}