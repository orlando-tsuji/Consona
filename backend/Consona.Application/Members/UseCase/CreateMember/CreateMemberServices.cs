using Consona.Application.Abstractions.Persistence;
using Consona.Application.Exceptions;
using Consona.Application.Instruments.Repositories;
using Consona.Application.Members.Repositories;
using Consona.Application.Naipes.Repositories;
using Consona.Application.Persons.Repositories;
using Consona.Domain.Entities;

namespace Consona.Application.Members.UseCase.CreateMember
{
    public class CreateMemberServices
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IInstrumentRepository _instrumentRepository;
        private readonly IPersonRepository _personRepository;
        private readonly INaipeRepository _naipeRepository;

        public CreateMemberServices(IMemberRepository memberRepository, IUnitOfWork unitOfWork, IPersonRepository personRepository, IInstrumentRepository instrumentRepository, INaipeRepository naipeRepository)
        {
            _memberRepository = memberRepository;
            _unitOfWork = unitOfWork;
            _instrumentRepository = instrumentRepository;
            _personRepository = personRepository;
            _naipeRepository = naipeRepository;
        }

        public async Task<CreateMemberResponseDTO> CreateMemberAsync(CreateMemberRequestDTO member, CancellationToken cancellationToken)
        {

            var person = await _personRepository.GetPersonById(member.PersonId, cancellationToken);
            var naipe = await _naipeRepository.GetNaipeById(member.NaipeId, cancellationToken);
            var instrument = await _instrumentRepository.GetInstrumentById(member.InstrumentId, cancellationToken);

            if (person == null)
            {
                throw new RequestValidationException("Pessoa não encontrada.");
            }

            if (naipe == null)
            {
                throw new RequestValidationException("Naipe não encontrado.");
            }

            if (instrument == null)
            {
                throw new RequestValidationException("Instrumento não encontrado.");
            }

            var existsMember = await _memberRepository.ExistsByPersonIdAsync(member.PersonId, cancellationToken);

            if (existsMember)
            {
                throw new ConflictException("Membro já cadastrado.");
            }

            var membro = new Member(
                member.PersonId,
                member.InstrumentId,
                member.NaipeId
            );

            await _memberRepository.AddAsync(membro, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return new CreateMemberResponseDTO(membro.Id, person.Name);
        }
    }
}