using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Xunit;

public class IntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    public IntegrationTests(CustomWebApplicationFactory factory) => _factory = factory;

    [Fact]
    public async void FullFlow_CreateEntities_ReturnsSuccess()
    {
        var client = _factory.CreateClient();

        // Register
        var register = new { Email = "testuser@example.com", Password = "P@ssw0rd" };
        var r = await client.PostAsJsonAsync("/api/auth/register", register);
        r.EnsureSuccessStatusCode();

        // Login
        var login = new { Email = "testuser@example.com", Password = "P@ssw0rd" };
        var lr = await client.PostAsJsonAsync("/api/auth/login", login);
        lr.EnsureSuccessStatusCode();
        var auth = await lr.Content.ReadFromJsonAsync<JsonElement>();
        var token = auth.GetProperty("accessToken").GetString();
        token.Should().NotBeNull();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Create Category
        var cat = new { Name = "Food", Type = 1 };
        var cr = await client.PostAsJsonAsync("/api/categories", cat);
        cr.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);

        // Create Account
        var acc = new { Name = "Wallet", BankName = "LocalBank", Balance = 100m };
        var acr = await client.PostAsJsonAsync("/api/accounts", acc);
        acr.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);
        var accObj = await acr.Content.ReadFromJsonAsync<JsonElement>();
        var accountId = accObj.GetProperty("id").GetGuid();

        // Create Income
        var inc = new { AccountId = accountId, Amount = 1000m, Source = "Salary", Date = System.DateTime.UtcNow };
        var ir = await client.PostAsJsonAsync("/api/incomes", inc);
        ir.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);

        // Create Expense (need category id)
        var categories = await client.GetFromJsonAsync<JsonElement[]>("/api/categories");
        categories.Length.Should().BeGreaterThan(0);
        var categoryId = categories[0].GetProperty("id").GetGuid();

        var exp = new { AccountId = accountId, CategoryId = categoryId, Description = "Groceries", Amount = 150m, Date = System.DateTime.UtcNow, ExpenseType = 1 };
        var er = await client.PostAsJsonAsync("/api/expenses", exp);
        er.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);

        // Create Credit Card
        var cc = new { Name = "Visa", Limit = 5000m, ClosingDay = 25, DueDay = 5 };
        var ccr = await client.PostAsJsonAsync("/api/creditcards", cc);
        ccr.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);
    }
}
