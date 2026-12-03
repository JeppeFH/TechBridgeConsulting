using Domain;
using Domain.ValueObjects.Shared;
using Domain.ValueObjects.Customer;

namespace UnitTests.Customer;

public class CustomerEntityTests
{
    /* Testmetode til at oprette en kunde med gyldig data (så vi ikke ender med 5000 liner for ARRANGE...*/
    private static CustomerEntity CreateCustomer(
       string companyName = "Jens A/S",
       string cvrNumber = "12345678",
       DateOnly? foundingDate = null,
       string? notes = "Har en forkærlighed for romkugler (serveres til møder med kunden)")
    {
        return new CustomerEntity(
            companyName,
            foundingDate ?? new DateOnly(2020, 1, 1),
            cvrNumber,
            "Jens Jensen",
            new VOContactInfo("jens@mail.dk", phoneNumber: null),
            notes,
            new VOCustomerAddress("Jensvej", "1", "1111", "Jensby"));
    }

    [Fact]
    public void When_CreatingCustomer_With_ValidData_Should_CreateCustomer()
    {
        // ACT
        CustomerEntity customer = CreateCustomer();

        // ASSERT
        Assert.NotEqual(Guid.Empty, customer.CustomerId);
        Assert.Equal("Jens A/S", customer.CompanyName);
        Assert.Equal("12345678", customer.CvrNumber);
        Assert.Equal(new DateOnly(2020, 1, 1), customer.FoundingDate);
        Assert.Equal("jens@mail.dk", customer.ContactInfo.Email);
        Assert.Equal("Jensby", customer.Address.City);
    }

    [Theory]
    [InlineData("")]
    [InlineData("1234")]
    [InlineData("123456789")]
    [InlineData("1234567a")]
    public void When_CreatingCustomer_With_InvalidCvr_Should_ThrowArgumentException(string cvrNumber)
    {
        // ACT & ASSERT
        Assert.Throws<ArgumentException>(() => CreateCustomer(cvrNumber: cvrNumber));
    }

    [Fact]
    public void When_CreatingCustomer_With_FoundingDate_InFuture_Should_ThrowArgumentException()
    {
        // ARRANGE
        DateOnly tomorrow = DateOnly.FromDateTime(DateTime.Today).AddDays(1);

        // ACT & ASSERT
        Assert.Throws<ArgumentException>(() => CreateCustomer(foundingDate: tomorrow));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void When_CreatingCustomer_With_EmptyCompanyName_Should_ThrowArgumentException(string companyName)
    {
        // ACT & ASSERT
        Assert.Throws<ArgumentException>(() => CreateCustomer(companyName: companyName));
    }

    [Fact]
    public void When_CreatingCustomer_With_CompanyNameWithSpaces_Should_TrimCompanyName()
    {
        // ACT
        CustomerEntity customer = CreateCustomer(companyName: "  Jens A/S ");

        // ASSERT
        Assert.Equal("Jens A/S", customer.CompanyName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("12a4")]
    public void When_CreatingAddress_With_InvalidPostalCode_Should_ThrowArgumentException(string postalCode)
    {
        // ACT & ASSERT
        Assert.Throws<ArgumentException>(() => new VOCustomerAddress("Jensvej", "1", postalCode, "Jensby"));
    }

    [Fact]
    public void When_CreatingContactInfo_With_OnlyPhoneNumber_Should_BeValid()
    {
        // ACT
        VOContactInfo contactInfo = new VOContactInfo(email: null, "12 34 56 78");

        // ASSERT
        Assert.Equal(string.Empty, contactInfo.Email);
        Assert.Equal("12345678", contactInfo.PhoneNumber);
    }

    [Fact]
    public void When_CreatingContactInfo_With_NoEmailAndNoPhone_Should_ThrowArgumentException()
    {
        // ACT & ASSERT
        Assert.Throws<ArgumentException>(() => new VOContactInfo(email: null, phoneNumber: null));
    }

    [Fact]
    public void When_CreatingContactInfo_With_InvalidEmail_Should_ThrowArgumentException()
    {
        // ACT & ASSERT
        Assert.Throws<ArgumentException>(() => new VOContactInfo("jens.mail.dk", phoneNumber: null));
    }

    [Fact]
    public void When_CreatingContactInfo_With_InvalidPhoneNumber_Should_ThrowArgumentException()
    {
        // ACT & ASSERT
        Assert.Throws<ArgumentException>(() => new VOContactInfo(email: null, "12ab5678"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void When_CreatingCustomer_With_EmptyNotes_Should_SetNotesToNull(string? notes)
    {
        // ACT
        CustomerEntity customer = CreateCustomer(notes: notes);

        // ASSERT
        Assert.Null(customer.Notes);
    }
}
