using Microsoft.AspNetCore.Mvc;
using SistemaMercado.Data;
using SistemaMercado.Models;

namespace SistemaMercado.Controllers
{
    public class FornecedoresController : Controller
    {
        private readonly AppDbContext _context;
        public FornecedoresController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var fornecedores = _context.Fornecedores.ToList();
            return View(fornecedores);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Fornecedor fornecedor)
        {
            if (ModelState.IsValid)
            {
                _context.Fornecedores.Add(fornecedor);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(fornecedor);
        }

        public IActionResult Delete()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            Fornecedor forn = _context.Fornecedores.Find(id);
            _context.Fornecedores.Remove(forn);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            Fornecedor forn = _context.Fornecedores.Find(id);
            return View(forn);
        }
        [HttpPost]
        public IActionResult Edit(Fornecedor forn)
        {
            if (ModelState.IsValid)
            {
                _context.Fornecedores.Update(forn);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(forn);
        }
    }
}
