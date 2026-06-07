using System.IdentityModel.Tokens.Jwt;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;

namespace APIRESTful.Tests;

public class JwtServiceTests
{
    private const string TestKey = "supersecretkey1234567890supersecretkey1234";
    private const string TestIssuer = "TestIssuer";
    private const string TestAudience = "TestAudience";

    private static JwtService CreateJwtService()
    {
        var mockConfig = new Mock<IConfiguration>();
        mockConfig.Setup(c => c["Jwt:Key"]).Returns(TestKey);
        mockConfig.Setup(c => c["Jwt:Issuer"]).Returns(TestIssuer);
        mockConfig.Setup(c => c["Jwt:Audience"]).Returns(TestAudience);
        return new JwtService(mockConfig.Object);
    }

    [Fact]
    public void GenerateToken_ReturnsNonEmptyString()
    {
        var service = CreateJwtService();
        var user = new User { Id = 1, Username = "testuser" };

        var token = service.GenerateToken(user);

        token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void GenerateToken_ReturnsValidJwtFormat()
    {
        var service = CreateJwtService();
        var user = new User { Id = 1, Username = "testuser" };

        var token = service.GenerateToken(user);

        token.Split('.').Should().HaveCount(3, "a JWT must have three dot-separated parts");
    }

    [Fact]
    public void GenerateToken_ContainsUserIdClaim()
    {
        var service = CreateJwtService();
        var user = new User { Id = 42, Username = "john" };

        var token = service.GenerateToken(user);
        var jwtToken = new JwtSecurityTokenHandler().ReadJwtToken(token);

        jwtToken.Claims.Should().Contain(c => c.Value == "42");
    }

    [Fact]
    public void GenerateToken_ContainsUsernameClaim()
    {
        var service = CreateJwtService();
        var user = new User { Id = 1, Username = "john" };

        var token = service.GenerateToken(user);
        var jwtToken = new JwtSecurityTokenHandler().ReadJwtToken(token);

        jwtToken.Claims.Should().Contain(c => c.Value == "john");
    }

    [Fact]
    public void GenerateToken_HasCorrectIssuer()
    {
        var service = CreateJwtService();
        var user = new User { Id = 1, Username = "testuser" };

        var token = service.GenerateToken(user);
        var jwtToken = new JwtSecurityTokenHandler().ReadJwtToken(token);

        jwtToken.Issuer.Should().Be(TestIssuer);
    }

    [Fact]
    public void GenerateToken_HasCorrectAudience()
    {
        var service = CreateJwtService();
        var user = new User { Id = 1, Username = "testuser" };

        var token = service.GenerateToken(user);
        var jwtToken = new JwtSecurityTokenHandler().ReadJwtToken(token);

        jwtToken.Audiences.Should().Contain(TestAudience);
    }

    [Fact]
    public void GenerateToken_ExpiresInApproximatelyOneHour()
    {
        var service = CreateJwtService();
        var user = new User { Id = 1, Username = "testuser" };

        var before = DateTime.UtcNow.AddHours(1);
        var token = service.GenerateToken(user);
        var after = DateTime.UtcNow.AddHours(1);

        var jwtToken = new JwtSecurityTokenHandler().ReadJwtToken(token);

        jwtToken.ValidTo.Should().BeOnOrAfter(before.AddSeconds(-5))
            .And.BeOnOrBefore(after.AddSeconds(5));
    }

    [Fact]
    public void GenerateToken_DifferentUsersProduceDifferentTokens()
    {
        var service = CreateJwtService();
        var user1 = new User { Id = 1, Username = "alice" };
        var user2 = new User { Id = 2, Username = "bob" };

        var token1 = service.GenerateToken(user1);
        var token2 = service.GenerateToken(user2);

        token1.Should().NotBe(token2);
    }
}
