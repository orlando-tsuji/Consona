using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Consona.Application.Instruments.UseCases.CreateInstrument;
using Consona.Application.Instruments.UseCases.GetInstrument;
using Consona.Domain.Entities;

namespace Consona.Application.Instruments.Repositories
{
    public interface IInstrumentRepository
    {
        Task<IEnumerable<GetAllInstrumentResponseDTO?>> GetAllInstrument(CancellationToken cancellationToken);
        Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken);
        Task AddAsync(Instrument model, CancellationToken cancellationToken);
        Task<Instrument?>GetInstrumentById(Guid id, CancellationToken cancellationToken);
    }
}