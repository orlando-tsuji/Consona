using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Consona.Application.Instruments.UseCases.CreateInstrument;
using Consona.Application.Instruments.UseCases.GetInstrument;
using Microsoft.AspNetCore.Mvc;

namespace Consona.Api.Controller
{
    [ApiController]
    [Route("api/instruments")]
    public class InstrumentsController : ControllerBase
    {
        private readonly CreateInstrumentServices _createInstrumentService;
        private readonly GetInstrumentServices _getInstrumentService;

        public InstrumentsController(CreateInstrumentServices createInstrumentService, GetInstrumentServices getInstrumentService)
        {
            _createInstrumentService = createInstrumentService;
            _getInstrumentService = getInstrumentService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetAllInstrumentResponseDTO>>> GetAllInstrument(CancellationToken cancellationToken)
        {
            var instruments = await _getInstrumentService.GetAllInstruments(cancellationToken);

            return Ok(instruments);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<GetAllInstrumentResponseDTO?>> GetInstrumentById(Guid id, CancellationToken cancellationToken)
        {
            var instrument = await _getInstrumentService.GetInstrumentbyId(id,  cancellationToken);

            if (instrument is null)
            {
                return NotFound();
            }

            return Ok(instrument);
        }

        [HttpPost]
        public async Task<ActionResult<CreateInstrumentResponseDTO>> CreateInstrument(CreateInstrumentRequestDTO instrument, CancellationToken cancellationToken)
        {
            var response = await _createInstrumentService.AddAsync(instrument, cancellationToken);

            return Created($"api/instruments/{response.Id}", response);
        }
    }
}           