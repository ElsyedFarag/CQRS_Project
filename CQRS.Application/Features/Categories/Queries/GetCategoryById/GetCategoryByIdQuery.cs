using CQRS.Application.Features.Categories.DTOs;
using CQRS.Domain.Common;
using MediatR;

namespace CQRS.Application.Features.Categories.Queries.GetCategoryById
{
    public class GetCategoryByIdQuery : IRequest<Result<CategoryDto>>
    {

        public Guid Id { get; set; }

        public GetCategoryByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
