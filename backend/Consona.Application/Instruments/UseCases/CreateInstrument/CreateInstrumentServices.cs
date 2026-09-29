using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Consona.Application.Abstractions.Persistence;
using Consona.Application.Instruments.Repositories;
using Consona.Domain.Entities;
using Consona.Application.Exceptions;

namespace Consona.Application.Instruments.UseCases.CreateInstrument
{
    public sealed class CreateInstrumentServices
    {
        private readonly IInstrumentRepository _instrumentRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateInstrumentServices(IInstrumentRepository instrumentRepository, IUnitOfWork unitOfWork)
        {
            _instrumentRepository = instrumentRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<CreateInstrumentResponseDTO> AddAsync(CreateInstrumentRequestDTO model, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                throw new RequestValidationException(
                    "O nome do instrumento é obrigatório.");
            }

            var name = model.Name.Trim();

            var instrumentExists = await _instrumentRepository.ExistsByNameAsync(name, cancellationToken);

            if (instrumentExists)
            {
                throw new ConflictException("Já existe um instrumento cadastrado com esse nome.");
            }

            var instrument = new Instrument(name);

            await _instrumentRepository.AddAsync(instrument, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return new CreateInstrumentResponseDTO(instrument.Id, instrument.Name);
        }
    }
}