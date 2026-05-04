using cp2API.Data;
using cp2API.DTO;
using cp2API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace cp2API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarroController : ControllerBase
    {

        private readonly AppDbContext _context;

        public CarroController(AppDbContext context)
        {
            _context = context;
        }


        // GET: CarroController
        [HttpGet]
        [Route("/api/locacoes/todos")]
        public async Task<IActionResult> GetAll()
        {

            var carros = await _context.Carros.ToListAsync();
            return Ok(carros);
        }

        [HttpGet]
        [Route("/api/locacoes/{id}")]
        public async Task<IActionResult> BuscarId(int id)
        {
            var carro = await _context.Carros.FindAsync(id);
            if (carro == null)
            {
                return NotFound("Carro não encontrado.");
            }
            return Ok(carro);
        }

        // POST: CarroController/Edit/5
        [HttpPost]
        [Route("/api/locacoes/criar")]
        public async Task<IActionResult> Create(Carro carro)
        {
            try
            {
                var carroExistente = _context.Carros
                    .FirstOrDefault(c =>
                    c.Modelo == carro.Modelo && c.Marca == carro.Marca);

                if (carroExistente == null)
                {

                    _context.Carros.Add(carro);
                    await _context.SaveChangesAsync();
                    return Ok("Carro criado com sucesso.");
                }
                else
                {
                    return BadRequest("Carro já existe.");
                }
            }
            catch
            {
                return BadRequest("Ocorreu um erro ao criar o carro.");
            }
        }

        // POST: CarroController/calcular
        [HttpPost]
        [Route("/api/locacoes/calcular")]
        public ActionResult Valor_total(EntradaCarroDTO entrada)
        {
            try
            {
                var carro = _context.Carros
                    .FirstOrDefault(c => c.Id == entrada.CarroId);

                if (carro == null)
                {
                    return NotFound("Carro não encontrado.");
                }
                if (entrada.DataFim <= entrada.DataInicio)
                {
                    return BadRequest("A data de fim deve ser maior que a data de início.");
                }
                else
                {
                    int dias = (entrada.DataFim - entrada.DataInicio).Days;

                    double subtotal = dias * (double)carro.Valor_Diaria;

                    string v_desconto = "0%";
                    double valorFinal = subtotal;

                    if (dias >= 7)
                    {
                        v_desconto = "10%";
                        valorFinal = subtotal - (subtotal * 0.10);
                    }
                    else if (dias >= 3)
                    {
                        v_desconto = "5%";
                        valorFinal = subtotal - (subtotal * 0.05);
                    }
                    else
                    {
                        v_desconto = "Desconto não aplicado";
                        valorFinal = subtotal;
                    }

                    SaidaCarroDTO saidaCarro = new SaidaCarroDTO
                    {
                        Carro = carro.Modelo,
                        Marca = carro.Marca,
                        DataInicio = entrada.DataInicio,
                        DataFim = entrada.DataFim,
                        SubTotal = subtotal,
                        Desconto = v_desconto,
                        ValorTotal = valorFinal
                    };

                    return Ok(saidaCarro);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        // DELETE: CarroController/Delete/
        [HttpDelete]
        [Route("/api/locacoes/deletar/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var carroExistente = await _context.Carros.FindAsync(id);
            if (carroExistente == null)
            {
                return NotFound("Carro não encontrado.");
            }

            _context.Carros.Remove(carroExistente);
            await _context.SaveChangesAsync();
            return Ok("Carro deletado com sucesso.");
        }

        //Update : CarroController/Edit/

        [HttpPut]
        [Route("/api/locacoes/editar/{id}")]
        public async Task<IActionResult> Editar(int id, Carro carro)
        {
            var carroExiste = await _context.Carros.FindAsync(id);

            if (carroExiste == null)
            {
                return NotFound("Carro não encontrado.");
            }

            carroExiste.Modelo = carro.Modelo;
            carroExiste.Marca = carro.Marca;
            carroExiste.Ano = carro.Ano;
            carroExiste.Valor_Diaria = carro.Valor_Diaria;

            await _context.SaveChangesAsync();
            return Ok("Carro atualizado com sucesso.");
        }
    }
}