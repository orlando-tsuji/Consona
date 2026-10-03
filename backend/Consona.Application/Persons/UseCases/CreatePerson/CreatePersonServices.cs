using Consona.Application.Persons.Repositories;
using Consona.Domain.Entities;
using Consona.Application.Abstractions.Persistence;
using Consona.Application.Exceptions;

namespace Consona.Application.Persons.UseCases.CreatePerson
{
    public sealed class CreatePersonServices
    {
        private readonly IPersonRepository _personRepository;
        private readonly IUnitOfWork _unitOfWork;
        public CreatePersonServices(IPersonRepository personRepository, IUnitOfWork unitOfWork)
        {
            _personRepository = personRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<CreatePersonResponseDTO> ExecuteAsync(CreatePersonRequestDTO request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                throw new RequestValidationException(
                    "O nome da pessoa é obrigatório.");
            }
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                throw new RequestValidationException(
                    "O e-mail da pessoa é obrigatório.");
            }
            if (string.IsNullOrWhiteSpace(request.Phone))
            {
                throw new RequestValidationException(
                    "O telefone da pessoa é obrigatório.");
            }
            if (!Enum.IsDefined(request.Division))
            {
                throw new RequestValidationException(
                    "Divisão inválida.");
            }

            var emailAlreadyExists = await _personRepository.ExistsByEmailAsync(request.Email, cancellationToken);

            if (emailAlreadyExists)
            {
                throw new ConflictException("Já existe uma pessoa cadastrada com este e-mail.");
            }

            var person = new Person(
                request.Name,
                request.Email,
                request.Phone,
                request.BirthDate,
                request.Division
            );

            await _personRepository.AddAsync(person, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return new CreatePersonResponseDTO(person.Id, person.Name, person.Email);
        }
    }
}