using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Cache;
using System.Threading.Tasks;
using Consona.Application.Abstractions.Persistence;
using Consona.Application.Members.Repositories;
using Consona.Domain.Entities;

namespace Consona.Application.Members.UseCase.CreateMember
{
    public class CreateMemberServices
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateMemberServices(IMemberRepository memberRepository, IUnitOfWork unitOfWork)
        {
            _memberRepository = memberRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<CreateMemberResponseDTO> CreateMemberAsync(CreateMemberRequestDTO member, CancellationToken cancellationToken)
        {
            var membro = new Member(
                member.PersonId,
                member.InstrumentId,
                member.NaipeId
            );

            await _memberRepository.AddAsync(membro, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return new CreateMemberResponseDTO(membro.Id, membro.Person.Name);
        }
    }
}