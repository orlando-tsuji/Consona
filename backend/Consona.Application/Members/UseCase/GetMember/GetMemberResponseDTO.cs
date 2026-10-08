using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Consona.Domain.Entities;
using Consona.Domain.Enums;

namespace Consona.Application.Members.UseCase.GetMember
{
    public sealed record GetMemberResponseDTO(
    Guid Id,
    Guid PersonId,
    string PersonName,
    MemberDivision Division,
    Guid InstrumentId,
    string InstrumentName,
    Guid NaipeId,
    string NaipeName,
    MemberStatus Status);
}