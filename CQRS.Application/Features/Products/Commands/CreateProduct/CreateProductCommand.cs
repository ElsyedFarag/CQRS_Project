using CQRS.Application.Features.Products.DTOs;
using CQRS.Domain.Common;
using MediatR;

namespace CQRS.Application.Features.Products.Commands.CreateProduct
{
    public class CreateProductCommand : IRequest<Result<ProductDto>>
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public Guid CategoryId { get; set; }
    }
}