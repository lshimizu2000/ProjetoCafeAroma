using Microsoft.AspNetCore.Mvc;
using ProjetoCafeAroma.Models;

namespace ProjetoCafeAroma.Controllers
{
    public class ProdutosController : Controller
    {
        //Controla as páginas relacionadas ao cardápio
        //Abre a página com todos os produtos
        public IActionResult Index()
        {
            //Chama o método que cria os produtos
            List<Produto> produtos = CriarProdutos();
            //envia a lista para views/produtos/index.cshtml
            return View(produtos);
        }
        //Abre a página de detalhes de um produto
        public IActionResult Detalhes(int id)
        {
            //obtém todos os produtos
            List<Produto> produtos = CriarProdutos();

            //Procura o produto que possui o ID recebido
            Produto? produtoEncontrado=produtos.FirstOrDefault(
                produto=>produto.Id == id);

            //se não encontrar, retorna erro 404
            if (produtoEncontrado == null)
            {
                return NotFound();
            }
            //envia somente o produto encontrado para a view
            return View(produtoEncontrado);

        }
        //método privado responsável por criar o cardápio
        private List<Produto> CriarProdutos()
        {
            return new List<Produto>
            {
                new Produto
                {
                    Id = 1,
                    Nome = "Capuccino Cremoso",
                    Descricao = "Café espresso, leite vaporizado e espuma cremosa.",
                    Categoria = "Cafés",
                    Preco = 14.90m,
                    Imagem = "capuccino.png",
                },
                new Produto
                {
                    Id = 2,
                    Nome = "Café Espresso",
                    Descricao = "Café intenso, aromático e preparado na hora.",
                    Categoria = "Cafés",
                    Preco = 8.50m,
                    Imagem = "espresso.png",
                    Disponivel = true,
                },
                new Produto
                {
                    Id = 3,
                    Nome = "Chocolate Quente",
                    Descricao = "Chocolate cremoso preparado com leite.",
                    Categoria = "Bebidas",
                    Preco = 15.90m,
                    Imagem = "chocolate.png",
                    Disponivel = true
                },
                new Produto
                {
                    Id = 4,
                    Nome = "Pão de queijo",
                    Descricao = "Porção de pães de quejo assados na hora.",
                    Categoria = "Salgados",
                    Preco = 11.90m,
                    Imagem = "paoqueijo.png",
                    Disponivel = true
                },
                new Produto
                {
                    Id = 5,
                    Nome = "Croissant",
                    Descricao = "Croissant amanteigado, leve e crocante.",
                    Categoria = "Salgados",
                    Preco = 13.90m,
                    Imagem = "croissant.png",
                    Disponivel = false
                },
            };
        }
    }
}
