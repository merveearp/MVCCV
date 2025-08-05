using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCCV.Models.Entity;
using MVCCV.Repositories;


namespace MVCCV.Controllers
{
    public class HakkimdaController : Controller
    {
        HakkimdaRepository repo = new HakkimdaRepository();


        [HttpGet]
        public ActionResult Index()
        {
            var hakkimda = repo.List().FirstOrDefault();
            return View(hakkimda);
        }

        [HttpPost]
        public ActionResult Index(TblHakkimda p)
        {
            var t = repo.Find(x => x.ID == 1);
            t.Ad = p.Ad;
            t.Soyad = p.Soyad;
            t.Adres = p.Adres;
            t.Mail = p.Mail;
            t.Telefon = p.Telefon;
            t.Aciklama=p.Aciklama;
            t.Resim=p.Resim;
            repo.Update(t);
            return RedirectToAction("Index");
        }
    }
}