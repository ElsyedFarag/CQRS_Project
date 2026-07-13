using CQRS.Application.Common.Interfaces;
using CQRS.Application.Features.Categories.DTOs;
using CQRS.Domain.Common;
using CQRS.Domain.Entities;
using MediatR;

namespace CQRS.Application.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryCommandHandler
        : IRequestHandler<CreateCategoryCommand, Result<CategoryDto>>
    {

        private readonly IRepository<Category> _repository;

        public CreateCategoryCommandHandler(IRepository<Category> repository)
        {
            _repository = repository;
        }

        public async Task<Result<CategoryDto>> Handle(
               CreateCategoryCommand request,
               CancellationToken cancellationToken)
        {
            var category = new Category
            {
                Name = request.Name,
                Description = request.Description
            };

            await _repository.AddAsync(category);

            await _repository.SaveChangesAsync(cancellationToken);

            var categoryDto = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };

            return Result<CategoryDto>.Success(categoryDto);
        }
    }
    
}
