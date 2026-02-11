using Clase_4_ReservacionesCitasMedicas.DataAccess.Interfaces;
using Clase_4_ReservacionesCitasMedicas.Models;
using Clase_4_ReservacionesCitasMedicas.Models.ReservacionesModel;
using FluentAssertions.Common;
using Microsoft.Data.SqlClient;
using System.Configuration;


namespace Clase_4_ReservacionesCitasMedicas.DataAccess.Reservations
{
    public class ReservationDataAccess : IReservationDataAccess
    //Esta clase se encarga de la logica de acceso a datos, es decir, de realizar las consultas a la base de datos, y devolver los resultados a la capa de servicios.
    {
        private readonly String  _reservations;
        public ReservationDataAccess(IConfiguration configuration)
        {
            _reservations = configuration.GetConnectionString("ObjContexto"); //Aca llamamos el nombre de appsettings , digamos el obj contexto 
        }

        //Dicho sea de paso en esta clase tmb van a esta todos los metodos de acceso a datos, es decir, los metodos que se encargan de realizar las consultas a la base de datos, y devolver los resultados a la capa de servicios.
        public async Task<List<ReservationModels>> GetAllReservations()
        {
            var reservations = new List<ReservationModels>();
            using (var connection = new SqlConnection(_reservations))
            {
                await connection.OpenAsync();
                var command = new SqlCommand("SELECT Id, Paciente, Medico, Especialidad, Fecha, FechaCreacion FROM Reservas", connection);
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        reservations.Add(new ReservationModels
                        {
                            Id = reader.GetInt32(0),
                            Paciente = reader.GetString(1),
                            Medico = reader.GetString(2),
                            Especialidad = reader.GetString(3),
                            Fecha = reader.GetDateTime(4),
                            FechaCreacion = reader.GetDateTime(5)
                        });
                    }
                }
            }
            return reservations;
        }
        public async Task CreateReservation(ReservationModels reservation)
        {
            using (var connection = new SqlConnection(_reservations))
            {
                await connection.OpenAsync();
                var command = new SqlCommand("INSERT INTO Reservas (Paciente, Medico, Especialidad, Fecha, FechaCreacion) VALUES (@Paciente, @Medico, @Especialidad, @Fecha, @FechaCreacion)", connection);
                command.Parameters.AddWithValue("@Paciente", reservation.Paciente);
                command.Parameters.AddWithValue("@Medico", reservation.Medico);
                command.Parameters.AddWithValue("@Especialidad", reservation.Especialidad);
                command.Parameters.AddWithValue("@Fecha", reservation.Fecha);
                command.Parameters.AddWithValue("@FechaCreacion", reservation.FechaCreacion);
                command.ExecuteNonQuery();
            }
        }
    }
}
