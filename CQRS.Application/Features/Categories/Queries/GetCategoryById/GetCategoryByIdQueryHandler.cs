using CQRS.Application.Common.Interfaces;
using CQRS.Application.Features.Categories.DTOs;
using CQRS.Domain.Common;
using CQRS.Domain.Entities;
using MediatR;

namespace CQRS.Application.Features.Categories.Queries.GetCategoryById
{
    public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, Result<CategoryDto>>
    {
        private readonly IRepository<Category> _repository;
        public GetCategoryByIdQueryHandler(IRepository<Category> repository)
        {
            _repository = repository;
        }
        public async Task<Result<CategoryDto>> Handle(
          GetCategoryByIdQuery request,
          CancellationToken cancellationToken)
        {
            var category = await _repository.GetByIdAsync(request.Id);

            if (category is null)
                return Result<CategoryDto>.Failure("Category not found.");

            return Result<CategoryDto>.Success(new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            });
        }
    }
}
