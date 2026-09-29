using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Consona.Domain.Enums;

namespace Consona.Domain.Entities
{
    public sealed class Member
    {
        public Guid Id { get; private set; }

        public Guid PersonId { get; private set; }
        public Guid InstrumentId { get; private set; }
        public Guid NaipeId { get; private set; }

        public Person Person { get; private set; } = default!;
        public MemberStatus Status { get; private set; }
        public MemberDivision Division { get; private set; }

        public Instrument Instrument { get; private set; } = default!;
        public Naipe Naipe { get; private set; } = default!;

        private Member()
        {
            // Usado pelo EF Core para materialização da entidade a partir do banco.
        }

        public Member(Guid personId, Guid instrumentId, Guid naipeId, MemberDivision division)
        {
            if (instrumentId == Guid.Empty)
                throw new ArgumentException(
                    "O instrumento é obrigatório.",
                    nameof(instrumentId));

            if (naipeId == Guid.Empty)
                throw new ArgumentException(
                    "O naipe é obrigatório.",
                    nameof(naipeId));

            if (personId == Guid.Empty)
            {
                throw new ArgumentException(
                "O membro deve estar associado a uma pessoa.",
                nameof(personId));
            }

            Id = Guid.NewGuid();
            PersonId = personId;
            InstrumentId = instrumentId;
            NaipeId = naipeId;
            Status = MemberStatus.Active;
            ChangeDivision(division);
        }

        public void ChangeDivision(MemberDivision division)
        {
            Division = division;
        }
    }
}