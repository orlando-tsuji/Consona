using Consona.Application.Abstractions.Persistence;
using Consona.Application.Exceptions;
using Consona.Application.Instruments.Repositories;
using Consona.Application.Members.Repositories;
using Consona.Application.Members.UseCase.CreateMember;
using Consona.Application.Naipes.Repositories;
using Consona.Application.Persons.Repositories;
using Consona.Domain.Entities;
using Consona.Domain.Enums;
using NSubstitute;

namespace Consona.Tests.Application.Members;

public class CreateMemberServicesTests
{
    private readonly IMemberRepository _memberRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPersonRepository _personRepository;
    private readonly IInstrumentRepository _instrumentRepository;
    private readonly INaipeRepository _naipeRepository;
    private readonly CreateMemberServices _service;

    public CreateMemberServicesTests()
    {
        _memberRepository = Substitute.For<IMemberRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _personRepository = Substitute.For<IPersonRepository>();
        _instrumentRepository = Substitute.For<IInstrumentRepository>();
        _naipeRepository = Substitute.For<INaipeRepository>();

        _service = new CreateMemberServices(
            _memberRepository, _unitOfWork, _personRepository,
            _instrumentRepository, _naipeRepository);
    }

    [Fact]
    public async Task CreateMemberAsync_PessoaInexistente_LancaRequestValidationException()
    {
        // Arrange
        var request = new CreateMemberRequestDTO(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        // Act
        var act = () => _service.CreateMemberAsync(request, CancellationToken.None);

        // Assert
        var ex = await Assert.ThrowsAsync<RequestValidationException>(act);
        Assert.Equal("Pessoa não encontrada.", ex.Message);
        await _memberRepository.DidNotReceive().AddAsync(Arg.Any<Member>(), Arg.Any<CancellationToken>());
        await _unitOfWork.DidNotReceive().CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateMemberAsync_NaipeInexistente_LancaRequestValidationException()
    {
        // Arrange
        var person = CriarPessoaValida();
        var request = new CreateMemberRequestDTO(PersonId: person.Id, Guid.NewGuid(), Guid.NewGuid());
        _personRepository.GetPersonById(person.Id, Arg.Any<CancellationToken>()).Returns(person);

        // Act
        var act = () => _service.CreateMemberAsync(request, CancellationToken.None);

        // Assert
        var ex = await Assert.ThrowsAsync<RequestValidationException>(act);
        Assert.Equal("Naipe não encontrado.", ex.Message);
        await _memberRepository.DidNotReceive().AddAsync(Arg.Any<Member>(), Arg.Any<CancellationToken>());
        await _unitOfWork.DidNotReceive().CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateMemberAsync_InstrumentoInexistente_LancaRequestValidationException()
    {
        // Arrange
        var person = CriarPessoaValida();
        var naipe = new Naipe("Cordas");
        var request = new CreateMemberRequestDTO(PersonId: person.Id, Guid.NewGuid(), NaipeId: naipe.Id);

        _personRepository.GetPersonById(person.Id, Arg.Any<CancellationToken>()).Returns(person);
        _naipeRepository.GetNaipeById(naipe.Id, Arg.Any<CancellationToken>()).Returns(naipe);

        // Act
        var act = () => _service.CreateMemberAsync(request, CancellationToken.None);

        // Assert
        var ex = await Assert.ThrowsAsync<RequestValidationException>(act);
        Assert.Equal("Instrumento não encontrado.", ex.Message);
        await _memberRepository.DidNotReceive().AddAsync(Arg.Any<Member>(), Arg.Any<CancellationToken>());
        await _unitOfWork.DidNotReceive().CommitAsync(Arg.Any<CancellationToken>());
    }
    [Fact]
    public async Task CreateMemberAsync_MembroJaCadastrado_LancaConflictException()
    {
        // Arrange
        var person = CriarPessoaValida();
        var naipe = new Naipe("Cordas");
        var instrument = new Instrument("Violino");
        var request = new CreateMemberRequestDTO(PersonId: person.Id, InstrumentId: instrument.Id, NaipeId: naipe.Id);

        _personRepository.GetPersonById(person.Id, Arg.Any<CancellationToken>()).Returns(person);
        _naipeRepository.GetNaipeById(naipe.Id, Arg.Any<CancellationToken>()).Returns(naipe);
        _instrumentRepository.GetInstrumentById(instrument.Id, Arg.Any<CancellationToken>()).Returns(instrument);
        _memberRepository.ExistsByPersonIdAsync(person.Id, Arg.Any<CancellationToken>()).Returns(true);

        // Act
        var act = () => _service.CreateMemberAsync(request, CancellationToken.None);

        // Assert
        var ex = await Assert.ThrowsAsync<ConflictException>(act);
        Assert.Equal("Membro já cadastrado.", ex.Message);
        await _memberRepository.DidNotReceive().AddAsync(Arg.Any<Member>(), Arg.Any<CancellationToken>());
        await _unitOfWork.DidNotReceive().CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateMemberAsync_DadosValidos_CriaMembroEConfirma()
    {
        // Arrange

        var person = CriarPessoaValida();
        var instrument = new Instrument("Violino");
        var naipe = new Naipe("Cordas");

        _personRepository.GetPersonById(person.Id, Arg.Any<CancellationToken>()).Returns(person);
        _instrumentRepository.GetInstrumentById(instrument.Id, Arg.Any<CancellationToken>()).Returns(instrument);
        _naipeRepository.GetNaipeById(naipe.Id, Arg.Any<CancellationToken>()).Returns(naipe);

        var request = new CreateMemberRequestDTO(
            PersonId: person.Id,
            InstrumentId: instrument.Id,
            NaipeId: naipe.Id);

        // Act
        var response = await _service.CreateMemberAsync(request, CancellationToken.None);

        // Assert
        Assert.NotEqual(Guid.Empty, response.Id);
        Assert.Equal(person.Name, response.name);

        // O membro foi adicionado ao repositório com os IDs do request...
        await _memberRepository.Received(1).AddAsync(
            Arg.Is<Member>(m =>
                m.PersonId == request.PersonId &&
                m.InstrumentId == request.InstrumentId &&
                m.NaipeId == request.NaipeId),
            Arg.Any<CancellationToken>());

        // ...e a gravação foi confirmada uma única vez.
        await _unitOfWork.Received(1).CommitAsync(Arg.Any<CancellationToken>());
    }

    private static Person CriarPessoaValida() => new("John Doe", "john.doe@example.com", "1234567890", new DateOnly(1990, 1, 1), MemberDivision.DivisãoDosEstudantes);
}