namespace cp2API.DTO
{
    public class SaidaCarroDTO
    {
        public string Carro { get; set; }
        public string Marca { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public double SubTotal { get; set; }
        public string Desconto { get; set; }
        public double ValorTotal { get; set; }

        public SaidaCarroDTO() { }

        public SaidaCarroDTO(string carro, string marca, DateTime dataInicio, DateTime dataFim, double subTotal, string desconto, double valorTotal)
        {
            Carro = carro;
            Marca = marca;
            DataInicio = dataInicio;
            DataFim = dataFim;
            SubTotal = subTotal;
            Desconto = desconto;
            ValorTotal = valorTotal;
        }

    }
}
