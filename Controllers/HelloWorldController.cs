using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc; //Importação para uso de rotas

//Modelo para criação de rotas

namespace Web_API.Controllers
{
    [ApiController] //Atributo
    [Route("api")] //Caminho da rota

    public class HelloWorld : ControllerBase
    {
        [HttpGet("Hello")] //Nome da rota
        public IActionResult Hello()
        {
            //Retornando arquivo html
            
            return PhysicalFile(
                Path.Combine(Directory.GetCurrentDirectory(), "public/index.html"),
                "text/html"
                );
        }
    }
}
