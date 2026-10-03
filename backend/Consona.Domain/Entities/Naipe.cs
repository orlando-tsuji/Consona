using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Consona.Domain.Entities
{
    public sealed class Naipe
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }

        private Naipe()
        {
            Name = string.Empty;
        }

        public Naipe(string name)
        {
            Id = Guid.NewGuid();
            ChangeName(name);
        }

        public void ChangeName(string name)
        {
            if(string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("O nome do naipe é obrigatório", nameof(name));
            }

            Name = name.Trim();
        }
    }
}