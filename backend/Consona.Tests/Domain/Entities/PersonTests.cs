using Consona.Domain.Entities;
using Consona.Domain.Enums;

namespace Consona.Tests.Domain.Entities
{
    public class PersonTests
    {
        [Fact]
        public void Constructor_DadosValidos_CriaPessoa()
        {
            // Arrange
            var name = "John Doe";
            var email = "john.doe@example.com";
            var phone = "1234567890";
            var birthDate = new DateOnly(1990, 1, 1);
            var division = MemberDivision.DivisãoDosEstudantes;

            // Act
            var person = new Person(name, email, phone, birthDate, division);

            // Assert
            Assert.NotEqual(Guid.Empty, person.Id);
            Assert.Equal(name, person.Name);
            Assert.Equal(email, person.Email);
            Assert.Equal(phone, person.Phone);
            Assert.Equal(birthDate, person.BirthDate);
            Assert.Equal(division, person.Division);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void ChangeName_NomeVazio_LancaArgumentException(string valorInvalido)
        {
            // Arrange
            var person = CriarPessoaValida();

            // Act
            var act = () => person.ChangeName(valorInvalido);

            // Assert
            var ex = Assert.Throws<ArgumentException>(act);
            Assert.Equal("name", ex.ParamName);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void ChangeEmail_EmailVazio_LancaArgumentException(string valorInvalido)
        {
            // Arrange
            var person = CriarPessoaValida();

            // Act
            var act = () => person.ChangeEmail(valorInvalido);

            // Assert
            var ex = Assert.Throws<ArgumentException>(act);
            Assert.Equal("email", ex.ParamName);
        }

        [Theory]
        [InlineData("Nando@Email.com", "nando@email.com")]
        [InlineData("  nando@email.com  ", "nando@email.com")]
        [InlineData("NANDO@EMAIL.COM", "nando@email.com")]
        public void ChangeEmail_EmailValido_NormalizaParaMinusculasSemEspacos(string entrada, string esperado)
        {
            // Arrange
            var person = CriarPessoaValida();

            // Act
            person.ChangeEmail(entrada);

            // Assert
            Assert.Equal(esperado, person.Email);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void ChangePhone_TelefoneVazio_LancaArgumentException(string valorInvalido)
        {
            // Arrange
            var person = CriarPessoaValida();

            // Act
            var act = () => person.ChangePhone(valorInvalido);

            // Assert
            var ex = Assert.Throws<ArgumentException>(act);
            Assert.Equal("phone", ex.ParamName);
        }

        [Fact]
        public void ChangeBirthDate_DataFutura_LancaArgumentException()
        {
            // Arrange
            var person = CriarPessoaValida();
            var amanha = DateOnly.FromDateTime(DateTime.Now.AddDays(1));

            // Act
            var act = () => person.ChangeBirthDate(amanha);

            // Assert
            var ex = Assert.Throws<ArgumentException>(act);
            Assert.Equal("birthDate", ex.ParamName);
        }

        [Fact]
        public void ChangeBirthDate_DataDeHoje_Aceita()
        {
            var person = CriarPessoaValida();
            var hoje = DateOnly.FromDateTime(DateTime.Now);

            person.ChangeBirthDate(hoje);

            Assert.Equal(hoje, person.BirthDate);
        }

        private static Person CriarPessoaValida() => new("John Doe", "john.doe@example.com", "1234567890", new DateOnly(1990, 1, 1), MemberDivision.DivisãoDosEstudantes);
    }
}