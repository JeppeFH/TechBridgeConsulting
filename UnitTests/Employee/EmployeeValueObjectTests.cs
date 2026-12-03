using Domain.ValueObjects.Employee;
using Domain.ValueObjects.Shared;

namespace UnitTests.Employee;

public class EmployeeValueObjectTests
{
    /* Medarbejdernavn */
    [Theory]
    [InlineData("Jens", "")]
    [InlineData("", "Jensen")]
    [InlineData("Svend", "   ")]
    public void When_EmployeeName_Has_EmptyFirstOrLastName_ShouldThrow_ArgumentException(string firstName, string lastName)
    {
        // ACT OG ASSERT
        Assert.Throws<ArgumentException>(() => new VOEmployeeName(firstName, lastName));
    }

    [Fact]
    public void When_EmployeeName_Has_SpacesAroundName_ThenIs_Removed()
    {
        // ACT
        VOEmployeeName name = new VOEmployeeName("  Jens ", " Jensen  ");

        // ASSERT
        Assert.Equal("Jens Jensen", name.FullName);
    }

    /* Kontaktinfo */
    [Fact]
    public void When_ContactInfo_Has_NoEmailAndNoPhone_ShouldThrow_ArgumentException()
    {
        // ACT OG ASSERT
        Assert.Throws<ArgumentException>(() => new VOContactInfo(null, ""));
    }

    [Fact]
    public void When_ContactInfo_Has_EmailWithoutAt_ShouldThrow_ArgumentException()
    {
        // ACT OG ASSERT
        Assert.Throws<ArgumentException>(() => new VOContactInfo("jens.techbridge.dk", null));
    }

    [Fact]
    public void When_ContactInfo_Has_PhoneWithLetters_ShouldThrow_ArgumentException()
    {
        // ACT OG ASSERT
        Assert.Throws<ArgumentException>(() => new VOContactInfo(null, "12ab5678"));
    }

    [Fact]
    public void When_ContactInfo_OnlyHas_PhoneNumber_Then_IsValid()
    {
        // ACT
        VOContactInfo contactInfo = new VOContactInfo(null, "12 34 56 78");

        // ASSERT
        Assert.Equal(string.Empty, contactInfo.Email);
        Assert.Equal("12345678", contactInfo.PhoneNumber);
    }
}
