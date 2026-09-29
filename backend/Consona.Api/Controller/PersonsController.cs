using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Consona.Application.Persons.UseCases.CreatePerson;
using Consona.Application.Persons.UseCases.GetPerson;
using Consona.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Consona.Api.Controller
{
    [ApiController]
    [Route("api/persons")]
    public class PersonsController : ControllerBase
    {
        private readonly CreatePersonServices _createPersonServices;
        private readonly GetPersonServices _getPersonServices;

        public PersonsController(CreatePersonServices createPersonServices, GetPersonServices getPersonServices)
        {
            _createPersonServices = createPersonServices;
            _getPersonServices = getPersonServices;
        }

        // [Authorize]
        [HttpPost]
        public async Task<ActionResult<CreatePersonResponseDTO>> Create([FromBody] CreatePersonRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _createPersonServices.ExecuteAsync(request, cancellationToken);

            return Created($"/api/persons/{response.Id}", response);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<GetPersonResponseDTO>> GetPersonById(Guid id, CancellationToken cancellationToken)
        {
            var response = await _getPersonServices.GetPersonById(id, cancellationToken);

            if(response is null) return NotFound();

            return Ok(response);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetPersonResponseDTO>>> GetPersons(CancellationToken cancellationToken)
        {
            var persons = await _getPersonServices.GetAllPersons(cancellationToken);

            if (persons is null)
            {
                return NotFound();
            }

            return Ok(persons);
        }
    }
}