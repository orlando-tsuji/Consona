using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Consona.Domain.Entities;
using Consona.Domain.Enums;

namespace Consona.Application.Members.UseCase.CreateMember
{
    public sealed record CreateMemberRequestDTO(Guid PersonId, Guid InstrumentId, Guid NaipeId);
}