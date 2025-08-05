using MVCCV.Models.Entity;
using MVCCV.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCCV.Controllers
{
    public class EgitimController : Controller
    {
        EgitimRepository repo = new EgitimRepository();
        public ActionResult Index()
        {
            var egitim = repo.List();
            return View(egitim);
        }

        [HttpGet]
        public ActionResult EgitimGetir(int id)
        {
            TblEgitimlerim t = repo.Find(X => X.ID == id);
            return View(t);
        }

        [HttpPost]
        public ActionResult EgitimGetir(TblEgitimlerim p)
        {
            TblEgitimlerim t = repo.Find(X => X.ID == p.ID);
            t.Baslik = p.Baslik;
            t.AltBaslik1 = p.AltBaslik1;
            t.AltBaslik2 = p.AltBaslik2;
            t.GNO = p.GNO;
            t.Tarih = p.Tarih;

            repo.Update(t);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult EgitimEkle()
        {
            return View();
        }

        [HttpPost]
        public ActionResult EgitimEkle(TblEgitimlerim p)
        {
            if(!ModelState.IsValid)
            {
                return View("EgitimEkle");
            }
            repo.TAdd(p);
            return RedirectToAction("Index");
        }

        public ActionResult EgitimSil(int id)
        {
            TblEgitimlerim t = repo.Find(X => X.ID == id);
            repo.TDelete(t);
            return RedirectToAction("Index");

        }
    }
    }
