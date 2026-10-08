using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Consona.Application.Members.UseCase.CreateMember;
using Consona.Application.Members.UseCase.GetMember;
using Consona.Domain.Entities;

namespace Consona.Application.Members.Repositories
{
    public  interface IMemberRepository
    {
        Task<bool> ExistsByPersonIdAsync(Guid personId, CancellationToken cancellationToken = default);
        Task AddAsync(Member member, CancellationToken cancellationToken = default);
        Task<IEnumerable<GetMemberResponseDTO>> GetAllMembers(CancellationToken cancellationToken = default);
        Task<Member?> GetMemberById(Guid id, CancellationToken cancellationToken = default);
    }
}