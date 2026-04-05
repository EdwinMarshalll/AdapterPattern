using AdapterPattern.Interfaces;
using AdapterPattern.Models;
using Microsoft.AspNetCore.Mvc;

namespace AdapterPattern.Controllers
{
    [ApiController]
    [Route("api/email")]
    public class EmailController : ControllerBase
    {
        private readonly IMessageSender _sender;

        public EmailController(IMessageSender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public IActionResult Post(EmailDto model)
        {
            _sender.Send($"Hola desde el adaptador: mensaje: {model.Message}");
            return Ok("Mensaje enviado");
        }
    }
}
