using MVCCV.Models.Entity;
using MVCCV.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCCV.Controllers
{
    
    public class YetenekController : Controller
    {
        YetenekRepository repo = new YetenekRepository();
        // GET: Yetenek
        public ActionResult Index()
        {
            var yetenek = repo.List();
            return View(yetenek);
        }


        [HttpGet]
        public ActionResult YetenekEkle()
        {
            return View();
        }

        [HttpPost]
        public ActionResult YetenekEkle(TblYeteneklerim p)
        {
            repo.TAdd(p);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult YetenekGetir(int id)
        {
            TblYeteneklerim t = repo.Find(X => X.Id == id);
            return View(t);
        }

        [HttpPost]
        public ActionResult YetenekGetir(TblYeteneklerim p)
        {
            TblYeteneklerim t = repo.Find(X => X.Id == p.Id);
            t.Yetenek = p.Yetenek;
            t.Oran = p.Oran;
          
            repo.Update(t);
            return RedirectToAction("Index");
        }

        public ActionResult YetenekSil(int id)
        {
            TblYeteneklerim t = repo.Find(X => X.Id == id);
            repo.TDelete(t);
            return RedirectToAction("Index");
        }
    }
}