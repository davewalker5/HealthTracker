using System.Net;
using System.Text.Json;
using HealthTracker.Client.ApiClient;
using HealthTracker.Client.Interfaces;
using HealthTracker.Configuration.Entities;
using HealthTracker.Entities.Exceptions;
using HealthTracker.Tests.Mocks;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace HealthTracker.Tests.Manufacturers
{
    [TestClass]
    public class ManufacturerClientTest
    {
        /// <summary>Verifies client request methods, routes, payloads and error handling.</summary>
        [TestMethod]
        public async Task SendsManufacturerRequestsAsync()
        {
            var http = new MockHealthTrackerHttpClient();
            var settings = new HealthTrackerApplicationSettings
            {
                ApiUrl = "http://server/",
                ApiRoutes = [new() { Name = "Manufacturer", Route = "/manufacturer" }]
            };
            var tokenProvider = new Mock<IAuthenticationTokenProvider>();
            tokenProvider.Setup(provider => provider.GetToken()).Returns("test-token");
            var client = new ManufacturerClient(http, settings, tokenProvider.Object, NullLogger<ManufacturerClient>.Instance);
            const string manufacturer = """{"id":7,"name":"Alpha"}""";
            http.AddResponse(manufacturer);
            http.AddResponse($"[{manufacturer}]");
            http.AddResponse(manufacturer);
            http.AddResponse("""{"id":7,"name":"Alpha Devices"}""");

            Assert.AreEqual("Alpha", (await client.GetAsync(7)).Name);
            Assert.AreEqual(7, (await client.ListAsync(2, 3)).Single().Id);
            Assert.AreEqual(7, (await client.AddAsync("Alpha")).Id);
            Assert.AreEqual("Alpha Devices", (await client.UpdateAsync(7, "Alpha Devices")).Name);
            await client.DeleteAsync(7);

            Assert.AreEqual("Bearer test-token", http.DefaultRequestHeaders.Authorization.ToString());
            CollectionAssert.AreEqual(
                new[] { HttpMethod.Get, HttpMethod.Get, HttpMethod.Post, HttpMethod.Put, HttpMethod.Delete },
                http.Requests.Select(request => request.Method).ToArray());
            CollectionAssert.AreEqual(
                new[] { "/manufacturer/7", "/manufacturer/2/3", "/manufacturer", "/manufacturer", "/manufacturer/7" },
                http.Requests.Select(request => request.Uri).ToArray());

            using var post = JsonDocument.Parse(await http.Requests[2].Content.ReadAsStringAsync());
            Assert.AreEqual("Alpha", post.RootElement.GetProperty("Name").GetString());
            using var put = JsonDocument.Parse(await http.Requests[3].Content.ReadAsStringAsync());
            Assert.AreEqual(7, put.RootElement.GetProperty("Id").GetInt32());
            Assert.AreEqual("Alpha Devices", put.RootElement.GetProperty("Name").GetString());

            http.AddResponse("""{"message":"Manufacturer with ID 7 does not exist"}""", HttpStatusCode.NotFound);
            var error = await Assert.ThrowsExceptionAsync<HealthTrackerApiRequestException>(() => client.GetAsync(7));
            Assert.AreEqual("Manufacturer with ID 7 does not exist", error.Message);
        }
    }
}
