using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Consona.Application.Persons.UseCases.CreatePerson
{
    public sealed record CreatePersonResponseDTO(Guid Id, string Name, string Email);
}