using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using UsuarioApi.models;
using UsuarioApi.models.Enuns;

namespace UsuarioApi.Controller
{
    [ApiController]
    [Route("[Controller]")]
    public class UsuarioController : ControllerBase
    {
        private static List<Usuario> usuario = new List<Usuario>()
        {
            new Usuario() {
                id = 1,
    idTipoUsuario = TipoUsuarioEnum.Cliente,
    telefone = 987654321,
    nome = "Mariana Silva",
    email = "mariana.silva@email.com",
    senha = "SenhaForte@123"}

            
        };


        public IActionResult GetFirts()
        {
            Usuario u = usuario[0];
            return Ok(u);
        }
        
        
    }

    
}