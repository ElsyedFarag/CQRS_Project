using CQRS.Application.Features.Categories.DTOs;
using CQRS.Domain.Common;
using MediatR;

namespace CQRS.Application.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryCommand : IRequest<Result<CategoryDto>>
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
    }
    
}
