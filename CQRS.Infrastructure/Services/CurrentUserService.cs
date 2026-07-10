using CQRS.Application.Common.Interfaces;

namespace CQRS.Infrastructure.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        public Guid? UserId => Guid.NewGuid();

        public string? UserName => "throw new NotImplementedException()";

        public bool IsAuthenticated => true;
    }
}
