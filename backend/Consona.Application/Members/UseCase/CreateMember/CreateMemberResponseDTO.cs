using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Consona.Application.Members.UseCase.CreateMember
{
    public sealed record CreateMemberResponseDTO(Guid Id, string name);
}