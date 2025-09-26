using System.Linq;
using System.Web.Mvc;
using HR.Models;   

namespace HR.Controllers
{
    public class AccountController : Controller
    {
        private dbERPEntities db = new dbERPEntities();   

        // GET: Account/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            var checkUser = db.Logins.FirstOrDefault(u => u.Email == email && u.Password == password);

            if (checkUser != null)
            {
                Session["UserEmail"] = checkUser.Email;
                return RedirectToAction("Index", "Home");  
            }
            else
            {
                ViewBag.Error = "Invalid Email or Password";
                return View();
            }
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
