namespace ProjetoCafeAroma.Models
{
    public class InformacaoContato
    {
        //Representa as inf´s exibidas na página de contato
        public string Endereco { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string HorarioFuncionamento { get; set; } = string.Empty;
    }
}//essa página será utilizada para enviar os dados da cafeteria para a pág de contato.
