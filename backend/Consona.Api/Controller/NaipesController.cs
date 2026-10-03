using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Consona.Application.Naipes.UseCases.CreateNaipe;
using Consona.Application.Naipes.UseCases.GetNaipe;
using Microsoft.AspNetCore.Mvc;

namespace Consona.Api.Controller
{
    [ApiController]
    [Route("api/naipes")]
    public class NaipesController : ControllerBase
    {
        private readonly CreateNaipesServices _createNaipesService;
        private readonly GetNaipesServices _getNaipesService;

        public NaipesController(CreateNaipesServices createNaipesService, GetNaipesServices getNaipesService)
        {
            _createNaipesService = createNaipesService;
            _getNaipesService = getNaipesService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetNaipesResponseDTO>>> GetAllNaipes(CancellationToken cancellationToken)
        {
            var naipes = await _getNaipesService.GetAllNaipes(cancellationToken);

            return Ok(naipes);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<GetNaipesResponseDTO?>> GetNaipeById(Guid id, CancellationToken cancellationToken)
        {
            var naipe = await _getNaipesService.GetNaipeById(id, cancellationToken);

            if (naipe is null)
            {
                return NotFound();
            }

            return Ok(naipe);
        }

        [HttpPost]
        public async Task<ActionResult<CreateNaipesResponseDTO>> CreateNaipesAsync(CreateNaipesRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _createNaipesService.CreateNaipesAsync(request, cancellationToken);

            return Created($"/api/naipes/{response.id}", response);
        }
    }
}