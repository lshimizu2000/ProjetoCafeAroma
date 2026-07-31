using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProjetoCafeAroma.Models;

namespace ProjetoCafeAroma.Controllers
{
    public class HomeController : Controller
    {
              
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Sobre()
        {
            return View();
        }

        public IActionResult Contato()
        {
            //Cria um objeto com as inf´s da cafeteria
            InformacaoContato contato = new InformacaoContato
            {
                Endereco = "Rua dos Aromas,150 - Centro",
                Telefone = "(011) 4000-2026",
                Email = "contato@cafearoma.com.br",
                HorarioFuncionamento = "Segunda a sábado, das 8h às 20h"
            };
            //envia o objeto para a View Contato.cshtml
            return View(contato);
        }
    }
}
