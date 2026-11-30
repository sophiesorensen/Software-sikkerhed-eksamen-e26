using System; // Provides access to exception classes
using Xunit; // Provides access to xUnit and testing methods
using WebGoatCore.Models.Domain_Primitive; // Provides access to the CompanyName class

namespace WebGoat.NET.Tests;

// Tests the validation rules of the CompanyName Domain Primitive
public class CompanyNameTests
{
    [Fact]
    public void CompanyName_Null_ThrowsException()
    {
        // Arrange
        // Creates a null value to test null validation
        string companyName = null!;

        // Act
        // Attempts to create a CompanyName object with a null value
        // Assert.Throws verifies that the expected exception is thrown
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new CompanyName(companyName));

        // Assert
        // Verifies that the exception refers to the companyName parameter
        Assert.Equal("companyName", exception.ParamName);
    }

    [Fact]
    public void CompanyName_TooShort_ThrowsException()
    {
        // Arrange
        // Tests a company name containing fewer than 2 characters
        string companyName = "A";

        // Act
        // Attempts to create an object with a company name that is too short
        var exception = Assert.Throws<ArgumentException>(() =>
            new CompanyName(companyName));

        // Assert
        // Verifies that the input is rejected because of its length
        Assert.Equal(
            "Company name must contain between 2 and 50 characters.",
            exception.Message);
    }

    [Fact]
    public void CompanyName_TooLong_ThrowsException()
    {
        // Arrange
        // Creates a company name with 51 characters to exceed the maximum length
        string companyName = new string('A', 51);

        // Act
        // Attempts to create an object with a company name that is too long
        var exception = Assert.Throws<ArgumentException>(() =>
            new CompanyName(companyName));

        // Assert
        // Verifies that the input is rejected because of its length
        Assert.Equal(
            "Company name must contain between 2 and 50 characters.",
            exception.Message);
    }

    [Fact]
    public void CompanyName_Whitespace_ThrowsException()
    {
        // Arrange
        // Tests a company name consisting entirely of whitespace
        string companyName = "   ";

        // Act
        // Attempts to create an object with a blank company name
        var exception = Assert.Throws<ArgumentException>(() =>
            new CompanyName(companyName));

        // Assert
        // Verifies that whitespace validation rejects the input
        Assert.Equal(
            "Company name cannot be blank.",
            exception.Message);
    }

    [Fact]
    public void CompanyName_InvalidCharacters_ThrowsException()
    {
        // Arrange
        // Tests a company name containing an invalid character (@)
        string companyName = "Test@Company";

        // Act
        // Attempts to create an object containing invalid characters
        var exception = Assert.Throws<ArgumentException>(() =>
            new CompanyName(companyName));

        // Assert
        // Verifies that lexical validation rejects the input
        Assert.Equal(
            "Company name contains invalid characters.",
            exception.Message);
    }

    [Fact]
    public void CompanyName_MinimumLength_CreatesObject()
    {
        // Arrange
        // Tests the lower valid boundary of exactly 2 characters
        string companyName = "AB";

        // Act
        // Creates a CompanyName object with the minimum valid length
        var result = new CompanyName(companyName);

        // Assert
        // Verifies that the object is created and the original value is preserved
        Assert.Equal(companyName, result.ToString());
    }

    [Fact]
    public void CompanyName_MaximumLength_CreatesObject()
    {
        // Arrange
        // Tests the upper valid boundary of exactly 50 characters
        string companyName = new string('A', 50);

        // Act
        // Creates a CompanyName object with the maximum valid length
        var result = new CompanyName(companyName);

        // Assert
        // Verifies that the object is created and the original value is preserved
        Assert.Equal(companyName, result.ToString());
    }

    [Fact]
    public void CompanyName_ValidInput_CreatesObject()
    {
        // Arrange
        // Provides a valid company name
        string companyName = "Test Company";

        // Act
        // Creates a CompanyName object with valid input
        var result = new CompanyName(companyName);

        // Assert
        // Verifies that the validated company name is stored correctly
        Assert.Equal(companyName, result.ToString());
    }

    [Fact]
    public void CompanyName_ValidSpecialCharacters_CreatesObject()
    {
        // Arrange
        // Tests a company name containing Danish letters
        // and permitted special characters
        string companyName = "Hansen & Søn A/S";

        // Act
        // Creates a CompanyName object with permitted special characters
        var result = new CompanyName(companyName);

        // Assert
        // Verifies that the permitted characters are accepted
        // and that the original value is preserved
        Assert.Equal(companyName, result.ToString());
    }
}