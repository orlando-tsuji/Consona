using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using Consona.Application.Instruments.Repositories;
using Consona.Application.Instruments.UseCases.CreateInstrument;
using Consona.Application.Instruments.UseCases.GetInstrument;
using Consona.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Consona.Infrastructure.Persistence.Repositories
{
    public sealed class InstrumentRepository : IInstrumentRepository
    {
        private readonly ConsonaDbContext _context;

        public InstrumentRepository(ConsonaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GetAllInstrumentResponseDTO?>> GetAllInstrument(CancellationToken cancellationToken = default)
        {
            var instrument = await _context.Instruments.AsNoTracking().Select(i => new GetAllInstrumentResponseDTO(
                i.Id,
                i.Name
            )).ToListAsync(cancellationToken);

            return instrument;
        }

        public async Task<Instrument?> GetInstrumentById(Guid id, CancellationToken cancellationToken = default)
        {
            var instrument = await _context.Instruments.AsNoTracking().FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

            if (instrument == null)
            {
                return null;
            }

            return instrument;
        }

        public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            var nome = name.Trim();
            return await _context.Instruments.AnyAsync(i => i.Name == nome, cancellationToken);
        }

        public async Task AddAsync(Instrument model, CancellationToken cancellationToken = default)
        {
            await _context.Instruments.AddAsync(model, cancellationToken);
        }
    }
}