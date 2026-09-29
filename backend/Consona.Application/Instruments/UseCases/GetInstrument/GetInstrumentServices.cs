using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Consona.Application.Abstractions.Persistence;
using Consona.Application.Instruments.Repositories;

namespace Consona.Application.Instruments.UseCases.GetInstrument
{
    public sealed class GetInstrumentServices
    {
        private readonly IInstrumentRepository _instrumentRepository;
        private readonly IUnitOfWork _unitOfWork;

        public GetInstrumentServices(IInstrumentRepository instrumentRepository, IUnitOfWork unitOfWork)
        {
            _instrumentRepository = instrumentRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<GetAllInstrumentResponseDTO?> GetInstrumentbyId(Guid id, CancellationToken cancellationToken)
        {
            var instrument = await _instrumentRepository.GetInstrumentById(id, cancellationToken);

            if (instrument == null) return null;

            return new GetAllInstrumentResponseDTO(instrument.Id, instrument.Name);
        }

        public async Task<IEnumerable<GetAllInstrumentResponseDTO?>> GetAllInstruments(CancellationToken cancellationToken)
        {
            return await _instrumentRepository.GetAllInstrument(cancellationToken);
        }

    }
}