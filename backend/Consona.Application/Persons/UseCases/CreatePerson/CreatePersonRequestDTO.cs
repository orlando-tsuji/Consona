using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Consona.Application.Persons.UseCases.CreatePerson
{
    public sealed record CreatePersonRequestDTO(string Name, string Email, string Phone, DateOnly BirthDate);
}