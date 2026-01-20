using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Evently.Modules.Events.Api.Database;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Evently.Modules.Events.Api.Events;
public sealed class CreateEvent
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/events", async (CreateEventRequest request, EventsDbContext dbContext) =>
        {
            var newEvent = new Event
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                Location = request.Location,
                StartsAtUtc = request.StartsAtUtc,
                EndsAtUtc = request.EndsAtUtc,
                Status = Enum_EventStatus.Draft
            };
            dbContext.Events.Add(newEvent);
            await dbContext.SaveChangesAsync();
            return Results.Created($"/events/{newEvent.Id}", new { newEvent.Id });
        })
        .WithTags(Tags.Events);
    }

    internal sealed class CreateEventRequest
    {
        public Guid Id { get; set; }
        public string Title { get; set; } 
        public string Description { get; set; } 
        public string Location { get; set; } 
        public DateTime StartsAtUtc { get; set; }
        public DateTime EndsAtUtc { get; set; }
    }
}
