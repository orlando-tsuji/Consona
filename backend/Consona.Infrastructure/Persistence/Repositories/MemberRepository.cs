using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Threading.Tasks;
using Consona.Application.Members.Repositories;
using Consona.Application.Members.UseCase.GetMember;
using Consona.Domain.Entities;
using Consona.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Consona.Infrastructure.Persistence.Repositories
{
    public sealed class MemberRepository : IMemberRepository
    {
        
        public readonly ConsonaDbContext _context;
        public MemberRepository(ConsonaDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsByPersonIdAsync(Guid personId, CancellationToken cancellationToken = default)
        {
            return await _context.Members.AnyAsync(m => m.PersonId == personId, cancellationToken);
        }

        public async Task AddAsync(Member member, CancellationToken cancellationToken = default )
        {
            await _context.Members.AddAsync(member, cancellationToken);
        }

        public async Task<IEnumerable<GetMemberResponseDTO>> GetAllMembers(CancellationToken cancellationToken = default)
        {
            return await _context.Members.AsNoTracking().Select(m => new GetMemberResponseDTO(
                m.Id,
                m.PersonId,
                m.Person.Name,
                m.Person.Division,
                m.InstrumentId,
                m.Instrument.Name,
                m.NaipeId,
                m.Naipe.Name,
                m.Status
            )).ToListAsync(cancellationToken);
        }

        public async Task<Member?> GetMemberById(Guid id, CancellationToken cancellationToken = default)
        {
            var member = await _context.Members.AsNoTracking()
                .Include(m => m.Person)
                .Include(m => m.Instrument)
                .Include(m => m.Naipe)
                .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

            return member;
        }
    }
}