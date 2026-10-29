using Consona.Domain.Entities;
using Consona.Domain.Enums;

namespace Consona.Tests.Domain.Entities;

public class MemberTests
{
    [Fact]
    public void Constructor_DadosValidos_CriaMembroAtivo()
    {
        // Arrange
        var personId = Guid.NewGuid();
        var instrumentId = Guid.NewGuid();
        var naipeId = Guid.NewGuid();

        // Act
        var member = new Member(personId, instrumentId, naipeId);

        // Assert
        Assert.NotEqual(Guid.Empty, member.Id);
        Assert.Equal(personId, member.PersonId);
        Assert.Equal(instrumentId, member.InstrumentId);
        Assert.Equal(naipeId, member.NaipeId);
        Assert.Equal(MemberStatus.Active, member.Status);
    }

    [Theory]
    [InlineData("personId")]
    [InlineData("instrumentId")]
    [InlineData("naipeId")]
    public void Constructor_IdObrigatorioVazio_LancaArgumentException(string campoVazio)
    {
        // Arrange
        var personId = campoVazio == "personId" ? Guid.Empty : Guid.NewGuid();
        var instrumentId = campoVazio == "instrumentId" ? Guid.Empty : Guid.NewGuid();
        var naipeId = campoVazio == "naipeId" ? Guid.Empty : Guid.NewGuid();

        // Act
        var act = () => new Member(personId, instrumentId, naipeId);

        // Assert
        var ex = Assert.Throws<ArgumentException>(act);
        Assert.Equal(campoVazio, ex.ParamName);
    }
}