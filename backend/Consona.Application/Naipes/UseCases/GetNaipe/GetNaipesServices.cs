using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Consona.Application.Naipes.Repositories;

namespace Consona.Application.Naipes.UseCases.GetNaipe
{
    public class GetNaipesServices
    {
        private readonly INaipeRepository _naipeRepository;

        public GetNaipesServices(INaipeRepository repository)
        {
            _naipeRepository = repository;
        }

        public async Task<IEnumerable<GetNaipesResponseDTO>> GetAllNaipes(CancellationToken cancellationToken)
        {
            var naipes = await _naipeRepository.GetAllNaipes(cancellationToken);

            return naipes;
        }

        public async Task<GetNaipesResponseDTO?> GetNaipeById(Guid id, CancellationToken cancellationToken)
        {
            var naipe = await _naipeRepository.GetNaipeById(id, cancellationToken);

            if (naipe == null) return null;

            return new GetNaipesResponseDTO(naipe.Id, naipe.Name);
        }
    }
}