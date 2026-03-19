using Microsoft.AspNetCore.Mvc;

namespace LojaGame.Controllers
{
    public class ProdutoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Produto()
        {
            //ViewBag = Armazena dados
            ViewBag.NomeUsuario = "Henrique";
            ViewBag.EmailUsuario = "Henrimelo06@gmail.com";
            ViewBag.NivelAcesso = "Usuario";
            ViewBag.DataAcesso = DateTime.Now.ToLongDateString();
            return View();
        }
        public IActionResult ListarProduto()
        {
            return View();
        }
    }
}
