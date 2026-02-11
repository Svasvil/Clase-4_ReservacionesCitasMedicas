using Clase_4_ReservacionesCitasMedicas.Models.ReservacionesModel;

namespace Clase_4_ReservacionesCitasMedicas.DataAccess.Interfaces
{
    public interface IReservationDataAccess
    {
        Task<List<ReservationModels>> GetAllReservations();
        Task CreateReservation(ReservationModels reservation);
    }
}
