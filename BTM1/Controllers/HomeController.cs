using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BTM1.Models;
using System.Data.Entity;

namespace BTM1.Controllers
{
    public class HomeController : Controller
    {
        BookStore data=new BookStore();
        public ActionResult Index()
        {
            List<THELOAITIN> ds=data.THELOAITINs.ToList();
            return View(ds);
        }
        public ActionResult ThemMoi()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ThemMoi(THELOAITIN ltin)
        {
            data.THELOAITINs.Add(ltin);
            data.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public ActionResult Edit(int id)
        {
            var EB_tin = data.THELOAITINs.First(m => m.IDLOAI == id);
            return View(EB_tin);
        }
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            var Ltin=data.THELOAITINs.First(m => m.IDLOAI == id);
            var E_Loaitin = collection["TENTHELOAI"];
            Ltin.IDLOAI = id;
            UpdateModel(Ltin);
            data.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Details(int id)
        {
            var Details_tin = data.THELOAITINs.Where(m => m.IDLOAI == id).First();
            return View(Details_tin);
        }
        public ActionResult Delete(int id)
        {
            var D_tin = data.THELOAITINs.First(m => m.IDLOAI == id);
            return View(D_tin);
        }
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            var D_tin = data.THELOAITINs.Where(m => m.IDLOAI == id).First();
            data.THELOAITINs.Remove(D_tin);
            data.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}