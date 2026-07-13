using CQRS.Application.Features.Categories.DTOs;
using CQRS.Application.Interfaces;
using CQRS.Domain.Common;
using CQRS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CQRS.Application.Features.Categories.Queries.GetCategoryList
{
    public class GetCategoryListQueryHandler : IRequestHandler<GetCategoryListQuery, Result<List<CategoryDto>>>
    {
        private readonly IRepository<Category> _categoryRepository;

        public GetCategoryListQueryHandler(IRepository<Category> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Result<List<CategoryDto>>> Handle(GetCategoryListQuery request, CancellationToken cancellationToken)
        {
            var categories = await _categoryRepository
                .Query()
                .ToListAsync();

            return Result<List<CategoryDto>>.Success(categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            }).ToList());
        }
    }
}
