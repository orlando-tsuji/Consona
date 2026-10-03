using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using Consona.Application.Naipes.Repositories;
using Consona.Application.Naipes.UseCases.GetNaipe;
using Consona.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Consona.Infrastructure.Persistence.Repositories
{
    public sealed class NaipeRepository : INaipeRepository
    {
        private readonly ConsonaDbContext _context;

        public NaipeRepository(ConsonaDbContext context)
        {
            _context = context;
        }

        public async Task<Naipe?> GetNaipeById(Guid id, CancellationToken cancellationToken)
        {
            var naipe = await _context.Naipes.AsNoTracking().FirstOrDefaultAsync(n => n.Id == id, cancellationToken);

            if (naipe == null) return null;

            return naipe;
        }

        public async Task<IEnumerable<GetNaipesResponseDTO>> GetAllNaipes(CancellationToken cancellationToken)
        {
            var naipes = await _context.Naipes.AsNoTracking().Select(n => new GetNaipesResponseDTO(n.Id, n.Name)).ToListAsync(cancellationToken);

            return naipes;
        }

        public async Task<bool> ExistsByNameAsync(String name, CancellationToken cancellationToken)
        {
            var nome = name.Trim();
            return await _context.Naipes.AnyAsync(n => n.Name == nome, cancellationToken);
        }

        public async Task AddAsync(Naipe naipe, CancellationToken cancellationToken)
        {
            await _context.Naipes.AddAsync(naipe, cancellationToken);
        }
    }
}
