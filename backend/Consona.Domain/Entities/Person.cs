using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Consona.Domain.Enums;

namespace Consona.Domain.Entities
{
    public sealed class Person
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string Email { get; private set; }
        public string Phone { get; private set; }
        public DateOnly BirthDate { get; private set; }
        public MemberDivision Division { get; private set; }
        private Person(string name)
        {
            Name = string.Empty;
            Email = string.Empty;
            Phone = string.Empty;
            Name = name;
        }

        public Person(string name, string email, string phone, DateOnly birthDate, MemberDivision division)
        {
            Id = Guid.NewGuid();
            ChangeName(name);
            ChangeEmail(email);
            ChangePhone(phone);
            ChangeBirthDate(birthDate);
            ChangeDivision(division);
        }

        public void ChangeName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                "O nome da pessoa é obrigatório.",
                nameof(name));
            }

            Name = name.Trim();
        }

        public void ChangeEmail(string email)
        {
            if(string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException(
                "O e-mail da pessoa é obrigatório.",
                nameof(email));
            }
            Email = email.Trim().ToLowerInvariant();
        }

        public void ChangePhone(string phone)
        {
            if(string.IsNullOrWhiteSpace(phone))
            {
                throw new ArgumentException(
                "O telefone da pessoa é obrigatório.",
                nameof(phone));
            }
            Phone = phone.Trim();
        }

        public void ChangeBirthDate(DateOnly birthDate)
        {
            if(birthDate > DateOnly.FromDateTime(DateTime.Now))
            {
                throw new ArgumentException(
                "A data de nascimento não pode ser maior que a data atual.",
                nameof(birthDate));
            }
            BirthDate = birthDate;
        }

        public void ChangeDivision(MemberDivision division)
        {
            Division = division;
        }
    }
}