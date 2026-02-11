using Clase_4_ReservacionesCitasMedicas.DataAccess.Interfaces;
using Clase_4_ReservacionesCitasMedicas.DTOS;
using Clase_4_ReservacionesCitasMedicas.LogicaNegocio.Reservations.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Clase_4_ReservacionesCitasMedicas.Controllers
{
    [ApiController]
    [Route("api/reservations")] //La ruta a buscar de la API , es decir, la ruta a buscar para acceder a los metodos de esta clase, en este caso, la ruta a buscar es "api/reservations", y luego el nombre del metodo, por ejemplo, "api/reservations/getallreservations" para acceder al metodo GetAllReservations.
    public class ReservationController : Controller
    {
        private readonly IReservationsLN _ReservationLN;
        public ReservationController(IReservationsLN reservationLN)
        {
            _ReservationLN = reservationLN;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllReservations()
        {
            var reservations = await _ReservationLN.GetAllReservations();
            return Ok(reservations);
        }
        [HttpPost]
        public async Task<IActionResult> CreateReservation(ReservationsDTO createReservationDto)
        {
            await _ReservationLN.CreateReservation(createReservationDto);
            return Ok();
        }
    }
}
