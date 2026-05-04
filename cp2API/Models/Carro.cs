namespace cp2API.Models
{
    public class Carro
    {
        public int Id { get; set; }   
        public string Modelo { get; set; }
        public string Marca { get; set; }
        public int Ano { get; set; }
        public decimal Valor_Diaria { get; set; }

        protected Carro() { }

        public Carro(int id, string modelo, string marca, int ano, decimal valor_Diaria)
        {
            Id = id;
            Modelo = modelo;
            Marca = marca;
            Ano = ano;
            Valor_Diaria = valor_Diaria;
        }
        
    }
}
