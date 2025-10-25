using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Web;
using System.Web.Mvc;
using BTOL.Models;

namespace BTOL.Controllers
{
    public class HomeController : Controller
    {
        employee data = new employee();
        public ActionResult DSNV()
        {
            List<tbl_Employee> dsnv = data.tbl_Employee.ToList();
            return View(dsnv);
        }
        [HttpGet]
        public ActionResult ThemNV()
        {
            ViewBag.Gender = new SelectList(new List<string> { "Nam", "Nữ" });
            ViewBag.DepID = new SelectList(data.tbl_Department.ToList().OrderBy(n => n.Name), "DepID", "Name");
            return View();
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult ThemNV(tbl_Employee nv, HttpPostedFileBase fileUpload)
        {
            ViewBag.Gender = new SelectList(new List<string> { "Nam", "Nữ" });
            ViewBag.DepID = new SelectList(data.tbl_Department.ToList().OrderBy(n => n.Name), "DepID", "Name");
            if (fileUpload == null)
            {
                ViewBag.Thongbao = "Vui lòng chọn ảnh!";
                return View();
            }
            if (ModelState.IsValid)
            {
                var filename = Path.GetFileName(fileUpload.FileName);
                var path = Path.Combine(Server.MapPath("~/Content/images"), filename);
                if (System.IO.File.Exists(path))
                {
                    ViewBag.Thongbao = " Ảnh đã tồn tại!";
                }
                else
                {
                    fileUpload.SaveAs(path);
                }
                nv.Image = filename;
                data.tbl_Employee.Add(nv);
                data.SaveChanges();
            }
            return RedirectToAction("DSNV");
        }
        [HttpGet]
        public ActionResult SuaTTNV(int id)
        {
            tbl_Employee nv = data.tbl_Employee.SingleOrDefault(n => n.Id == id);
            if (nv == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            ViewBag.Gender = new SelectList(new List<string> { "Nam", "Nữ" });
            ViewBag.DepID = new SelectList(data.tbl_Department.ToList().OrderBy(n => n.Name), "DepID", "Name");
            return View(nv);
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SuaTTNV(tbl_Employee nv, HttpPostedFileBase fileUpload)
        {
            ViewBag.Gender = new SelectList(new List<string> { "Nam", "Nữ" });
            ViewBag.DepID = new SelectList(data.tbl_Department.ToList().OrderBy(n => n.Name), "DepID", "Name");
            var e = data.tbl_Employee.SingleOrDefault(n => n.Id == nv.Id);
            if (e == null) return HttpNotFound();

            if (ModelState.IsValid)
            {
                e.Name = nv.Name;
                e.Gender = nv.Gender;
                e.City = nv.City;
                e.DepID = nv.DepID;

                if (fileUpload != null && fileUpload.ContentLength > 0)
                {
                    var filename = Path.GetFileName(fileUpload.FileName);
                    var path = Path.Combine(Server.MapPath("~/Content/images"), filename);

                    fileUpload.SaveAs(path);

                    e.Image = filename;
                }

                data.SaveChanges();
                return RedirectToAction("DSNV");
            }
            return RedirectToAction("DSNV");
        }
        public ActionResult ChiTietNV(int id)
        {
            tbl_Employee nv = data.tbl_Employee.SingleOrDefault(n => n.Id == id);
            ViewBag.MASACH = nv.Id;
            if (nv == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            return View(nv);
        }
        [HttpGet]
        public ActionResult XoaNV(int id)
        {
            tbl_Employee nv = data.tbl_Employee.SingleOrDefault(n => n.Id == id);
            ViewBag.MASACH = nv.Id;
            if (nv == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            return View(nv);
        }
        [HttpPost, ActionName("XoaNV")]
        public ActionResult XacNhanXoa(int id)
        {
            tbl_Employee sach = data.tbl_Employee.SingleOrDefault(n => n.Id == id);
            ViewBag.MASACH = sach.Id;
            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            data.tbl_Employee.Remove(sach);
            data.SaveChanges();
            return RedirectToAction("DSNV");
        }
        public ActionResult DS_NVPB()
        {
            var dsnv = data.tbl_Employee.Include("tbl_Department").ToList();
            return View(dsnv);
        }
        public PartialViewResult SidebarPhongBan()
        {
            var dsPB = data.tbl_Department.ToList();
            return PartialView(dsPB);
        }
        public ActionResult DSNVTheoPB(int id)
        {
            var dsNV = data.tbl_Employee.Where(n => n.DepID == id).ToList();
            var pb = data.tbl_Department.SingleOrDefault(p => p.DepID == id);
            ViewBag.PhongBan = pb != null ? pb.Name : "Không xác định";
            return View("DSNV", dsNV);
        }

    }
}