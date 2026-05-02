INSERT INTO [AggregatedKycData] (
    [Ssn],
    [FirstName],
    [LastName],
    [Address],
    [PhoneNumber],
    [Email],
    [TaxCountry],
[Income]
)
VALUES (
    @Ssn,
    @FirstName,
    @LastName,
    @Address,
    @PhoneNumber,
    @Email,
    @TaxCountry,
    @Income
    );