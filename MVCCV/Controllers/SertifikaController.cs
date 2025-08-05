using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCCV.Models.Entity;
using MVCCV.Repositories;

namespace MVCCV.Controllers
{
    public class SertifikaController : Controller
    {
        SertifikaRepository repo = new SertifikaRepository();
        // GET: Sertifika
        public ActionResult Index()
        {
            var sertifika = repo.List();
            return View(sertifika);
        }

        [HttpGet]
        public ActionResult SertifikaDüzenle(int id)
        {
            var sertifika = repo.Find(x => x.ID == id);
            return View(sertifika);
        }
        [HttpPost]
        public ActionResult SertifikaDüzenle(TblSertifikalarim P)
        {
             TblSertifikalarim s= repo.Find(x => x.ID == P.ID);
            s.Baslik = P.Baslik;
            s.Aciklama = P.Aciklama;

            repo.Update(s);
            return RedirectToAction("Index");

        }

        [HttpGet]
        public ActionResult SertifikaEkle()
        {
            return View();
        }

        [HttpPost]
        public ActionResult SertifikaEkle(TblSertifikalarim p)
        {
            repo.TAdd(p);
            return RedirectToAction("Index");
        }

        public ActionResult SertifikaSil(TblSertifikalarim p)
        {
            TblSertifikalarim s = repo.Find(x => x.ID==p.ID);
            repo.TDelete(s);
            return RedirectToAction("Index");
        }

    }
}