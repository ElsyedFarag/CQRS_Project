using CQRS.Application.Features.Categories.DTOs;
using CQRS.Domain.Common;
using MediatR;

namespace CQRS.Application.Features.Categories.Queries.GetCategoryList
{
    public class GetCategoryListQuery : IRequest<Result<List<CategoryDto>>>
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
    }
}
