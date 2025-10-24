using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    public class FormsController : Controller
    {
        public ActionResult Basic()
        {
            return View();
        }
        public ActionResult UIBase()
        {
            return View();
        }

        public ActionResult Tables()
        {
            return View();
        }

        // GET: FormsController1
        public ActionResult Index()
        {
            return View();
        }

        // GET: FormsController1/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: FormsController1/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: FormsController1/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: FormsController1/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: FormsController1/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: FormsController1/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: FormsController1/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
