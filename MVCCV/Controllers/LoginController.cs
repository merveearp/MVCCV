using MVCCV.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCCV.Models.Entity;

using System.Web.Security;

namespace MVCCV.Controllers
{
    [AllowAnonymous]
    public class LoginController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(TblAdmin p)
        {
            DbCVEntities db = new DbCVEntities();
            var kullanici = db.TblAdmin.FirstOrDefault(x =>x.KullaniciAdi==p.KullaniciAdi && x.Sifre==p.Sifre);
            if(kullanici !=null)
            {
                FormsAuthentication.SetAuthCookie(kullanici.KullaniciAdi, false);
                Session["KullaniciAdi"] = kullanici.KullaniciAdi.ToString();
                return RedirectToAction("Index", "Hakkimda");
            }
            else
            {
                return RedirectToAction("Index", "Login");

            }
        }

        public ActionResult LogOut()
        {
            FormsAuthentication.SignOut();
            Session.Abandon();
            return RedirectToAction("Index","Login");

        }
    }
}