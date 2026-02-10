using BlazorTestApp.Controllers.Example.DTOs;
using MediatR;

namespace BlazorTestApp.Controllers.Example;

public class GetExampleHandler : IRequestHandler<GetExampleRequest, ExampleDto>
{
    public Task<ExampleDto> Handle(GetExampleRequest request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0)
        {
            return Task.FromResult<ExampleDto>(null!);
        }
        return Task.FromResult(new ExampleDto { Id = request.Id, Name = "Example", Description = "This is an example.", CreatedDate = DateTime.UtcNow });
    }
}