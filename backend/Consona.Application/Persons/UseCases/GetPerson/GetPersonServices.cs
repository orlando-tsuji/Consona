using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Consona.Application.Persons.Repositories;
using Consona.Application.Abstractions.Persistence;
using Consona.Domain.Entities;

namespace Consona.Application.Persons.UseCases.GetPerson
{
    public sealed class GetPersonServices
    {
        private readonly IPersonRepository _personRepository;
        private readonly IUnitOfWork _unitOfWork;

        public GetPersonServices(IPersonRepository personRepository, IUnitOfWork unitOfWork)
        {
            _personRepository = personRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<GetPersonResponseDTO?> GetPersonById(Guid id, CancellationToken cancellationToken = default)
        {
            var person = await _personRepository.GetPersonById(id, cancellationToken);

            if(person is null) return null;

            return new GetPersonResponseDTO(
                person.Id,
                person.Name,
                person.Email,
                person.Phone,
                person.BirthDate
            );
        }

        public async Task<IEnumerable<GetPersonResponseDTO>?> GetAllPersons(CancellationToken cancellationToken = default)
        {
            var persons = await _personRepository.GetAllPersons(cancellationToken);

            return persons;
        }
    }
}