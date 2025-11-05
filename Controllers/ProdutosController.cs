using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaMercado.Data;
using SistemaMercado.Models;

namespace SistemaMercado.Controllers
{
    public class ProdutosController : Controller
    {
        private readonly AppDbContext _context;

        public ProdutosController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var produtos = _context.Produtos.ToList();
            return View(produtos);
        }

        public IActionResult Create()
        {
            ViewBag.Categorias = new SelectList(_context.Categorias, "Id", "Name");
            ViewBag.Fornecedores = new SelectList(_context.Fornecedores, "Id", "Name");
            return View();
        }
        [HttpPost]
        public IActionResult Create(Produto produto)
        {
            if (ModelState.IsValid)
            {
                _context.Produtos.Add(produto);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Categorias = new SelectList(_context.Categorias, "Id", "Name");
            ViewBag.Fornecedores = new SelectList(_context.Fornecedores, "Id", "Name");
            return View(produto);
        }

        public IActionResult Delete()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            Produto prod = _context.Produtos.Find(id);
            _context.Produtos.Remove(prod);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            ViewBag.Categorias = new SelectList(_context.Categorias, "Id", "Name");
            ViewBag.Fornecedores = new SelectList(_context.Fornecedores, "Id", "Name");
            Produto prod = _context.Produtos.Find(id);
            return View(prod);
        }
        [HttpPost]
        public IActionResult Edit(Produto prod)
        {
            if (ModelState.IsValid)
            {

                _context.Produtos.Update(prod);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Categorias = new SelectList(_context.Categorias, "Id", "Name");
            ViewBag.Fornecedores = new SelectList(_context.Fornecedores, "Id", "Name");
            return View(prod);
        }
    }
}
