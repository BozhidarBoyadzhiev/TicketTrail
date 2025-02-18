using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace TicketTrail.Presentation.Middleware;

public class NotFoundMiddleware
{
    private readonly RequestDelegate next;

    public NotFoundMiddleware(RequestDelegate next)
    {
        this.next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        await this.next(context);

        if (context.Response.StatusCode == 404)
        {
            context.Response.Redirect("/not-found");
        }
    }
}