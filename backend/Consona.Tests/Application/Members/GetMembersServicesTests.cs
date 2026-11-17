using Consona.Application.Members.Repositories;
using Consona.Application.Members.UseCase.GetMember;
using Consona.Domain.Entities;
using Consona.Domain.Enums;
using NSubstitute;

namespace Consona.Tests.Application.Members
{
    public class GetMembersServicesTests
    {

        private readonly IMemberRepository _memberRepository;
        private readonly GetMembersServices _service;
        public GetMembersServicesTests()
        {
            _memberRepository = Substitute.For<IMemberRepository>();
            _service = new GetMembersServices(
                _memberRepository);
        }

        private static void DefinirPropriedade(object alvo, string nomePropriedade, object valor)
        {
            alvo.GetType().GetProperty(nomePropriedade)!.SetValue(alvo, valor);
        }

        [Fact]
        public async Task GetMemberById_MembroExistente_RetornaMember()
        {
            // Arrange
            var person = new Person("John Doe", "john.doe@example.com", "1234567890",
                new DateOnly(1990, 1, 1), MemberDivision.Juventude_Soka);
            var instrument = new Instrument("Violino");
            var naipe = new Naipe("Cordas");

            var member = new Member(person.Id, instrument.Id, naipe.Id);
            DefinirPropriedade(member, nameof(Member.Person), person);
            DefinirPropriedade(member, nameof(Member.Instrument), instrument);
            DefinirPropriedade(member, nameof(Member.Naipe), naipe);

            _memberRepository.GetMemberById(member.Id, Arg.Any<CancellationToken>()).Returns(member);
            // Act
            var act = await _service.GetMemberById(member.Id, CancellationToken.None);

            // Assert
            Assert.NotNull(act);
            Assert.Equal(member.Id, act!.Id);
            Assert.Equal(person.Id, act.PersonId);
            Assert.Equal(person.Name, act.PersonName);
            Assert.Equal(person.Division, act.Division);
            Assert.Equal(instrument.Id, act.InstrumentId);
            Assert.Equal(instrument.Name, act.InstrumentName);
            Assert.Equal(naipe.Id, act.NaipeId);
            Assert.Equal(naipe.Name, act.NaipeName);
            Assert.Equal(member.Status, act.Status);
        }

        [Fact]
        public async Task GetMemberById_MembroInexistente_RetornaNull()
        {
            // Arrange: o repositório não foi configurado, então não encontra nenhum membro.
            var id = Guid.NewGuid();

            // Act
            var response = await _service.GetMemberById(id, CancellationToken.None);

            // Assert
            Assert.Null(response);
            await _memberRepository.Received(1).GetMemberById(id, Arg.Any<CancellationToken>()); // verifica se o método foi chamado uma vez
        }
    }
}