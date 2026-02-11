using Clase_4_ReservacionesCitasMedicas.DataAccess.Interfaces;
using Clase_4_ReservacionesCitasMedicas.DataAccess.Reservations;
using Clase_4_ReservacionesCitasMedicas.LogicaNegocio.Reservations;
using Clase_4_ReservacionesCitasMedicas.LogicaNegocio.Reservations.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IReservationDataAccess, ReservationDataAccess>();
builder.Services.AddScoped<IReservationsLN, ReservationsLN>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseMiddleware<Clase_4_ReservacionesCitasMedicas.MiddleWares.ErroresHandelingMiddleWare>();

app.MapControllers();

app.Run();
