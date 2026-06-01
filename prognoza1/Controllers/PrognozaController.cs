using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using prognoza1.Models;

namespace prognoza1.Controllers
{
    public class PrognozaController : Controller
    {
        // GET: PrognozaController
        /* public ActionResult Index()
         {
             List<prognoza> prognoze = prognozaRepository.UcitajPrognoze();
             ViewBag.mesta = new SelectList(prognoze, "NazivMesta", "NazivMesta");

             return View();
         }
         [HttpPost]
         public ActionResult Index(string Mesto)
         {

             List<prognoza> prognoze = prognozaRepository.UcitajPrognoze();
             ViewBag.mesta = new SelectList(prognoze, "NazivMesta", "NazivMesta");
             prognoza izabranaPrognoza=prognoze.FirstOrDefault(p=>p.NazivMesta==Mesto);
             return View(izabranaPrognoza);
         }*/
        public ActionResult Index()
        {
            List<prognoza> prognoze = prognozaRepository.UcitajPrognoze();

            ViewBag.mesta = new SelectList(prognoze, "NazivMesta", "NazivMesta");

            return View();
        }

        [HttpPost]
        public ActionResult Index(string Mesto)
        {
            List<prognoza> prognoze = prognozaRepository.UcitajPrognoze();

            // 🔴 OVO OBAVEZNO MORA OPET
            ViewBag.mesta = new SelectList(prognoze, "NazivMesta", "NazivMesta");

            prognoza izabranaPrognoza =
                prognoze.FirstOrDefault(p => p.NazivMesta == Mesto);

            return View(izabranaPrognoza);
        }

        public ActionResult Max()
        {
            List<prognoza>prognoze=prognozaRepository.UcitajPrognoze();
            return View(prognoze);

        }
























        // GET: HomeController1/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: HomeController1/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: HomeController1/Create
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

        // GET: HomeController1/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: HomeController1/Edit/5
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

        // GET: HomeController1/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: HomeController1/Delete/5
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
