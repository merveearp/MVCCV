using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCCV.Models.Entity;
using MVCCV.Repositories;

namespace MVCCV.Controllers
{
    public class SosyalMedyaController : Controller
    {
        GenericRepository<TblSosyalMedya> repo = new GenericRepository<TblSosyalMedya> ();
        public ActionResult Index()
        {
            var medya = repo.List();
            return View(medya);
        }


        [HttpGet]
        public ActionResult Ekle()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Ekle(TblSosyalMedya p)
        {
            repo.TAdd(p);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Düzenle(int id)
        {
            TblSosyalMedya t = repo.Find(x => x.ID==id);
            return View(t);
        }

        [HttpPost]
        public ActionResult Düzenle(TblSosyalMedya p)
        {
            TblSosyalMedya t = repo.Find(x => x.ID==p.ID);
            t.Ad=p.Ad;
            t.Link=p.Link;
            t.Icon=p.Icon;
            t.Durum = p.Durum;
            
            repo.Update(t);
            return RedirectToAction("Index");
        }

        public ActionResult Sil(int id)
        {
            TblSosyalMedya t = repo.Find(x => x.ID == id);
            t.Durum = false;
            repo.Update(t);
            return RedirectToAction("Index");

        }

    }
}