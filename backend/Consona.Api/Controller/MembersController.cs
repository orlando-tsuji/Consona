using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Consona.Application.Members.Repositories;
using Consona.Application.Members.UseCase.CreateMember;
using Consona.Application.Members.UseCase.GetMember;
using Microsoft.AspNetCore.Mvc;

namespace Consona.Api.Controller
{
    [ApiController]
    [Route("api/members")]
    public class MembersController : ControllerBase
    {
        private readonly GetMembersServices _getMembersServices;
        private readonly CreateMemberServices _createMemberServices;

        public MembersController(GetMembersServices getMembersServices, CreateMemberServices createMemberServices)
        {
            _getMembersServices = getMembersServices;
            _createMemberServices = createMemberServices;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetMemberResponseDTO>>> GetAllMembers(CancellationToken cancellationToken)
        {
            var members = await _getMembersServices.GetAllMembers();

            return Ok(members);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<GetMemberResponseDTO?>> GetMemberById(Guid id, CancellationToken cancellationToken)
        {
            var member = await _getMembersServices.GetMemberById(id, cancellationToken);

            if(member is null) return NotFound();

            return Ok(member);
        }

        [HttpPost]
        public async Task<ActionResult<CreateMemberResponseDTO>> CreateMemberAsync(CreateMemberRequestDTO member, CancellationToken cancellationToken)
        {
            var response = await _createMemberServices.CreateMemberAsync(member, cancellationToken);

            return Created($"/api/members/{response.Id}", response);
        }
    }
}