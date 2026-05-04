using cp2API.Models;

namespace cp2API.DTO
{
    public class EntradaCarroDTO
    {

        public int CarroId { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }

        public EntradaCarroDTO() { }
        public EntradaCarroDTO(int carroId, DateTime dataInicio, DateTime dataFim)
        {
            CarroId = carroId;
            DataInicio = dataInicio;
            DataFim = dataFim;
        }

    }
}
