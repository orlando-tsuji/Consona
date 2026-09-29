using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Consona.Application.Instruments.UseCases.GetInstrument
{
    public sealed record GetAllInstrumentResponseDTO(Guid Id, string Name);
}