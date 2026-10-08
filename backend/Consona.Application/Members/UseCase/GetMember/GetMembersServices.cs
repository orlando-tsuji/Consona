using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Consona.Application.Members.Repositories;
using Consona.Domain.Entities;

namespace Consona.Application.Members.UseCase.GetMember
{
    public class GetMembersServices
    {
        public readonly IMemberRepository _memberRepository;

        public GetMembersServices(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<IEnumerable<GetMemberResponseDTO>> GetAllMembers(CancellationToken cancellationToken = default)
        {
            return await _memberRepository.GetAllMembers(cancellationToken);
        }

        public async Task<GetMemberResponseDTO?> GetMemberById(Guid id, CancellationToken cancellationToken = default)
        {
            if(id == null)
            {
                return null;
            }

            var member = await _memberRepository.GetMemberById(id, cancellationToken);

            return new GetMemberResponseDTO(
                member.Id,
                member.PersonId,
                member.Person.Name,
                member.Person.Division,
                member.InstrumentId,
                member.Instrument.Name,
                member.NaipeId,
                member.Naipe.Name,
                member.Status
            );
        }
    }
}