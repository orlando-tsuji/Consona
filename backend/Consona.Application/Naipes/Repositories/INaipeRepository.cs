using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Consona.Application.Naipes.UseCases.GetNaipe;
using Consona.Domain.Entities;

namespace Consona.Application.Naipes.Repositories
{
    public interface INaipeRepository
    {
        Task<IEnumerable<GetNaipesResponseDTO>> GetAllNaipes(CancellationToken cancellationToken);
        Task<Naipe?> GetNaipeById(Guid id, CancellationToken cancellationToken);
        Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken);
        Task AddAsync(Naipe request, CancellationToken cancellationToken);
    }
}