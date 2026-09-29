using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Consona.Domain.Entities
{
    public class Instrument
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }

        private Instrument()
        {
            Name = string.Empty;
        }

        public Instrument(string name)
        {
            Id = Guid.NewGuid();
            ChangeName(name);
        }

        public void ChangeName(string name)
        {
            if(string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("O nome do instrumento é obrigatório.", nameof(name));
            }

            Name = name.Trim();
        }
    }
}