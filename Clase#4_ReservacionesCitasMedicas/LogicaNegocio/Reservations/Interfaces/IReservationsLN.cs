using Clase_4_ReservacionesCitasMedicas.DTOS;

namespace Clase_4_ReservacionesCitasMedicas.LogicaNegocio.Reservations.Interfaces
{
    public interface IReservationsLN
    {
       
         Task<List<ListResetvationDTO>> GetAllReservations();
         Task CreateReservation(ReservationsDTO createReservationDto);
    }
}
