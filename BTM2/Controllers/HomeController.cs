using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using BTM02.Models;

namespace BTM02.Controllers
{
    public class HomeController : Controller
    {
        BookStore data = new BookStore();
        public ActionResult DMSach()
        {
                List<SACH> dsSach = data.SACHes.ToList();
                return View(dsSach);
        }
        [HttpGet]
        public ActionResult ThemMoi()
        {
            ViewBag.MACD = new SelectList(data.CHUDEs.ToList().OrderBy(n=>n.TENCHUDE), "MACD", "TENCHUDE");
            ViewBag.MANXB = new SelectList(data.NHAXUATBANs.ToList().OrderBy(n => n.TENNXH), "MANXB", "TENNXH");
            return View();
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult ThemMoi(SACH sach, HttpPostedFileBase fileUpload)
        {
            ViewBag.MACD = new SelectList(data.CHUDEs.ToList().OrderBy(n => n.TENCHUDE), "MACD", "TENCHUDE");
            ViewBag.MANXB = new SelectList(data.NHAXUATBANs.ToList().OrderBy(n => n.TENNXH), "MANXB", "TENNXH");
            if(fileUpload == null)
            {
                ViewBag.Thongbao = "Vui lòng chọn ảnh bìa!";
                return View();
            }
            if (ModelState.IsValid)
            {
                var filename=Path.GetFileName(fileUpload.FileName);
                var path = Path.Combine(Server.MapPath("~/Content/images"), filename);
                if (System.IO.File.Exists(path))
                {
                    ViewBag.Thongbao = " Ảnh đã tồn tại!";
                }
                else
                {
                    fileUpload.SaveAs(path);
                }
                sach.ANHBIA=filename;
                data.SACHes.Add(sach);
                data.SaveChanges();
            }
            return RedirectToAction("DMSach");
        }
        public ActionResult ChiTietSach(int id)
        {
            var sach = data.SACHes.Include(s => s.CHUDE).Include(s => s.NHAXUATBAN).SingleOrDefault(s => s.MASACH == id);

            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }

            return View(sach);
        }
        [HttpGet]
        public ActionResult XoaSach(int id)
        {
            SACH sach = data.SACHes.SingleOrDefault(n=>n.MASACH == id);
            ViewBag.MASACH=sach.MASACH;
            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            return View(sach);
        }
        [HttpPost,ActionName("XoaSach")]
        public ActionResult XacNhanXoa(int id)
        {
            SACH sach = data.SACHes.SingleOrDefault(n => n.MASACH == id);
            ViewBag.MASACH = sach.MASACH;
            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            data.SACHes.Remove(sach);
            data.SaveChanges();
            return RedirectToAction("DMSach");
        }
        [HttpGet]
        public ActionResult SuaSach(int id)
        {
            SACH sach = data.SACHes.SingleOrDefault(n => n.MASACH == id);
            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            ViewBag.MACD = new SelectList(data.CHUDEs.ToList().OrderBy(n => n.TENCHUDE), "MACD", "TENCHUDE");
            ViewBag.MANXB = new SelectList(data.NHAXUATBANs.ToList().OrderBy(n => n.TENNXH), "MANXB", "TENNXH");
            return View(sach);
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SuaSach(SACH sach, HttpPostedFileBase fileUpload)
        {
            ViewBag.MACD = new SelectList(data.CHUDEs.ToList().OrderBy(n => n.TENCHUDE), "MACD", "TENCHUDE");
            ViewBag.MANXB = new SelectList(data.NHAXUATBANs.ToList().OrderBy(n => n.TENNXH), "MANXB", "TENNXH");
            var s = data.SACHes.SingleOrDefault(n => n.MASACH == sach.MASACH);
            if (s == null) return HttpNotFound();

            if (ModelState.IsValid)
            {
                s.TENSACH = sach.TENSACH;
                s.GIABAN = sach.GIABAN;
                s.MOTA = sach.MOTA;
                s.MACD = sach.MACD;
                s.MANXB = sach.MANXB;
                s.NGAYCAPNHAT = sach.NGAYCAPNHAT;
                s.SOLUONGBAN = sach.SOLUONGBAN;

                if (fileUpload != null && fileUpload.ContentLength > 0)
                {
                    var filename = Path.GetFileName(fileUpload.FileName);
                    var path = Path.Combine(Server.MapPath("~/Content/images"), filename);

                    fileUpload.SaveAs(path);

                    s.ANHBIA = filename;
                }

                data.SaveChanges();
                return RedirectToAction("DMSach");
            }
            return RedirectToAction("DMSach");
        }

    }
}