using CMaps.Data.Excepcions;
using Microsoft.AspNetCore.Diagnostics;

namespace CMaps.Api;

public class GestorExcepcions : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception excepcio,
        CancellationToken cancellationToken)
    {
        int codi = excepcio switch
        {
            NoTrobatException => 404,
            ConflicteException => 409,
            ProhibitException => 403,
            DadesInvalidesException => 400,
            NoIdentificatException => 401,
            _ => 500
        };

        if (codi == 500)
            return false;

        await Results.Problem(
            statusCode: codi,
            detail: excepcio.Message
        ).ExecuteAsync(context);

        return true;
    }
}