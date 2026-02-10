using BlazorTestApp.Controllers.Example.DTOs;
using MediatR;

namespace BlazorTestApp.Controllers.Example;

public class GetExampleRequest : IRequest<ExampleDto>
{
    public int Id { get; set; }
}