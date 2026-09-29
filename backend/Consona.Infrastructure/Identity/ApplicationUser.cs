using Microsoft.AspNetCore.Identity;

namespace Consona.Infrastructure.Identity;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    public Guid? PersonId { get; set; }
}