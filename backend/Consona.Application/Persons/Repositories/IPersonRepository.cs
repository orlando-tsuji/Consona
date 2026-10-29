using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Consona.Application.Persons.UseCases.GetPerson;
using Consona.Domain.Entities;

namespace Consona.Application.Persons.Repositories
{
    public interface IPersonRepository
    {
        Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task AddAsync(Person person, CancellationToken cancellationToken = default); 
        Task<Person?> GetPersonById(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<GetPersonResponseDTO>?> GetAllPersons(CancellationToken cancellationToken = default);
    }
}