using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;

namespace PokerHands.Api;

// GET /api/hello?name=Sam  ->  { "message": "Hello, Sam!", "time": "..." }
public class HelloFunction
{
    [Function("hello")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "hello")] HttpRequestData request)
    {
        var name = request.Query["name"];
        if (string.IsNullOrWhiteSpace(name))
        {
            name = "world";
        }

        var response = request.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(new
        {
            message = $"Hello, {name}!",
            time = DateTime.UtcNow
        });
        return response;
    }
}
