using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCCV.Models.Entity;
using MVCCV.Repositories;

namespace MVCCV.Controllers
{
    public class HobiController : Controller
    {
        HobiRepository repo = new HobiRepository();

        [HttpGet]
        public ActionResult Index()
        {
            var hobiler = repo.List();
            return View(hobiler);
        }


        [HttpGet]
        public ActionResult HobiDüzenle(int id)
        {
            var hobiler = repo.Find(x => x.ID == id);
            return View(hobiler);
        }

        [HttpPost]
        public ActionResult HobiDüzenle(TblHobilerim p)
        {
            TblHobilerim t = repo.Find(x => x.ID == p.ID);
            t.Aciklama1 = p.Aciklama1;
            t.Aciklama2 = p.Aciklama2;
            repo.Update(t);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult HobiEkle()
        {
            return View();
        }


        [HttpPost]
        public ActionResult HobiEkle(TblHobilerim p)
        {
            repo.TAdd(p);
            return RedirectToAction("Index");
        }

        public ActionResult HobiSil(TblHobilerim p)
        {
            TblHobilerim s = repo.Find(x => x.ID == p.ID);
            repo.TDelete(s);
            return RedirectToAction("Index");
        }
    }
}