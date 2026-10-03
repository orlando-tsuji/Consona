using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Consona.Application.Abstractions.Persistence;
using Consona.Application.Exceptions;
using Consona.Application.Naipes.Repositories;
using Consona.Domain.Entities;

namespace Consona.Application.Naipes.UseCases.CreateNaipe
{
    public class CreateNaipesServices
    {
        private readonly INaipeRepository _naipeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateNaipesServices(INaipeRepository repository, IUnitOfWork unitOfWork)
        {
            _naipeRepository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<CreateNaipesResponseDTO> CreateNaipesAsync(CreateNaipesRequestDTO request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.name))
            {
                throw new RequestValidationException(
                    "O nome do naipe é obrigatório.");
            }

            var name = request.name.Trim();

            var isExists = await _naipeRepository.ExistsByNameAsync(name, cancellationToken);

            if (isExists)
            {
                throw new ConflictException("Já existe um naipe cadastrado com esse nome.");
            }

            var naipe = new Naipe(name);

            await _naipeRepository.AddAsync(naipe, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return new CreateNaipesResponseDTO(naipe.Id, naipe.Name);
        }
    }
}