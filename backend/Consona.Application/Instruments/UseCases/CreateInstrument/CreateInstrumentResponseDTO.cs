using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Consona.Application.Instruments.UseCases.CreateInstrument
{
    public sealed record CreateInstrumentResponseDTO(Guid Id, string Name);
}