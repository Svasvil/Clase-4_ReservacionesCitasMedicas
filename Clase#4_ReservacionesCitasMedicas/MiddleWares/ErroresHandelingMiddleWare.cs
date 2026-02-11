using Clase_4_ReservacionesCitasMedicas.LogicaNegocio.Reservations.Exeption;
using System;
namespace Clase_4_ReservacionesCitasMedicas.MiddleWares

{
    public class ErroresHandelingMiddleWare : Exception
    {
        private readonly RequestDelegate _next;
        public ErroresHandelingMiddleWare(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ExceptionesLN ex)
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsJsonAsync(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(new { error = ex.Message });
            }
        }
    }
}