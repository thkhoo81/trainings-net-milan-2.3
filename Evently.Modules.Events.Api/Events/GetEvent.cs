using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Evently.Modules.Events.Api.Database;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace Evently.Modules.Events.Api.Events;

public sealed class GetEvent
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/events/{id:guid}", async (Guid id, EventsDbContext dbContext) =>
        {
            EventResponse? existingEvent = await dbContext.Events
                .Where(e => e.Id == id)
                .Select(e => new EventResponse
                (
                    e.Id,
                    e.Title,
                    e.Description,
                    e.Location,
                    e.StartsAtUtc,
                    e.EndsAtUtc
                ))
                .FirstOrDefaultAsync();

            if (existingEvent is null)
            {
                return Results.NotFound();
            }

            return Results.Ok(existingEvent);
        })
        .WithTags(Tags.Events);
    }
}

public sealed record EventResponse(
    Guid Id,
    string Title,
    string Description,
    string Location,
    DateTime StartsAtUtc,
    DateTime? EndsAtUtc);
