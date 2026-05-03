using KycAggregationService.Application;
using KycAggregationService.Application.Exceptions;
using KycAggregationService.Infrastructure.ExternalServices;
using KycAggregationService.Infrastructure.ExternalServices.Dtos;
using KycAggregationService.Infrastructure.Persistence;
using KycAggregationService.Infrastructure.Persistence.Models;
using NSubstitute;

namespace KycAggregationService.Tests.Application;

public class GetKycCustomerDataQueryHandlerTests
{
    private const string Ssn = "191212121212";

    private ICustomerDataRepository _repoMock;
    private ICustomerDataClient _clientMock;
    private GetKycCustomerDataQueryHandler _sut;

    [SetUp]
    public void Setup()
    {
        _repoMock = Substitute.For<ICustomerDataRepository>();
        _clientMock = Substitute.For<ICustomerDataClient>();
        _sut = new GetKycCustomerDataQueryHandler(_clientMock, _repoMock);
    }

    [Test]
    public async Task Handle_when_ssn_is_not_12_digits_should_throw_validation_exception()
    {
        // Arrange
        var existingData = CreateAggregatedKycDataModel();

        _repoMock.GetAggregatedKycData(Arg.Any<string>()).Returns(existingData);

        // Act/Assert
        var ex = Assert.ThrowsAsync<CustomValidationException>(async () =>
            await _sut.Handle(new GetKycCustomerDataQuery("1212121212"), CancellationToken.None));
        
        Assert.That(ex.Message, Is.EqualTo("Ssn must be 12 digits"));
        Assert.That(_repoMock.ReceivedCalls(), Is.Empty);
        Assert.That(_clientMock.ReceivedCalls(), Is.Empty);
    }

    [Test]
    public async Task Handle_when_customer_data_in_repository_should_not_call_external_service()
    {
        // Arrange
        var existingData = CreateAggregatedKycDataModel();

        _repoMock.GetAggregatedKycData(Ssn).Returns(existingData);

        // Act
        _ = await _sut.Handle(new GetKycCustomerDataQuery(Ssn), CancellationToken.None);

        // Assert
        await _repoMock.Received(1).GetAggregatedKycData(Ssn);
        Assert.That(_clientMock.ReceivedCalls(), Is.Empty);
    }

    [Test]
    public async Task Handle_when_customer_data_not_in_repository_should_get_data_from_external_service_and_store_in_repo()
    {
        // Arrange

        _repoMock.GetAggregatedKycData(Ssn).Returns((AggregatedKycDataModel?)null);

        _clientMock.GetPersonalDetailsAsync(Ssn).Returns(new PersonalDetailsDto());
        _clientMock.GetContactDetailsAsync(Ssn).Returns(new ContactDetailsDto());
        _clientMock.GetKycFormAsync(Ssn, Arg.Any<DateTime>()).Returns(new KycFormDto());

        // Act
        _ = await _sut.Handle(new GetKycCustomerDataQuery(Ssn), CancellationToken.None);

        await _repoMock.Received(1).GetAggregatedKycData(Ssn);
        await _repoMock.Received(1).CreateAggregatedKycData(Arg.Is<AggregatedKycDataModel>(m => m.Ssn == Ssn));
        await _clientMock.Received(1).GetPersonalDetailsAsync(Ssn);
        await _clientMock.Received(1).GetContactDetailsAsync(Ssn);
        await _clientMock.Received(1).GetKycFormAsync(Ssn, Arg.Any<DateTime>());
    }
    
    private static AggregatedKycDataModel CreateAggregatedKycDataModel()
        => new()
        {
            Ssn = Ssn,
            FirstName = "First",
            LastName = "Last",
            Address = "Address line",
            TaxCountry = "SE"
        };
}   
