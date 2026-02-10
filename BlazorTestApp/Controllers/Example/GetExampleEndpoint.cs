using BlazorTestApp.Controllers.Example.DTOs;
using FastEndpoints;
using MediatR;

namespace BlazorTestApp.Controllers.Example;

public class GetExampleEndpoint : Endpoint<GetExampleRequest, ExampleDto>
{
    private readonly IMediator _mediator;
    
    public GetExampleEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Get("/api/example/{Id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Gets an example by ID";
            s.Description = "Retrieves an example entity based on the provided ID.";
            s.Response<ExampleDto>(200, "Example retrieved successfully");
            s.Response(404, "Example not found");
        });
    }

    public override async Task HandleAsync(GetExampleRequest req, CancellationToken ct)
    {
        var result = await _mediator.Send(req, ct);
        if (result == null)
            await Send.NotFoundAsync(ct);
        else
            await Send.OkAsync(result, ct);
    }
}