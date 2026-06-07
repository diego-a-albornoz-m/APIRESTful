using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;

namespace APIRESTful.Tests;

public class AuthControllerTests
{
    private static AppDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static JwtService CreateJwtService()
    {
        var mockConfig = new Mock<IConfiguration>();
        mockConfig.Setup(c => c["Jwt:Key"]).Returns("supersecretkey1234567890supersecretkey1234");
        mockConfig.Setup(c => c["Jwt:Issuer"]).Returns("TestIssuer");
        mockConfig.Setup(c => c["Jwt:Audience"]).Returns("TestAudience");
        return new JwtService(mockConfig.Object);
    }

    // ── Login ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Login_ValidCredentials_ReturnsOkWithToken()
    {
        await using var context = CreateInMemoryDbContext();
        context.Users.Add(new User
        {
            Username = "alice",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("secret")
        });
        await context.SaveChangesAsync();
        var controller = new AuthController(context, CreateJwtService());

        var result = await controller.Login(new LoginRequest { Username = "alice", Password = "secret" });

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().NotBeNull();
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsUnauthorized()
    {
        await using var context = CreateInMemoryDbContext();
        context.Users.Add(new User
        {
            Username = "alice",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("correct")
        });
        await context.SaveChangesAsync();
        var controller = new AuthController(context, CreateJwtService());

        var result = await controller.Login(new LoginRequest { Username = "alice", Password = "wrong" });

        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public async Task Login_NonExistentUser_ReturnsUnauthorized()
    {
        await using var context = CreateInMemoryDbContext();
        var controller = new AuthController(context, CreateJwtService());

        var result = await controller.Login(new LoginRequest { Username = "nobody", Password = "pass" });

        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    // ── Register ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task Register_NewUsername_ReturnsCreated()
    {
        await using var context = CreateInMemoryDbContext();
        var controller = new AuthController(context, CreateJwtService());

        var result = await controller.Register(new LoginRequest { Username = "newuser", Password = "pass123" });

        result.Should().BeOfType<CreatedResult>();
    }

    [Fact]
    public async Task Register_NewUsername_PersistsUserToDatabase()
    {
        await using var context = CreateInMemoryDbContext();
        var controller = new AuthController(context, CreateJwtService());

        await controller.Register(new LoginRequest { Username = "newuser", Password = "pass123" });

        var user = await context.Users.FirstOrDefaultAsync(u => u.Username == "newuser");
        user.Should().NotBeNull();
    }

    [Fact]
    public async Task Register_NewUsername_StoresHashedPassword()
    {
        await using var context = CreateInMemoryDbContext();
        var controller = new AuthController(context, CreateJwtService());

        await controller.Register(new LoginRequest { Username = "newuser", Password = "plaintext" });

        var user = await context.Users.FirstAsync(u => u.Username == "newuser");
        user.PasswordHash.Should().NotBe("plaintext");
        BCrypt.Net.BCrypt.Verify("plaintext", user.PasswordHash).Should().BeTrue();
    }

    [Fact]
    public async Task Register_DuplicateUsername_ReturnsConflict()
    {
        await using var context = CreateInMemoryDbContext();
        context.Users.Add(new User { Username = "existing", PasswordHash = "hash" });
        await context.SaveChangesAsync();
        var controller = new AuthController(context, CreateJwtService());

        var result = await controller.Register(new LoginRequest { Username = "existing", Password = "pass" });

        result.Should().BeOfType<ConflictObjectResult>();
    }

    [Fact]
    public async Task Register_DuplicateUsername_DoesNotAddNewUser()
    {
        await using var context = CreateInMemoryDbContext();
        context.Users.Add(new User { Username = "existing", PasswordHash = "hash" });
        await context.SaveChangesAsync();
        var controller = new AuthController(context, CreateJwtService());

        await controller.Register(new LoginRequest { Username = "existing", Password = "pass" });

        context.Users.Count().Should().Be(1);
    }

    [Fact]
    public async Task Register_CreatedResponse_ContainsIdAndUsername()
    {
        await using var context = CreateInMemoryDbContext();
        var controller = new AuthController(context, CreateJwtService());

        var result = await controller.Register(new LoginRequest { Username = "newuser", Password = "pass" });

        var created = result.Should().BeOfType<CreatedResult>().Subject;
        created.Value.Should().NotBeNull();
        created.Value!.ToString().Should().Contain("newuser");
    }

    // ── Get ──────────────────────────────────────────────────────────────────

    [Fact]
    public void Get_ReturnsOkWithMessage()
    {
        using var context = CreateInMemoryDbContext();
        var controller = new AuthController(context, CreateJwtService());

        var result = controller.Get();

        result.Should().BeOfType<OkObjectResult>();
    }
}
