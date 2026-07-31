namespace ProjetoCafeAroma.Models
{
    public class Produto
    {
        //A classe produto representa um item vendido pela cafeteria.

        public int Id { get; set; }
        public string Nome { get; set; }=string.Empty;
        public string Descricao { get; set; }= string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public string Imagem { get; set; } = string.Empty;
        public bool Disponivel { get; set; }

        public string ObterPrecoFormatado()
        {
            return Preco.ToString("C");
        }

    }
}
