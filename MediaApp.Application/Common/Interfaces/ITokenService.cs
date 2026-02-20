using MediaApp.Domain.Entities;


namespace MediaApp.Application.Common.Interfaces
{
    
        public interface ITokenService
        {
            string GenerateToken(ApplicationUser user, IList<string> roles);
        }
    
}
