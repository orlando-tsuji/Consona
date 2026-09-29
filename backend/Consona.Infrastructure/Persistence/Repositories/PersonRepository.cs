using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Consona.Application.Persons.Repositories;
using Consona.Application.Persons.UseCases.GetPerson;
using Consona.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Consona.Infrastructure.Persistence.Repositories
{
    public sealed class PersonRepository : IPersonRepository
    {
        private readonly ConsonaDbContext _context;

        public PersonRepository(ConsonaDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return await _context.Persons.AnyAsync(person => person.Email == email, cancellationToken);
        }

        public async Task AddAsync(Person person, CancellationToken cancellationToken = default)
        {
            await _context.Persons.AddAsync(person, cancellationToken);
        }

        public async Task<Person?> GetPerson(Guid id, CancellationToken cancellationToken = default)
        {
            var person = await _context.Persons.AsNoTracking().FirstOrDefaultAsync(person => person.Id == id, cancellationToken);

            if (person == null) return null;

            return person;
        }

        public async Task<IEnumerable<GetPersonResponseDTO>?> GetAllPersons(CancellationToken cancellationToken = default)
        {
            var person = await _context.Persons.AsNoTracking().Select(person => new GetPersonResponseDTO(
                person.Id,
                person.Name,
                person.Email,
                person.Phone,
                person.BirthDate
            )).ToListAsync(cancellationToken = default);

            if (person is null) return null;

            return person;
        }
    }
}