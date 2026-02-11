using Clase_4_ReservacionesCitasMedicas.DataAccess.Interfaces;
using Clase_4_ReservacionesCitasMedicas.DTOS;
using Clase_4_ReservacionesCitasMedicas.LogicaNegocio.Reservations.Interfaces;

namespace Clase_4_ReservacionesCitasMedicas.LogicaNegocio.Reservations
{
    public class ReservationsLN : IReservationsLN
    {
        private readonly IReservationDataAccess _reservationRepository;
        public ReservationsLN(IReservationDataAccess reservationRepository)
        {
            _reservationRepository = reservationRepository;
        }
        public async Task<List<ListResetvationDTO>> GetAllReservations()
        {
            var reservations = await _reservationRepository.GetAllReservations();
            return reservations.Select(r => new ListResetvationDTO
            {
                Id = r.Id,
                Paciente = r.Paciente,
                Medico = r.Medico,
                Especialidad = r.Especialidad,
                Fecha = r.Fecha
            }).ToList();
        }
        public async Task CreateReservation(ReservationsDTO createReservationDto)
        {
                dateValidation(createReservationDto.Fecha);
            var reservation = new Models.ReservacionesModel.ReservationModels
            {
                Paciente = createReservationDto.Paciente,
                Medico = createReservationDto.Medico,
                Especialidad = createReservationDto.Especialidad,
                Fecha = createReservationDto.Fecha,
                FechaCreacion = DateTime.UtcNow
            };
            await _reservationRepository.CreateReservation(reservation);
        }
        private void dateValidation(DateTime date ) { 
           if (date < DateTime.UtcNow) {

                throw new ArgumentException("La fecha de la cita no puede ser en el pasado.");
            }
        }
    }

}
   

