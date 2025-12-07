using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Web_API.Context;
using Web_API.Models;

namespace Web_API.Controllers
{

    [ApiController] //Atributo
    [Route("api")] //Caminho da rota

    public class ContatoController : ControllerBase
    {
        private readonly AppDbContext _context; //Objeto de conexão

        public ContatoController(AppDbContext context)
        {
            _context = context;
        }

        //************************************************ROTAS**********************************************************//

        //Rota GET

        [HttpGet("contato")] //Nome da rota
        public IActionResult Read()
        {
            var contatos = _context.contatos.ToList();

            if(contatos == null)
            {
                return Ok("Não há contatos cadastrados");
            }

            return Ok(contatos);
        }


        //Rota POST

        [HttpPost("contato")] //Nome da rota
        public IActionResult Create([FromBody] Contato contato)
        {
            _context.Add(contato);
            _context.SaveChanges();
            return Ok(contato);
        }


        //Rota UPDATE

        [HttpPut("contato/{id}")] //Nome rota
        public IActionResult Update(int id, [FromBody] Contato contato)
        {
            var contatoBanco = _context.contatos.Find(id);

            if (contatoBanco == null)
            {
                return NotFound();
            }

            contatoBanco.nome = contato.nome;
            contatoBanco.numero = contato.numero;

            _context.contatos.Update(contatoBanco);
            _context.SaveChanges();

            return Ok(contatoBanco);
        }


        //Rota DELETE

        [HttpDelete("contato/{id}")] //Nome rota
        public IActionResult Delete(int id)
        {
            var contatoBanco = _context.contatos.Find(id);

            if (contatoBanco == null)
            {
                return NotFound();
            }

            _context.contatos.Remove(contatoBanco);
            _context.SaveChanges();

            return NoContent();
        }
    }
}
