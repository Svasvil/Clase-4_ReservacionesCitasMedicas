namespace Clase_4_ReservacionesCitasMedicas.Models.ReservacionesModel
{
    public class ReservationModels
    {
        public int Id { get; set; }
        public string Paciente { get; set; }
        public string Medico {get; set; }
        public string Especialidad { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
