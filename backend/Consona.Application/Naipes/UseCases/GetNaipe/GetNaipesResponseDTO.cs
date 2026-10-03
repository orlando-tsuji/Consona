using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Consona.Application.Naipes.UseCases.GetNaipe
{
    public sealed record GetNaipesResponseDTO(Guid Id, string Name);
}