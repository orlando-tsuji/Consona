using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Consona.Application.Naipes.UseCases.CreateNaipe
{
    public sealed record CreateNaipesResponseDTO(Guid id, String name);
}