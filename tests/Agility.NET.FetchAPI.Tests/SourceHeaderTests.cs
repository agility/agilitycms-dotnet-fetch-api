using System.Net;
using System.Text;
using Agility.NET.FetchAPI.Helpers;
using Agility.NET.FetchAPI.Models.Data;
using Agility.NET.FetchAPI.Services;
using Microsoft.Extensions.Options;
using Xunit;

namespace Agility.NET.FetchAPI.Tests;

/// <summary>
/// AppSettings.Source and the Agility-Source header, against a fake handler: no network or credentials needed.
/// </summary>
public class SourceHeaderTests
{
    private sealed class FakeHandler : HttpMessageHandler
    {
        public List<HttpRequestMessage> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(request);
            var json = request.RequestUri!.AbsolutePath.EndsWith("/graphql") ? """{"data":{"posts":[]}}""" : "{}";
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") });
        }
    }

    private static (FetchApiService Service, FakeHandler Handler) Create(string? source)
    {
        var handler = new FakeHandler();
        var service = new FetchApiService(new HttpClient(handler), Options.Create(new AppSettings
        {
            InstanceGUID = "1234abcd-u",
            FetchAPIKey = "fetch-key",
            PreviewAPIKey = "preview-key",
            Source = source!,
        }));
        return (service, handler);
    }

    [Fact]
    public async Task Source_is_sent_on_REST_requests_in_fetch_and_preview()
    {
        var (service, handler) = Create("prod-website");

        await service.GetContentItem(new GetItemParameters { Locale = "en-us", ContentId = 5 });
        await service.GetContentItem(new GetItemParameters { Locale = "en-us", ContentId = 5, IsPreview = true });

        Assert.Equal(2, handler.Requests.Count);
        foreach (var request in handler.Requests)
        {
            Assert.Equal("prod-website", request.Headers.GetValues("Agility-Source").Single());
        }
    }

    [Fact]
    public async Task Source_is_sent_on_GraphQL_requests()
    {
        var (service, handler) = Create("build:nightly/v2");

        await service.GetContentByGraphQL<object>("{ posts { contentID } }", "en-us", "posts");

        var request = Assert.Single(handler.Requests);
        Assert.Equal("build:nightly/v2", request.Headers.GetValues("Agility-Source").Single());
        Assert.Equal("fetch-key", request.Headers.GetValues("APIKey").Single());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task No_source_sends_no_header(string? source)
    {
        var (service, handler) = Create(source);

        await service.GetContentItem(new GetItemParameters { Locale = "en-us", ContentId = 5 });
        await service.GetContentByGraphQL<object>("{ posts { contentID } }", "en-us", "posts");

        Assert.Equal(2, handler.Requests.Count);
        Assert.All(handler.Requests, r => Assert.False(r.Headers.Contains("Agility-Source")));
    }

    [Fact]
    public void Sixty_four_allowed_characters_are_accepted()
    {
        var value = string.Concat(Enumerable.Repeat("Ab0 _.:/-", 8))[..64];
        Assert.True(FetchApiService.IsValidSource(value));
        var (service, _) = Create(value);
        Assert.NotNull(service);
    }

    [Theory]
    [InlineData("prod\"site")]
    [InlineData("<script>")]
    [InlineData("a,b")]
    [InlineData("prod\nsite")]
    [InlineData("prod-website\n")]
    [InlineData("prodé")]
    public void An_invalid_source_throws_when_the_service_is_created(string source)
    {
        Assert.False(FetchApiService.IsValidSource(source));
        var ex = Assert.Throws<ArgumentException>(() => Create(source));
        Assert.Contains("AppSettings.Source", ex.Message);
    }

    [Fact]
    public void A_source_over_64_characters_throws()
    {
        Assert.Throws<ArgumentException>(() => Create(new string('a', 65)));
    }
}
