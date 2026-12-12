using System.Collections.Concurrent;
using System.Net;
using System.Text.RegularExpressions;
using CampusEvents.Data;
using CampusEvents.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace CampusEvents.Tests;

public class Lesson09HardeningTests
{
    private const string HttpLoggingCategory = "Microsoft.AspNetCore.HttpLogging.HttpLoggingMiddleware";
    private const string Password = "CampusTestPassword1!";

    private sealed class CapturingLoggerProvider : ILoggerProvider
    {
        public ConcurrentQueue<string> Messages { get; } = new();

        public ILogger CreateLogger(string categoryName) => new CapturingLogger(categoryName, Messages);

        public void Dispose()
        {
        }

        private sealed class CapturingLogger(string category, ConcurrentQueue<string> messages) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
                Func<TState, Exception?, string> formatter)
            {
                if (category == HttpLoggingCategory)
                {
                    messages.Enqueue(formatter(state, exception));
                }
            }
        }
    }

    private static WebApplicationFactory<Program> CreateHost(
        IsolatedSqlServerDatabase database, int permitLimit, CapturingLoggerProvider? logs = null)
    {
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 4, 15, 16, 0, 0, TimeSpan.Zero));

        return new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("ConnectionStrings:DefaultConnection", database.ConnectionString);
            // Program.cs reads these while the host is being built, so they must be host settings.
            builder.UseSetting("RateLimiting:AccountPost:PermitLimit", permitLimit.ToString());
            builder.UseSetting("RateLimiting:AccountPost:WindowSeconds", "60");

            string solutionRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
            builder.UseContentRoot(Path.Combine(solutionRoot, "src", "CampusEvents"));

            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = database.ConnectionString,
                    ["Logging:LogLevel:" + HttpLoggingCategory] = "Information"
                }));

            if (logs is not null)
            {
                builder.ConfigureLogging(logging => logging.AddProvider(logs));
            }

            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
                services.RemoveAll<ApplicationDbContext>();
                services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseSqlServer(database.ConnectionString));

                services.RemoveAll<TimeProvider>();
                services.AddSingleton<TimeProvider>(clock);

                services.AddControllersWithViews()
                    .AddApplicationPart(typeof(TestOnlyFaultController).Assembly);
            });
        });
    }

    private static HttpClient Browser(WebApplicationFactory<Program> host) =>
        host.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true,
            BaseAddress = new Uri("https://localhost")
        });

    private static async Task<string> TokenAsync(HttpClient browser, string path)
    {
        var page = await browser.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        var html = await page.Content.ReadAsStringAsync();
        var match = Regex.Match(html, @"name=""__RequestVerificationToken""[^>]*value=""([^""]+)""");
        Assert.True(match.Success, "Missing antiforgery token on " + path);
        return WebUtility.HtmlDecode(match.Groups[1].Value);
    }

    private static async Task<HttpResponseMessage> BadLoginAsync(HttpClient browser)
    {
        var token = await TokenAsync(browser, "/Account/Login");
        return await browser.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Email"] = "nobody@example.test",
            ["Password"] = "WrongPassword-Secret1!",
            ["__RequestVerificationToken"] = token
        }));
    }

    private static async Task<HttpResponseMessage> RegisterAsync(HttpClient browser, string email)
    {
        var token = await TokenAsync(browser, "/Account/Register");
        return await browser.PostAsync("/Account/Register", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["DisplayName"] = "Limit Student",
            ["Email"] = email,
            ["Password"] = Password,
            ["ConfirmPassword"] = Password,
            ["__RequestVerificationToken"] = token
        }));
    }

    [Fact]
    public async Task LoginPost_IsRefusedWith429AndRetryAfter_AfterBudgetIsSpent()
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync();
        using var host = CreateHost(database, permitLimit: 2);
        var browser = Browser(host);

        Assert.NotEqual(HttpStatusCode.TooManyRequests, (await BadLoginAsync(browser)).StatusCode);
        Assert.NotEqual(HttpStatusCode.TooManyRequests, (await BadLoginAsync(browser)).StatusCode);

        var refused = await BadLoginAsync(browser);

        Assert.Equal(HttpStatusCode.TooManyRequests, refused.StatusCode);
        Assert.True(refused.Headers.Contains("Retry-After"));
        Assert.Contains("Too many attempts", await refused.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task RefusedRegisterPost_CreatesNoAccount_AndOtherPathKeepsItsOwnBudget()
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync();
        using var host = CreateHost(database, permitLimit: 1);
        var browser = Browser(host);

        var first = await RegisterAsync(browser, "first@example.test");
        Assert.NotEqual(HttpStatusCode.TooManyRequests, first.StatusCode);

        var refused = await RegisterAsync(browser, "second@example.test");
        Assert.Equal(HttpStatusCode.TooManyRequests, refused.StatusCode);

        using (var scope = host.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            Assert.True(await context.Users.AnyAsync(user => user.Email == "first@example.test"));
            Assert.False(await context.Users.AnyAsync(user => user.Email == "second@example.test"));
        }

        // Login is a different path, so it has its own fixed-window budget.
        Assert.NotEqual(HttpStatusCode.TooManyRequests, (await BadLoginAsync(browser)).StatusCode);
    }

    [Fact]
    public async Task PublicGets_AreNotRateLimited()
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync();
        using var host = CreateHost(database, permitLimit: 1);
        var browser = Browser(host);

        for (var attempt = 0; attempt < 5; attempt++)
        {
            Assert.Equal(HttpStatusCode.OK, (await browser.GetAsync("/Events")).StatusCode);
        }
    }

    [Fact]
    public async Task UnexpectedFailure_ReturnsGenericErrorPage_WithoutLeakingDetails()
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync();
        using var host = CreateHost(database, permitLimit: 100);
        var browser = Browser(host);

        var response = await browser.GetAsync("/__test-only/fault");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Contains("Something went wrong", body);
        Assert.DoesNotContain("sensitive-detail-xyz", body);
        Assert.DoesNotContain("InvalidOperationException", body);
        Assert.DoesNotContain("   at ", body);
    }

    [Fact]
    public async Task HttpLogging_RecordsMetadataOnly_ForGet_429AndControlled500()
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync();
        var logs = new CapturingLoggerProvider();
        using var host = CreateHost(database, permitLimit: 1, logs);
        var browser = Browser(host);

        await browser.GetAsync("/Events?search=private-search-term");
        await BadLoginAsync(browser);
        var refused = await BadLoginAsync(browser);
        Assert.Equal(HttpStatusCode.TooManyRequests, refused.StatusCode);
        await browser.GetAsync("/__test-only/fault");

        var all = string.Join("\n", logs.Messages);

        Assert.Contains("429", all);
        Assert.Contains("500", all);
        Assert.Contains("/Events", all);
        Assert.DoesNotContain("private-search-term", all);
        Assert.DoesNotContain("WrongPassword-Secret1!", all);
        Assert.DoesNotContain("__RequestVerificationToken", all);
        Assert.DoesNotContain("Cookie", all, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("sensitive-detail-xyz", all);
    }

    [Fact]
    public void RateLimitPolicy_IsAppliedToAccountPostActions_AndNotToRegistrations()
    {
        static bool HasPolicy(Type controller, string action) =>
            controller.GetMethods().Where(method => method.Name == action).Any(method =>
                method.GetCustomAttributes(typeof(Microsoft.AspNetCore.RateLimiting.EnableRateLimitingAttribute), true)
                    .Cast<Microsoft.AspNetCore.RateLimiting.EnableRateLimitingAttribute>()
                    .Any(attribute => attribute.PolicyName == "account-post"));

        Assert.True(HasPolicy(typeof(Controllers.AccountController), "Login"));
        Assert.True(HasPolicy(typeof(Controllers.AccountController), "Register"));
        Assert.False(HasPolicy(typeof(Controllers.RegistrationsController), "Register"));
    }
}
