using BibliotecaBE.Aplication.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static BibliotecaBE.Aplication.Dto.ReservDto;

namespace BibliotecaBE.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservasController : ControllerBase
    {
        private readonly IReservaService _reservaService;

        public ReservasController(IReservaService reservaService)
        {
            _reservaService = reservaService;
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearReservaDto dto)
        {
            var reserva = await _reservaService.CreateReservaAsync(dto);
            if (reserva == null)
                return BadRequest("No se pudo crear la reserva (usuario/libro inválido o sin ejemplares disponibles).");

            return Ok(reserva);
        }

        [HttpGet("usuario/{usuarioId:int}")]
        public async Task<IActionResult> GetPorUsuario(int usuarioId)
        {
            var reservas = await _reservaService.GetReservasUsuarioAsync(usuarioId);
            return Ok(reservas);
        }
    }
}
