using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Consona.Application.Persons.UseCases.GetPerson
{
    public sealed record GetPersonResponseDTO(Guid Id, string Name, string Email, string Phone, DateOnly BirthDate);
}